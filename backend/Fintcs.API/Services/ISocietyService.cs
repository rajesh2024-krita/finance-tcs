
using Fintcs.API.DTOs;
using Fintcs.API.Entities;

namespace Fintcs.API.Services;

public interface ISocietyService
{
    Task<IEnumerable<SocietyDto>> GetAllSocietiesAsync();
    Task<SocietyDto?> GetSocietyByIdAsync(int id);
    Task<SocietyDto> CreateSocietyAsync(CreateSocietyDto createDto);
    Task<SocietyDto> UpdateSocietyAsync(int id, UpdateSocietyDto updateDto);
    Task DeleteSocietyAsync(int id);
    Task<IEnumerable<SocietyDto>> GetSocietiesByAdminAsync(int userId);
}
