
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly FintcsDbContext _context;

    public LoanRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Member)
            .Include(l => l.Society)
            .Include(l => l.LoanType)
            .ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(int id)
    {
        return await _context.Loans
            .Include(l => l.Member)
            .Include(l => l.Society)
            .Include(l => l.LoanType)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Loan> CreateAsync(Loan loan)
    {
        if (string.IsNullOrEmpty(loan.LoanNo))
        {
            loan.LoanNo = await GetNextLoanNoAsync();
        }
        loan.CreatedAt = DateTime.UtcNow;
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan> UpdateAsync(Loan loan)
    {
        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task DeleteAsync(int id)
    {
        var loan = await _context.Loans.FindAsync(id);
        if (loan != null)
        {
            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Loan>> GetBySocietyAsync(int societyId)
    {
        return await _context.Loans
            .Include(l => l.Member)
            .Include(l => l.LoanType)
            .Where(l => l.SocietyId == societyId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetByMemberAsync(int memberId)
    {
        return await _context.Loans
            .Include(l => l.Member)
            .Include(l => l.LoanType)
            .Where(l => l.MemberId == memberId)
            .ToListAsync();
    }

    public async Task<string> GetNextLoanNoAsync()
    {
        var lastLoan = await _context.Loans
            .OrderByDescending(l => l.Id)
            .FirstOrDefaultAsync();

        if (lastLoan == null)
        {
            return "LOAN_000001";
        }

        var lastNumber = int.Parse(lastLoan.LoanNo.Split('_')[1]);
        return $"LOAN_{(lastNumber + 1):D6}";
    }
}
