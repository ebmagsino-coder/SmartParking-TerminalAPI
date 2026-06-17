using System.Globalization;
using SmartParking.TerminalApi.Data;
using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Models.Entities;
using SmartParking.TerminalApi.Models.Requests;
using SmartParking.TerminalApi.Models.Responses;

namespace SmartParking.TerminalApi.Services;

public class ParkingService : IParkingService
{
    private readonly ICardValidator _cardValidator;
    private readonly ISessionRepository _sessionRepository;
    private readonly ICardRepository _cardRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAuditRepository _auditRepository;
    private readonly IFeeCalculator _feeCalculator;
    private readonly IRateRepository _rateRepository;
    private readonly IDbConnectionFactory _connectionFactory;

    public ParkingService(
        ICardValidator cardValidator,
        ISessionRepository sessionRepository,
        ICardRepository cardRepository,
        IPaymentRepository paymentRepository,
        IAuditRepository auditRepository,
        IFeeCalculator feeCalculator,
        IRateRepository rateRepository,
        IDbConnectionFactory connectionFactory)
    {
        _cardValidator = cardValidator;
        _sessionRepository = sessionRepository;
        _cardRepository = cardRepository;
        _paymentRepository = paymentRepository;
        _auditRepository = auditRepository;
        _feeCalculator = feeCalculator;
        _rateRepository = rateRepository;
        _connectionFactory = connectionFactory;
    }

