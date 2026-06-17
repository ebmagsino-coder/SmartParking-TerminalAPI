using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Services;

public interface IFeeCalculator
{
    Task<decimal> CalculateFeeAsync(DateTime entryDateTime, DateTime exitDateTime);
    decimal CalculateFee(DateTime entryDateTime, DateTime exitDateTime, RateConfiguration rate);
}
