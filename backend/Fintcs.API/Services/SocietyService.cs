
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class SocietyService : ISocietyService
{
    private readonly ISocietyRepository _societyRepository;
    private readonly IMapper _mapper;

    public SocietyService(ISocietyRepository societyRepository, IMapper mapper)
    {
        _societyRepository = societyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SocietyDto>> GetAllSocietiesAsync()
    {
        var societies = await _societyRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<SocietyDto>>(societies);
    }

    public async Task<SocietyDto?> GetSocietyByIdAsync(int id)
    {
        var society = await _societyRepository.GetByIdAsync(id);
        return society != null ? _mapper.Map<SocietyDto>(society) : null;
    }

    public async Task<SocietyDto> CreateSocietyAsync(CreateSocietyDto createDto)
    {
        var society = _mapper.Map<Society>(createDto);
        var createdSociety = await _societyRepository.CreateAsync(society);
        return _mapper.Map<SocietyDto>(createdSociety);
    }

    public async Task<SocietyDto> UpdateSocietyAsync(int id, UpdateSocietyDto updateDto)
    {
        var society = await _societyRepository.GetByIdAsync(id);
        if (society == null)
        {
            throw new ArgumentException($"Society with id {id} not found");
        }

        _mapper.Map(updateDto, society);
        var updatedSociety = await _societyRepository.UpdateAsync(society);
        return _mapper.Map<SocietyDto>(updatedSociety);
    }

    public async Task DeleteSocietyAsync(int id)
    {
        await _societyRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<SocietyDto>> GetSocietiesByAdminAsync(int userId)
    {
        var societies = await _societyRepository.GetBySocietyAdminAsync(userId);
        return _mapper.Map<IEnumerable<SocietyDto>>(societies);
    }
}