    public async Task<(EntryResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessEntryAsync(EntryRequest request)
    {
        // 1. Validate card
        var (isValid, card, errorCode, errorMessage) = await _cardValidator.ValidateCardAsync(request.CardId);
        if (!isValid)
            return (null, new ErrorResponse { Error = errorCode!, Message = errorMessage! }, 400);

        // 2. Check no existing active session
        var existingSession = await _sessionRepository.GetActiveByCardIdAsync(request.CardId);
        if (existingSession != null)
            return (null, new ErrorResponse { Error = "DUPLICATE_SESSION", Message = "Card already has an active parking session." }, 409);

        // 3. Generate full session ID
        // If terminal already sends full session ID (P + YYYYMMDD + seq), use it directly
        // Otherwise, generate: P + YYYYMMDD + 7-digit seq
        var entryDateTime = ParseDateTime(request.EntryDate, request.EntryTime);
        string fullSessionId;
        if (request.SessionId.StartsWith("P") && request.SessionId.Length == 16)
        {
            fullSessionId = request.SessionId;
        }
        else
        {
            fullSessionId = $"P{entryDateTime:yyyyMMdd}{request.SessionId.PadLeft(7, '0')}";
        }

        // 4. Create parking session
        var session = new ParkingSession
        {
            SessionId = fullSessionId,
            CardId = request.CardId,
            EntryDate = request.EntryDate,
            EntryTime = request.EntryTime,
            EntryDateTime = entryDateTime,
            Status = "Active",
            PaymentStatus = "Pending"
        };

        await _sessionRepository.CreateAsync(session);

        // 5. Audit log
        await _auditRepository.LogAsync("ENTRY_RECORDED", "ParkingSession", fullSessionId, request.CardId);

        return (new EntryResponse
        {
            Success = true,
            SessionId = fullSessionId,
            CardId = request.CardId,
            EntryDateTime = entryDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            Message = "Entry recorded successfully."
        }, null, 200);
    }

    public async Task<(ExitResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessExitAsync(ExitRequest request)
    {
        // 1. Find active session for card
        var session = await _sessionRepository.GetActiveByCardIdAsync(request.CardId);
        if (session == null)
            return (null, new ErrorResponse { Error = "NO_ACTIVE_SESSION", Message = "No active parking session found for this card." }, 404);

        // 2. Parse exit datetime
        var exitDateTime = ParseDateTime(request.ExitDate, request.ExitTime);

        // 3. Calculate duration and fee
        var durationMinutes = (int)Math.Ceiling((exitDateTime - session.EntryDateTime).TotalMinutes);
        var feeAmount = await _feeCalculator.CalculateFeeAsync(session.EntryDateTime, exitDateTime);

        // 4. Update session with exit info
        session.ExitDate = request.ExitDate;
        session.ExitTime = request.ExitTime;
        session.ExitDateTime = exitDateTime;
        session.DurationMinutes = durationMinutes;
        session.FeeAmount = feeAmount;

        if (request.ModeOfPayment == "PREPAID")
        {
            return await ProcessPrepaidExitAsync(session, exitDateTime, durationMinutes, feeAmount);
        }
        else // CASH
        {
            return await ProcessCashExitAsync(session, request, exitDateTime, durationMinutes, feeAmount);
        }
    }

    private async Task<(ExitResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessPrepaidExitAsync(
        ParkingSession session, DateTime exitDateTime, int durationMinutes, decimal feeAmount)
    {
        // PREPAID exit: one scan — deduct fee from card balance directly
        // 1. Get card balance
        var card = await _cardRepository.GetByCardIdAsync(session.CardId);
        if (card == null)
            return (null, new ErrorResponse { Error = "INVALID_CARD", Message = "Card not found." }, 400);

        // 2. Check if card is Registered (Guest cards have no balance)
        if (card.CardType == "Guest")
            return (null, new ErrorResponse { Error = "NOT_ELIGIBLE", Message = "Guest cards cannot use prepaid exit." }, 400);

        // 3. Check sufficient balance
        if (card.Balance < feeAmount)
        {
            return (new ExitResponse
            {
                Success = false,
                ExitAuthorized = false,
                Error = "INSUFFICIENT_BALANCE",
                SessionId = session.SessionId,
                FeeAmount = feeAmount,
                DurationMinutes = durationMinutes,
                Message = $"Insufficient balance. Fee: ₱{feeAmount:N2}, Balance: ₱{card.Balance:N2}"
            }, null, 402);
        }

        // 4. Process exit + deduct balance in one transaction
        var newBalance = card.Balance - feeAmount;
        var transactionId = Guid.NewGuid();

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Update session with exit info
            await _sessionRepository.UpdateExitAsync(session, transaction);

            // Deduct balance from card
            await _cardRepository.UpdateBalanceAsync(session.CardId, newBalance, transaction);

            // Create payment record
            var payment = new Payment
            {
                TransactionId = transactionId,
                SessionId = session.SessionId,
                CardId = session.CardId,
                Amount = feeAmount,
                ModeOfPayment = "PREPAID",
                Status = "Paid",
                PaidAt = DateTime.UtcNow
            };
            await _paymentRepository.CreateAsync(payment, transaction);

            // Complete session
            await _sessionRepository.CompleteSessionAsync(session.SessionId, "PREPAID", transaction);

            // Audit log
            await _auditRepository.LogAsync("EXIT_AUTHORIZED", "ParkingSession", session.SessionId, session.CardId,
                $"{{\"durationMinutes\":{durationMinutes},\"feeAmount\":{feeAmount},\"modeOfPayment\":\"PREPAID\",\"previousBalance\":{card.Balance},\"newBalance\":{newBalance}}}", transaction);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return (new ExitResponse
        {
            Success = true,
            ExitAuthorized = true,
            SessionId = session.SessionId,
            CardId = session.CardId,
            EntryDateTime = session.EntryDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            ExitDateTime = exitDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            DurationMinutes = durationMinutes,
            FeeAmount = feeAmount,
            PaymentStatus = "Paid",
            ModeOfPayment = "PREPAID",
            Message = $"Exit authorized. Fee: ₱{feeAmount:N2} deducted from balance. Remaining: ₱{newBalance:N2}"
        }, null, 200);
    }

    private async Task<(ExitResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessCashExitAsync(
        ParkingSession session, ExitRequest request, DateTime exitDateTime, int durationMinutes, decimal feeAmount)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Update session with exit info
            await _sessionRepository.UpdateExitAsync(session, transaction);

            // Create payment record
            var payment = new Payment
            {
                TransactionId = Guid.NewGuid(),
                SessionId = session.SessionId,
                CardId = session.CardId,
                Amount = feeAmount,
                ModeOfPayment = "CASH",
                Status = "Paid",
                PaidAt = DateTime.UtcNow
            };
            await _paymentRepository.CreateAsync(payment, transaction);

            // Complete session
            await _sessionRepository.CompleteSessionAsync(session.SessionId, "CASH", transaction);

            // Audit log
            await _auditRepository.LogAsync("EXIT_AUTHORIZED", "ParkingSession", session.SessionId, session.CardId,
                $"{{\"durationMinutes\":{durationMinutes},\"feeAmount\":{feeAmount},\"modeOfPayment\":\"CASH\"}}", transaction);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return (new ExitResponse
        {
            Success = true,
            ExitAuthorized = true,
            SessionId = session.SessionId,
            CardId = session.CardId,
            EntryDateTime = session.EntryDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            ExitDateTime = exitDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            DurationMinutes = durationMinutes,
            FeeAmount = feeAmount,
            PaymentStatus = "Paid",
            ModeOfPayment = "CASH",
            Message = "Exit authorized. Thank you!"
        }, null, 200);
    }

    public async Task<(SessionResponse? Response, ErrorResponse? Error, int StatusCode)> GetSessionAsync(string sessionId)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null)
            return (null, new ErrorResponse { Error = "SESSION_NOT_FOUND", Message = "Parking session not found." }, 404);

        return (new SessionResponse
        {
            SessionId = session.SessionId,
            CardId = session.CardId,
            EntryDateTime = session.EntryDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
            ExitDateTime = session.ExitDateTime?.ToString("yyyy-MM-ddTHH:mm:ss"),
            DurationMinutes = session.DurationMinutes,
            FeeAmount = session.FeeAmount,
            Status = session.Status,
            PaymentStatus = session.PaymentStatus
        }, null, 200);
    }

    public async Task<(CardValidationResponse? Response, ErrorResponse? Error, int StatusCode)> ValidateCardAsync(ValidateCardRequest request)
    {
        var (isValid, card, errorCode, errorMessage) = await _cardValidator.ValidateCardAsync(request.CardId);

        if (!isValid)
            return (null, new ErrorResponse { Error = errorCode!, Message = errorMessage! }, 400);

        var activeSession = await _sessionRepository.GetActiveByCardIdAsync(request.CardId);

        return (new CardValidationResponse
        {
            Valid = true,
            CardId = card!.CardId,
            CardType = card.CardType,
            Status = card.Status,
            HasActiveSession = activeSession != null
        }, null, 200);
    }

    public async Task<(BalanceInquiryResponse? Response, ErrorResponse? Error, int StatusCode)> GetBalanceAsync(BalanceInquiryRequest request)
    {
        // 1. Validate card
        var (isValid, card, errorCode, errorMessage) = await _cardValidator.ValidateCardAsync(request.CardId);
        if (!isValid)
            return (null, new ErrorResponse { Error = errorCode!, Message = errorMessage! }, 400);

        // 2. Check card type — Guest cards have no balance
        if (card!.CardType == "Guest")
            return (null, new ErrorResponse { Error = "NOT_ELIGIBLE", Message = "Guest cards are not eligible for balance inquiry." }, 400);

        // 3. Return balance
        return (new BalanceInquiryResponse
        {
            Success = true,
            CardId = card.CardId,
            CardType = card.CardType,
            Balance = card.Balance,
            Message = "Balance inquiry successful."
        }, null, 200);
    }

    public async Task<(LoadBalanceResponse? Response, ErrorResponse? Error, int StatusCode)> LoadBalanceAsync(LoadBalanceRequest request)
    {
        // 1. Validate card
        var (isValid, card, errorCode, errorMessage) = await _cardValidator.ValidateCardAsync(request.CardId);
        if (!isValid)
            return (null, new ErrorResponse { Error = errorCode!, Message = errorMessage! }, 400);

        // 2. Check card type
        if (card!.CardType == "Guest")
            return (null, new ErrorResponse { Error = "NOT_ELIGIBLE", Message = "Guest cards are not eligible for loading." }, 400);

        // 3. Validate minimum amount
        if (request.Amount < 100m)
            return (null, new ErrorResponse { Error = "INVALID_AMOUNT", Message = "Minimum load amount is ₱100." }, 400);

        // 4. Process load in transaction
        var previousBalance = card.Balance;
        var newBalance = previousBalance + request.Amount;
        var transactionId = Guid.NewGuid();
        var timestamp = DateTime.UtcNow;

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Update card balance
            await _cardRepository.UpdateBalanceAsync(request.CardId, newBalance, transaction);

            // Create payment record (reusing Payments table with ModeOfPayment = "LOAD")
            var payment = new Payment
            {
                TransactionId = transactionId,
                SessionId = "LOAD",  // No session for load transactions
                CardId = request.CardId,
                Amount = request.Amount,
                ModeOfPayment = "LOAD",
                Status = "Paid",
                PaidAt = timestamp
            };
            await _paymentRepository.CreateAsync(payment, transaction);

            // Audit log
            await _auditRepository.LogAsync("BALANCE_LOADED", "Card", request.CardId, request.CardId,
                $"{{\"amount\":{request.Amount},\"previousBalance\":{previousBalance},\"newBalance\":{newBalance},\"transactionId\":\"{transactionId}\"}}", transaction);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        // Generate transaction ID string
        var txnIdStr = $"TXN{timestamp:yyyyMMdd}{transactionId.ToString("N")[..6].ToUpper()}";

        return (new LoadBalanceResponse
        {
            Success = true,
            CardId = request.CardId,
            TransactionId = txnIdStr,
            LoadAmount = request.Amount,
            PreviousBalance = previousBalance,
            NewBalance = newBalance,
            ModeOfPayment = request.ModeOfPayment,
            Timestamp = timestamp.ToString("yyyy-MM-ddTHH:mm:ss"),
            Message = $"Load successful. New balance: ₱{newBalance:N2}"
        }, null, 200);
    }

    public async Task<(TransactionHistoryResponse? Response, ErrorResponse? Error, int StatusCode)> GetTransactionHistoryAsync(TransactionHistoryRequest request)
    {
        // 1. Validate card
        var (isValid, card, errorCode, errorMessage) = await _cardValidator.ValidateCardAsync(request.CardId);
        if (!isValid)
            return (null, new ErrorResponse { Error = errorCode!, Message = errorMessage! }, 400);

        // 2. Fetch paged transactions
        var (payments, totalCount) = await _paymentRepository.GetByCardIdPagedAsync(request.CardId, request.Page, request.PageSize);

        // 3. Map to transaction records
        var transactions = new List<TransactionRecord>();
        foreach (var payment in payments)
        {
            var record = new TransactionRecord
            {
                TransactionId = payment.TransactionId.ToString(),
                Type = payment.ModeOfPayment == "LOAD" ? "LOAD" : "PARKING",
                SessionId = payment.SessionId == "LOAD" ? null : payment.SessionId,
                Amount = payment.Amount,
                ModeOfPayment = payment.ModeOfPayment,
                Status = payment.Status,
                Timestamp = payment.PaidAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? payment.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            // Enrich with session data for parking transactions
            if (record.Type == "PARKING" && payment.SessionId != "LOAD")
            {
                var session = await _sessionRepository.GetByIdAsync(payment.SessionId);
                if (session != null)
                {
                    record.EntryDateTime = session.EntryDateTime.ToString("yyyy-MM-ddTHH:mm:ss");
                    record.ExitDateTime = session.ExitDateTime?.ToString("yyyy-MM-ddTHH:mm:ss");
                    record.DurationMinutes = session.DurationMinutes;
                }
            }

            transactions.Add(record);
        }

        return (new TransactionHistoryResponse
        {
            Success = true,
            CardId = request.CardId,
            TotalRecords = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            Transactions = transactions
        }, null, 200);
    }

    private static DateTime ParseDateTime(string date, string time)
    {
        return DateTime.ParseExact(
            $"{date} {time}",
            "MM/dd/yyyy HH:mm:ss",
            CultureInfo.InvariantCulture);
    }
}
