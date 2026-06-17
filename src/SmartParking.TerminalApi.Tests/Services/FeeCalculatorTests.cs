using FluentAssertions;
using Moq;
using SmartParking.TerminalApi.Data;
using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Models.Entities;
using SmartParking.TerminalApi.Services;
using Xunit;

namespace SmartParking.TerminalApi.Tests.Services;

public class FeeCalculatorTests
{
    private readonly FeeCalculator _calculator;
    private readonly RateConfiguration _defaultRate;

    public FeeCalculatorTests()
    {
        var mockConnectionFactory = new Mock<IDbConnectionFactory>();
        var mockRateRepository = new Mock<IRateRepository>();
        _calculator = new FeeCalculator(mockConnectionFactory.Object, mockRateRepository.Object);

        _defaultRate = new RateConfiguration
        {
            FreeMinutes = 30,
            HourlyRate = 50.00m,
            DailyMaximum = 300.00m,
            LostCardPenalty = 500.00m,
            GracePeriodMinutes = 15
        };
    }

    [Fact]
    public void CalculateFee_Within30MinFreeParking_ReturnsZero()
    {
        // 23 minutes parking - within free period
        var entry = new DateTime(2026, 6, 16, 16, 57, 0);
        var exit = new DateTime(2026, 6, 16, 17, 20, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(0m);
    }

    [Fact]
    public void CalculateFee_Exactly30Min_ReturnsZero()
    {
        var entry = new DateTime(2026, 6, 16, 16, 57, 0);
        var exit = new DateTime(2026, 6, 16, 17, 27, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(0m);
    }

    [Fact]
    public void CalculateFee_33Minutes_Returns50()
    {
        // 33 min total, 3 min billable -> rounds up to 1 hour = P50
        var entry = new DateTime(2026, 6, 16, 16, 57, 0);
        var exit = new DateTime(2026, 6, 16, 17, 30, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(50m);
    }

    [Fact]
    public void CalculateFee_93Minutes_Returns100()
    {
        // 93 min total, 63 min billable -> rounds up to 2 hours = P100
        var entry = new DateTime(2026, 6, 16, 16, 57, 0);
        var exit = new DateTime(2026, 6, 16, 18, 30, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(100m);
    }

    [Fact]
    public void CalculateFee_600Minutes_CapsAtDailyMaximum()
    {
        // 600 min total, 570 min billable -> 10 hours = P500, capped at P300
        var entry = new DateTime(2026, 6, 16, 8, 0, 0);
        var exit = new DateTime(2026, 6, 16, 18, 0, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(300m);
    }

    [Fact]
    public void CalculateFee_61MinutesBillable_RoundsUpTo2Hours()
    {
        // 91 min total, 61 min billable -> rounds up to 2 hours = P100
        var entry = new DateTime(2026, 6, 16, 16, 0, 0);
        var exit = new DateTime(2026, 6, 16, 17, 31, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(100m);
    }

    [Fact]
    public void CalculateFee_ExactlyOneHourBillable_Returns50()
    {
        // 90 min total, 60 min billable -> exactly 1 hour = P50
        var entry = new DateTime(2026, 6, 16, 16, 0, 0);
        var exit = new DateTime(2026, 6, 16, 17, 30, 0);

        var fee = _calculator.CalculateFee(entry, exit, _defaultRate);

        fee.Should().Be(50m);
    }
}
