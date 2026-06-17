using SmartParking.TerminalApi.Models.Requests;
using SmartParking.TerminalApi.Models.Responses;

namespace SmartParking.TerminalApi.Services;

public interface IParkingService
{
    Task<(EntryResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessEntryAsync(EntryRequest request);
    Task<(ExitResponse? Response, ErrorResponse? Error, int StatusCode)> ProcessExitAsync(ExitRequest request);
    Task<(SessionResponse? Response, ErrorResponse? Error, int StatusCode)> GetSessionAsync(string sessionId);
    Task<(CardValidationResponse? Response, ErrorResponse? Error, int StatusCode)> ValidateCardAsync(ValidateCardRequest request);
    Task<(BalanceInquiryResponse? Response, ErrorResponse? Error, int StatusCode)> GetBalanceAsync(BalanceInquiryRequest request);
    Task<(LoadBalanceResponse? Response, ErrorResponse? Error, int StatusCode)> LoadBalanceAsync(LoadBalanceRequest request);
    Task<(TransactionHistoryResponse? Response, ErrorResponse? Error, int StatusCode)> GetTransactionHistoryAsync(TransactionHistoryRequest request);
}
