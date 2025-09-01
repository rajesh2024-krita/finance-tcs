
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<MemberDto>>(members);
    }

    public async Task<MemberDto?> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        return member != null ? _mapper.Map<MemberDto>(member) : null;
    }

    public async Task<MemberDto> CreateMemberAsync(CreateMemberDto createDto)
    {
        var member = _mapper.Map<Member>(createDto);
        var createdMember = await _memberRepository.CreateAsync(member);
        return _mapper.Map<MemberDto>(createdMember);
    }

    public async Task<MemberDto> UpdateMemberAsync(int id, UpdateMemberDto updateDto)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            throw new ArgumentException($"Member with id {id} not found");
        }

        _mapper.Map(updateDto, member);
        var updatedMember = await _memberRepository.UpdateAsync(member);
        return _mapper.Map<MemberDto>(updatedMember);
    }

    public async Task DeleteMemberAsync(int id)
    {
        await _memberRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<MemberDto>> GetMembersBySocietyAsync(int societyId)
    {
        var members = await _memberRepository.GetBySocietyAsync(societyId);
        return _mapper.Map<IEnumerable<MemberDto>>(members);
    }
}
