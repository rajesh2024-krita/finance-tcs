
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member> CreateAsync(Member member);
    Task<Member> UpdateAsync(Member member);
    Task DeleteAsync(int id);
    Task<IEnumerable<Member>> GetBySocietyAsync(int societyId);
    Task<string> GetNextMemberNoAsync(int societyId);
}
