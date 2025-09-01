
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface ISocietyRepository
{
    Task<IEnumerable<Society>> GetAllAsync();
    Task<Society?> GetByIdAsync(int id);
    Task<Society> CreateAsync(Society society);
    Task<Society> UpdateAsync(Society society);
    Task DeleteAsync(int id);
    Task<IEnumerable<Society>> GetBySocietyAdminAsync(int userId);
}
