
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class MonthlyDemandService : IMonthlyDemandService
{
    private readonly IMonthlyDemandRepository _demandRepository;
    private readonly IMapper _mapper;

    public MonthlyDemandService(IMonthlyDemandRepository demandRepository, IMapper mapper)
    {
        _demandRepository = demandRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MonthlyDemandDto>> GetAllMonthlyDemandsAsync()
    {
        var demands = await _demandRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<MonthlyDemandDto>>(demands);
    }

    public async Task<MonthlyDemandDto?> GetMonthlyDemandByIdAsync(int id)
    {
        var demand = await _demandRepository.GetByIdAsync(id);
        return demand != null ? _mapper.Map<MonthlyDemandDto>(demand) : null;
    }

    public async Task<MonthlyDemandDto> CreateMonthlyDemandAsync(CreateMonthlyDemandDto createDto)
    {
        var demand = _mapper.Map<MonthlyDemandHeader>(createDto);
        var createdDemand = await _demandRepository.CreateAsync(demand);
        return _mapper.Map<MonthlyDemandDto>(createdDemand);
    }

    public async Task<MonthlyDemandDto> UpdateMonthlyDemandAsync(int id, UpdateMonthlyDemandDto updateDto)
    {
        var demand = await _demandRepository.GetByIdAsync(id);
        if (demand == null)
        {
            throw new ArgumentException($"Monthly demand with id {id} not found");
        }

        _mapper.Map(updateDto, demand);
        var updatedDemand = await _demandRepository.UpdateAsync(demand);
        return _mapper.Map<MonthlyDemandDto>(updatedDemand);
    }

    public async Task DeleteMonthlyDemandAsync(int id)
    {
        await _demandRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<MonthlyDemandDto>> GetMonthlyDemandsBySocietyAsync(int societyId)
    {
        var demands = await _demandRepository.GetBySocietyAsync(societyId);
        return _mapper.Map<IEnumerable<MonthlyDemandDto>>(demands);
    }
}
