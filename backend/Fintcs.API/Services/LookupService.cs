
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class LookupService : ILookupService
{
    private readonly ILookupRepository _lookupRepository;
    private readonly IMapper _mapper;

    public LookupService(ILookupRepository lookupRepository, IMapper mapper)
    {
        _lookupRepository = lookupRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LookupDto>> GetLoanTypesAsync()
    {
        var loanTypes = await _lookupRepository.GetLoanTypesAsync();
        return _mapper.Map<IEnumerable<LookupDto>>(loanTypes);
    }

    public async Task<IEnumerable<LookupDto>> GetBanksAsync()
    {
        var banks = await _lookupRepository.GetBanksAsync();
        return _mapper.Map<IEnumerable<LookupDto>>(banks);
    }

    public async Task<IEnumerable<LookupDto>> GetVoucherTypesAsync()
    {
        var voucherTypes = await _lookupRepository.GetVoucherTypesAsync();
        return _mapper.Map<IEnumerable<LookupDto>>(voucherTypes);
    }

    public async Task<IEnumerable<LookupDto>> GetMonthsAsync()
    {
        var months = await _lookupRepository.GetMonthsAsync();
        return _mapper.Map<IEnumerable<LookupDto>>(months);
    }

    public async Task<IEnumerable<LookupDto>> GetYearsAsync()
    {
        var years = await _lookupRepository.GetYearsAsync();
        return _mapper.Map<IEnumerable<LookupDto>>(years);
    }
}
