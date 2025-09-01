
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class MonthlyDemandRepository : IMonthlyDemandRepository
{
    private readonly FintcsDbContext _context;

    public MonthlyDemandRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MonthlyDemandHeader>> GetAllAsync()
    {
        return await _context.MonthlyDemandHeaders
            .Include(m => m.Society)
            .Include(m => m.Month)
            .Include(m => m.Year)
            .Include(m => m.Rows)
            .ToListAsync();
    }

    public async Task<MonthlyDemandHeader?> GetByIdAsync(int id)
    {
        return await _context.MonthlyDemandHeaders
            .Include(m => m.Society)
            .Include(m => m.Month)
            .Include(m => m.Year)
            .Include(m => m.Rows)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<MonthlyDemandHeader> CreateAsync(MonthlyDemandHeader demand)
    {
        demand.CreatedAt = DateTime.UtcNow;
        _context.MonthlyDemandHeaders.Add(demand);
        await _context.SaveChangesAsync();
        return demand;
    }

    public async Task<MonthlyDemandHeader> UpdateAsync(MonthlyDemandHeader demand)
    {
        _context.MonthlyDemandHeaders.Update(demand);
        await _context.SaveChangesAsync();
        return demand;
    }

    public async Task DeleteAsync(int id)
    {
        var demand = await _context.MonthlyDemandHeaders.FindAsync(id);
        if (demand != null)
        {
            _context.MonthlyDemandHeaders.Remove(demand);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MonthlyDemandHeader>> GetBySocietyAsync(int societyId)
    {
        return await _context.MonthlyDemandHeaders
            .Include(m => m.Month)
            .Include(m => m.Year)
            .Include(m => m.Rows)
            .Where(m => m.SocietyId == societyId)
            .ToListAsync();
    }
}
