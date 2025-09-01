
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface ILookupService
{
    Task<IEnumerable<LookupDto>> GetLoanTypesAsync();
    Task<IEnumerable<LookupDto>> GetBanksAsync();
    Task<IEnumerable<LookupDto>> GetVoucherTypesAsync();
    Task<IEnumerable<LookupDto>> GetMonthsAsync();
    Task<IEnumerable<LookupDto>> GetYearsAsync();
}
