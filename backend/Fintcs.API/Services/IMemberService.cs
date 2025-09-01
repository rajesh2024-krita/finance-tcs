
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetAllMembersAsync();
    Task<MemberDto?> GetMemberByIdAsync(int id);
    Task<MemberDto> CreateMemberAsync(CreateMemberDto createDto);
    Task<MemberDto> UpdateMemberAsync(int id, UpdateMemberDto updateDto);
    Task DeleteMemberAsync(int id);
    Task<IEnumerable<MemberDto>> GetMembersBySocietyAsync(int societyId);
}
