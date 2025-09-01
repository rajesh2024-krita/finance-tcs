
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface ILookupRepository
{
    Task<IEnumerable<LoanType>> GetLoanTypesAsync();
    Task<IEnumerable<Bank>> GetBanksAsync();
    Task<IEnumerable<VoucherType>> GetVoucherTypesAsync();
    Task<IEnumerable<Month>> GetMonthsAsync();
    Task<IEnumerable<Year>> GetYearsAsync();
}
