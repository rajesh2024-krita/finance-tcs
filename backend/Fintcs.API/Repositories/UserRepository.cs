
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly FintcsDbContext _context;

    public UserRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AppUser>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Society)
            .ToListAsync();
    }

    public async Task<AppUser?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.Society)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<AppUser> CreateAsync(AppUser user)
    {
        user.CreatedAt = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<AppUser> UpdateAsync(AppUser user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<AppUser>> GetBySocietyAsync(int societyId)
    {
        return await _context.Users
            .Include(u => u.Society)
            .Where(u => u.SocietyId == societyId)
            .ToListAsync();
    }

    public async Task<AppUser?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.Society)
            .FirstOrDefaultAsync(u => u.Username == username);
    }
}
