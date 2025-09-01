
using Fintcs.API.DTOs;

namespace Fintcs.API.Services;

public interface IVoucherService
{
    Task<IEnumerable<VoucherDto>> GetAllVouchersAsync();
    Task<VoucherDto?> GetVoucherByIdAsync(int id);
    Task<VoucherDto> CreateVoucherAsync(CreateVoucherDto createDto);
    Task<VoucherDto> UpdateVoucherAsync(int id, UpdateVoucherDto updateDto);
    Task DeleteVoucherAsync(int id);
    Task<IEnumerable<VoucherDto>> GetVouchersBySocietyAsync(int societyId);
}
