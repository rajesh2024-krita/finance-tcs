
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface IMonthlyDemandService
{
    Task<IEnumerable<MonthlyDemandDto>> GetAllMonthlyDemandsAsync();
    Task<MonthlyDemandDto?> GetMonthlyDemandByIdAsync(int id);
    Task<MonthlyDemandDto> CreateMonthlyDemandAsync(CreateMonthlyDemandDto createDto);
    Task<MonthlyDemandDto> UpdateMonthlyDemandAsync(int id, UpdateMonthlyDemandDto updateDto);
    Task DeleteMonthlyDemandAsync(int id);
    Task<IEnumerable<MonthlyDemandDto>> GetMonthlyDemandsBySocietyAsync(int societyId);
}
