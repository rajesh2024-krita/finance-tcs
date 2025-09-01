
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface IVoucherRepository
{
    Task<IEnumerable<Voucher>> GetAllAsync();
    Task<Voucher?> GetByIdAsync(int id);
    Task<Voucher> CreateAsync(Voucher voucher);
    Task<Voucher> UpdateAsync(Voucher voucher);
    Task DeleteAsync(int id);
    Task<IEnumerable<Voucher>> GetBySocietyAsync(int societyId);
    Task<string> GetNextVoucherNoAsync();
}
