
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Data;
using Fintcs.API.Entities;

namespace Fintcs.API.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly FintcsDbContext _context;

    public MemberRepository(FintcsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Member>> GetAllAsync()
    {
        return await _context.Members
            .Include(m => m.Society)
            .ToListAsync();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await _context.Members
            .Include(m => m.Society)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Member> CreateAsync(Member member)
    {
        if (string.IsNullOrEmpty(member.MemNo))
        {
            member.MemNo = await GetNextMemberNoAsync(member.SocietyId);
        }
        member.CreatedAt = DateTime.UtcNow;
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task<Member> UpdateAsync(Member member)
    {
        _context.Members.Update(member);
        await _context.SaveChangesAsync();
        return member;
    }

    public async Task DeleteAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member != null)
        {
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Member>> GetBySocietyAsync(int societyId)
    {
        return await _context.Members
            .Include(m => m.Society)
            .Where(m => m.SocietyId == societyId)
            .ToListAsync();
    }

    public async Task<string> GetNextMemberNoAsync(int societyId)
    {
        var lastMember = await _context.Members
            .Where(m => m.SocietyId == societyId)
            .OrderByDescending(m => m.Id)
            .FirstOrDefaultAsync();

        if (lastMember == null)
        {
            return "MEM_001";
        }

        var lastNumber = int.Parse(lastMember.MemNo.Split('_')[1]);
        return $"MEM_{(lastNumber + 1):D3}";
    }
}
