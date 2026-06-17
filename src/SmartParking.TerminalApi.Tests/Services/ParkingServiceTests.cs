using FluentAssertions;
using Moq;
using SmartParking.TerminalApi.Data;
using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Models.Entities;
using SmartParking.TerminalApi.Models.Requests;
using SmartParking.TerminalApi.Services;
using Xunit;

namespace SmartParking.TerminalApi.Tests.Services;

public class ParkingServiceTests
{
    private readonly Mock<ICardValidator> _mockCardValidator;
    private readonly Mock<ISessionRepository> _mockSessionRepo;
    private readonly Mock<ICardRepository> _mockCardRepo;
    private readonly Mock<IPaymentRepository> _mockPaymentRepo;
    private readonly Mock<IAuditRepository> _mockAuditRepo;
    private readonly Mock<IFeeCalculator> _mockFeeCalculator;
    private readonly Mock<IRateRepository> _mockRateRepo;
    private readonly Mock<IDbConnectionFactory> _mockConnectionFactory;
    private readonly ParkingService _service;

    public ParkingServiceTests()
    {
        _mockCardValidator = new Mock<ICardValidator>();
        _mockSessionRepo = new Mock<ISessionRepository>();
        _mockCardRepo = new Mock<ICardRepository>();
        _mockPaymentRepo = new Mock<IPaymentRepository>();
        _mockAuditRepo = new Mock<IAuditRepository>();
        _mockFeeCalculator = new Mock<IFeeCalculator>();
        _mockRateRepo = new Mock<IRateRepository>();
        _mockConnectionFactory = new Mock<IDbConnectionFactory>();

        _service = new ParkingService(
            _mockCardValidator.Object,
            _mockSessionRepo.Object,
            _mockCardRepo.Object,
            _mockPaymentRepo.Object,
            _mockAuditRepo.Object,
            _mockFeeCalculator.Object,
            _mockRateRepo.Object,
            _mockConnectionFactory.Object);
    }

    [Fact]
    public async Task ProcessEntryAsync_ValidCard_ReturnsSuccess()
    {
        // Arrange
        var request = new EntryRequest
        {
            CardId = "3123123123",
            SessionId = "0000001",
            EntryDate = "06/16/2026",
            EntryTime = "16:57:01"
        };

        var card = new Card { CardId = "3123123123", CardType = "Registered", Status = "Active" };
        _mockCardValidator.Setup(x => x.ValidateCardAsync("3123123123"))
            .ReturnsAsync((true, card, (string?)null, (string?)null));
        _mockSessionRepo.Setup(x => x.GetActiveByCardIdAsync("3123123123"))
            .ReturnsAsync((ParkingSession?)null);

        // Act
        var (response, error, statusCode) = await _service.ProcessEntryAsync(request);

        // Assert
        statusCode.Should().Be(200);
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.SessionId.Should().Be("P202606160000001");
        response.CardId.Should().Be("3123123123");
        response.EntryDateTime.Should().Be("2026-06-16T16:57:01");
    }

    [Fact]
    public async Task ProcessEntryAsync_InvalidCard_Returns400()
    {
        var request = new EntryRequest
        {
            CardId = "INVALID",
            SessionId = "0000001",
            EntryDate = "06/16/2026",
            EntryTime = "16:57:01"
        };

        _mockCardValidator.Setup(x => x.ValidateCardAsync("INVALID"))
            .ReturnsAsync((false, (Card?)null, "INVALID_CARD", "Card is not valid or inactive."));

        var (response, error, statusCode) = await _service.ProcessEntryAsync(request);

        statusCode.Should().Be(400);
        error.Should().NotBeNull();
        error!.Error.Should().Be("INVALID_CARD");
    }

