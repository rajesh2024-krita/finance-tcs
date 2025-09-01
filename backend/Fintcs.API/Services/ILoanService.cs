
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllLoansAsync();
    Task<LoanDto?> GetLoanByIdAsync(int id);
    Task<LoanDto> CreateLoanAsync(CreateLoanDto createDto);
    Task<LoanDto> UpdateLoanAsync(int id, UpdateLoanDto updateDto);
    Task DeleteLoanAsync(int id);
    Task<IEnumerable<LoanDto>> GetLoansBySocietyAsync(int societyId);
    Task<IEnumerable<LoanDto>> GetLoansByMemberAsync(int memberId);
}
