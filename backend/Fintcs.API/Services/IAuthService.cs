
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}