    [Fact]
    public async Task ProcessEntryAsync_DuplicateSession_Returns409()
    {
        var request = new EntryRequest
        {
            CardId = "3123123123",
            SessionId = "0000001",
            EntryDate = "06/16/2026",
            EntryTime = "16:57:01"
        };

        var card = new Card { CardId = "3123123123", Status = "Active" };
        _mockCardValidator.Setup(x => x.ValidateCardAsync("3123123123"))
            .ReturnsAsync((true, card, (string?)null, (string?)null));
        _mockSessionRepo.Setup(x => x.GetActiveByCardIdAsync("3123123123"))
            .ReturnsAsync(new ParkingSession { SessionId = "P202606160000001", Status = "Active" });

        var (response, error, statusCode) = await _service.ProcessEntryAsync(request);

        statusCode.Should().Be(409);
        error.Should().NotBeNull();
        error!.Error.Should().Be("DUPLICATE_SESSION");
    }

    [Fact]
    public async Task GetSessionAsync_ExistingSession_ReturnsSession()
    {
        var session = new ParkingSession
        {
            SessionId = "P202606160000001",
            CardId = "3123123123",
            EntryDateTime = new DateTime(2026, 6, 16, 16, 57, 1),
            Status = "Active",
            PaymentStatus = "Pending"
        };
        _mockSessionRepo.Setup(x => x.GetByIdAsync("P202606160000001")).ReturnsAsync(session);

        var (response, error, statusCode) = await _service.GetSessionAsync("P202606160000001");

        statusCode.Should().Be(200);
        response.Should().NotBeNull();
        response!.SessionId.Should().Be("P202606160000001");
        response.Status.Should().Be("Active");
    }

    [Fact]
    public async Task GetSessionAsync_NotFound_Returns404()
    {
        _mockSessionRepo.Setup(x => x.GetByIdAsync("NOTEXIST")).ReturnsAsync((ParkingSession?)null);

        var (response, error, statusCode) = await _service.GetSessionAsync("NOTEXIST");

        statusCode.Should().Be(404);
        error.Should().NotBeNull();
    }

    [Fact]
    public async Task ValidateCardAsync_ActiveCard_ReturnsValid()
    {
        var card = new Card { CardId = "3123123123", CardType = "Registered", Status = "Active" };
        _mockCardValidator.Setup(x => x.ValidateCardAsync("3123123123"))
            .ReturnsAsync((true, card, (string?)null, (string?)null));
        _mockSessionRepo.Setup(x => x.GetActiveByCardIdAsync("3123123123"))
            .ReturnsAsync((ParkingSession?)null);

        var request = new ValidateCardRequest { CardId = "3123123123" };
        var (response, error, statusCode) = await _service.ValidateCardAsync(request);

        statusCode.Should().Be(200);
        response.Should().NotBeNull();
        response!.Valid.Should().BeTrue();
        response.HasActiveSession.Should().BeFalse();
    }

    [Fact]
    public async Task GetBalanceAsync_GuestCard_ReturnsNotEligible()
    {
        var card = new Card { CardId = "3123123108", CardType = "Guest", Status = "Active" };
        _mockCardValidator.Setup(x => x.ValidateCardAsync("3123123108"))
            .ReturnsAsync((true, card, (string?)null, (string?)null));

        var request = new BalanceInquiryRequest { CardId = "3123123108" };
        var (response, error, statusCode) = await _service.GetBalanceAsync(request);

        statusCode.Should().Be(400);
        error.Should().NotBeNull();
        error!.Error.Should().Be("NOT_ELIGIBLE");
    }

    [Fact]
    public async Task GetBalanceAsync_RegisteredCard_ReturnsBalance()
    {
        var card = new Card { CardId = "3123123101", CardType = "Registered", Status = "Active", Balance = 500m };
        _mockCardValidator.Setup(x => x.ValidateCardAsync("3123123101"))
            .ReturnsAsync((true, card, (string?)null, (string?)null));

        var request = new BalanceInquiryRequest { CardId = "3123123101" };
        var (response, error, statusCode) = await _service.GetBalanceAsync(request);

        statusCode.Should().Be(200);
        response.Should().NotBeNull();
        response!.Balance.Should().Be(500m);
    }
}
