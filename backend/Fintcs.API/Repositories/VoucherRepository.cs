
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class VoucherRepository : IVoucherRepository
{
    private readonly FintcsDbContext _context;

    public VoucherRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Voucher>> GetAllAsync()
    {
        return await _context.Vouchers
            .Include(v => v.Society)
            .Include(v => v.VoucherType)
            .Include(v => v.Month)
            .Include(v => v.Year)
            .Include(v => v.VoucherLines)
            .ToListAsync();
    }

    public async Task<Voucher?> GetByIdAsync(int id)
    {
        return await _context.Vouchers
            .Include(v => v.Society)
            .Include(v => v.VoucherType)
            .Include(v => v.Month)
            .Include(v => v.Year)
            .Include(v => v.VoucherLines)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<Voucher> CreateAsync(Voucher voucher)
    {
        if (string.IsNullOrEmpty(voucher.VoucherNo))
        {
            voucher.VoucherNo = await GetNextVoucherNoAsync();
        }
        voucher.CreatedAt = DateTime.UtcNow;
        _context.Vouchers.Add(voucher);
        await _context.SaveChangesAsync();
        return voucher;
    }

    public async Task<Voucher> UpdateAsync(Voucher voucher)
    {
        _context.Vouchers.Update(voucher);
        await _context.SaveChangesAsync();
        return voucher;
    }

    public async Task DeleteAsync(int id)
    {
        var voucher = await _context.Vouchers.FindAsync(id);
        if (voucher != null)
        {
            _context.Vouchers.Remove(voucher);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Voucher>> GetBySocietyAsync(int societyId)
    {
        return await _context.Vouchers
            .Include(v => v.VoucherType)
            .Include(v => v.Month)
            .Include(v => v.Year)
            .Include(v => v.VoucherLines)
            .Where(v => v.SocietyId == societyId)
            .ToListAsync();
    }

    public async Task<string> GetNextVoucherNoAsync()
    {
        var lastVoucher = await _context.Vouchers
            .OrderByDescending(v => v.Id)
            .FirstOrDefaultAsync();

        if (lastVoucher == null)
        {
            return "VCH_000001";
        }

        var lastNumber = int.Parse(lastVoucher.VoucherNo.Split('_')[1]);
        return $"VCH_{(lastNumber + 1):D6}";
    }
}
