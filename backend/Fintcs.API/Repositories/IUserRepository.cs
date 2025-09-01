
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<AppUser>> GetAllAsync();
    Task<AppUser?> GetByIdAsync(int id);
    Task<AppUser> CreateAsync(AppUser user);
    Task<AppUser> UpdateAsync(AppUser user);
    Task DeleteAsync(int id);
    Task<IEnumerable<AppUser>> GetBySocietyAsync(int societyId);
    Task<AppUser?> GetByUsernameAsync(string username);
}
