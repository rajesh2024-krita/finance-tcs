
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace Fintcs.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null ? _mapper.Map<UserDto>(user) : null;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createDto)
    {
        var user = _mapper.Map<AppUser>(createDto);
        user.PasswordHash = HashPassword(createDto.Password);
        var createdUser = await _userRepository.CreateAsync(user);
        return _mapper.Map<UserDto>(createdUser);
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new ArgumentException($"User with id {id} not found");
        }

        _mapper.Map(updateDto, user);
        if (!string.IsNullOrEmpty(updateDto.Password))
        {
            user.PasswordHash = HashPassword(updateDto.Password);
        }
        var updatedUser = await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserDto>(updatedUser);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<UserDto>> GetUsersBySocietyAsync(int societyId)
    {
        var users = await _userRepository.GetBySocietyAsync(societyId);
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    private string HashPassword(string password)
    {
        using var rfc2898 = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes("FintcsSalt"), 10000, HashAlgorithmName.SHA256);
        return Convert.ToBase64String(rfc2898.GetBytes(32));
    }
}
