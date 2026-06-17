using Dapper;
using SmartParking.TerminalApi.Data;
using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Services;

public class FeeCalculator : IFeeCalculator
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IRateRepository _rateRepository;

    public FeeCalculator(IDbConnectionFactory connectionFactory, IRateRepository rateRepository)
    {
        _connectionFactory = connectionFactory;
        _rateRepository = rateRepository;
    }

    /// <summary>
    /// Calculates parking fee using the SQL function fn_CalculateParkingFee.
    /// Falls back to C# implementation if the stored function is unavailable.
    /// </summary>
    public async Task<decimal> CalculateFeeAsync(DateTime entryDateTime, DateTime exitDateTime)
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT dbo.fn_CalculateParkingFee(@EntryDateTime, @ExitDateTime)";

            var fee = await connection.QueryFirstOrDefaultAsync<decimal>(sql, new
            {
                EntryDateTime = entryDateTime,
                ExitDateTime = exitDateTime
            });

            return fee;
        }
        catch
        {
            // Fallback to C# calculation if stored function fails
            var rate = await _rateRepository.GetActiveRateAsync();
            if (rate == null) return 0m;

            return CalculateFee(entryDateTime, exitDateTime, rate);
        }
    }

    /// <summary>
    /// C# fallback fee calculation matching the SQL fn_CalculateParkingFee logic.
    /// </summary>
    public decimal CalculateFee(DateTime entryDateTime, DateTime exitDateTime, RateConfiguration rate)
    {
        var totalMinutes = (int)Math.Ceiling((exitDateTime - entryDateTime).TotalMinutes);

        if (totalMinutes <= rate.FreeMinutes)
            return 0m;

        var billableMinutes = totalMinutes - rate.FreeMinutes;
        var billableHours = (int)Math.Ceiling(billableMinutes / 60.0);
        var fee = billableHours * rate.HourlyRate;

        return Math.Min(fee, rate.DailyMaximum);
    }
}
