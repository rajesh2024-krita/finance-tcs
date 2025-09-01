
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface IMonthlyDemandRepository
{
    Task<IEnumerable<MonthlyDemandHeader>> GetAllAsync();
    Task<MonthlyDemandHeader?> GetByIdAsync(int id);
    Task<MonthlyDemandHeader> CreateAsync(MonthlyDemandHeader demand);
    Task<MonthlyDemandHeader> UpdateAsync(MonthlyDemandHeader demand);
    Task DeleteAsync(int id);
    Task<IEnumerable<MonthlyDemandHeader>> GetBySocietyAsync(int societyId);
}
