
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class SocietyRepository : ISocietyRepository
{
    private readonly FintcsDbContext _context;

    public SocietyRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Society>> GetAllAsync()
    {
        return await _context.Societies
            .Include(s => s.Users)
            .Include(s => s.Members)
            .ToListAsync();
    }

    public async Task<Society?> GetByIdAsync(int id)
    {
        return await _context.Societies
            .Include(s => s.Users)
            .Include(s => s.Members)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Society> CreateAsync(Society society)
    {
        society.CreatedAt = DateTime.UtcNow;
        _context.Societies.Add(society);
        await _context.SaveChangesAsync();
        return society;
    }

    public async Task<Society> UpdateAsync(Society society)
    {
        _context.Societies.Update(society);
        await _context.SaveChangesAsync();
        return society;
    }

    public async Task DeleteAsync(int id)
    {
        var society = await _context.Societies.FindAsync(id);
        if (society != null)
        {
            _context.Societies.Remove(society);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Society>> GetBySocietyAdminAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user?.SocietyId != null)
        {
            var society = await GetByIdAsync(user.SocietyId.Value);
            return society != null ? new[] { society } : new Society[0];
        }
        return new Society[0];
    }
}
