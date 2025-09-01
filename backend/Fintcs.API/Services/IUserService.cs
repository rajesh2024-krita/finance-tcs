
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(CreateUserDto createDto);
    Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateDto);
    Task DeleteUserAsync(int id);
    Task<IEnumerable<UserDto>> GetUsersBySocietyAsync(int societyId);
}
