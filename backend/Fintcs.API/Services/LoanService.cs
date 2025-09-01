
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IMapper _mapper;

    public LoanService(ILoanRepository loanRepository, IMapper mapper)
    {
        _loanRepository = loanRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync()
    {
        var loans = await _loanRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<LoanDto?> GetLoanByIdAsync(int id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        return loan != null ? _mapper.Map<LoanDto>(loan) : null;
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto createDto)
    {
        var loan = _mapper.Map<Loan>(createDto);
        var createdLoan = await _loanRepository.CreateAsync(loan);
        return _mapper.Map<LoanDto>(createdLoan);
    }

    public async Task<LoanDto> UpdateLoanAsync(int id, UpdateLoanDto updateDto)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        if (loan == null)
        {
            throw new ArgumentException($"Loan with id {id} not found");
        }

        _mapper.Map(updateDto, loan);
        var updatedLoan = await _loanRepository.UpdateAsync(loan);
        return _mapper.Map<LoanDto>(updatedLoan);
    }

    public async Task DeleteLoanAsync(int id)
    {
        await _loanRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<LoanDto>> GetLoansBySocietyAsync(int societyId)
    {
        var loans = await _loanRepository.GetBySocietyAsync(societyId);
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<IEnumerable<LoanDto>> GetLoansByMemberAsync(int memberId)
    {
        var loans = await _loanRepository.GetByMemberAsync(memberId);
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }
}
