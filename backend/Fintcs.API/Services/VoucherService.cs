
using AutoMapper;
using Fintcs.API.DTOs;
using Fintcs.API.Entities;
using Fintcs.API.Repositories;

namespace Fintcs.API.Services;

public class VoucherService : IVoucherService
{
    private readonly IVoucherRepository _voucherRepository;
    private readonly IMapper _mapper;

    public VoucherService(IVoucherRepository voucherRepository, IMapper mapper)
    {
        _voucherRepository = voucherRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VoucherDto>> GetAllVouchersAsync()
    {
        var vouchers = await _voucherRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<VoucherDto>>(vouchers);
    }

    public async Task<VoucherDto?> GetVoucherByIdAsync(int id)
    {
        var voucher = await _voucherRepository.GetByIdAsync(id);
        return voucher != null ? _mapper.Map<VoucherDto>(voucher) : null;
    }

    public async Task<VoucherDto> CreateVoucherAsync(CreateVoucherDto createDto)
    {
        var voucher = _mapper.Map<Voucher>(createDto);
        var createdVoucher = await _voucherRepository.CreateAsync(voucher);
        return _mapper.Map<VoucherDto>(createdVoucher);
    }

    public async Task<VoucherDto> UpdateVoucherAsync(int id, UpdateVoucherDto updateDto)
    {
        var voucher = await _voucherRepository.GetByIdAsync(id);
        if (voucher == null)
        {
            throw new ArgumentException($"Voucher with id {id} not found");
        }

        _mapper.Map(updateDto, voucher);
        var updatedVoucher = await _voucherRepository.UpdateAsync(voucher);
        return _mapper.Map<VoucherDto>(updatedVoucher);
    }

    public async Task DeleteVoucherAsync(int id)
    {
        await _voucherRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<VoucherDto>> GetVouchersBySocietyAsync(int societyId)
    {
        var vouchers = await _voucherRepository.GetBySocietyAsync(societyId);
        return _mapper.Map<IEnumerable<VoucherDto>>(vouchers);
    }
}
