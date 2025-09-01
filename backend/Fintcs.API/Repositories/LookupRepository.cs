
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class LookupRepository : ILookupRepository
{
    private readonly FintcsDbContext _context;

    public LookupRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LoanType>> GetLoanTypesAsync()
    {
        return await _context.LoanTypes.ToListAsync();
    }

    public async Task<IEnumerable<Bank>> GetBanksAsync()
    {
        return await _context.Banks.ToListAsync();
    }

    public async Task<IEnumerable<VoucherType>> GetVoucherTypesAsync()
    {
        return await _context.VoucherTypes.ToListAsync();
    }

    public async Task<IEnumerable<Month>> GetMonthsAsync()
    {
        return await _context.Months.ToListAsync();
    }

    public async Task<IEnumerable<Year>> GetYearsAsync()
    {
        return await _context.Years.ToListAsync();
    }
}
