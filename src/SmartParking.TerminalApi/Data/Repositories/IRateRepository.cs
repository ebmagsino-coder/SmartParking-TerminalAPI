using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public interface IRateRepository
{
    Task<RateConfiguration?> GetActiveRateAsync();
}
