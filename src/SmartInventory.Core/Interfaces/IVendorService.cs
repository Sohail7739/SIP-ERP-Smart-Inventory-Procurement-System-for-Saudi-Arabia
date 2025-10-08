using SmartInventory.Core.DTOs.Common;
using SmartInventory.Core.DTOs.Vendor;

namespace SmartInventory.Core.Interfaces;

public interface IVendorService
{
    Task<PagedResult<VendorDto>> GetPagedAsync(int page = 1, int pageSize = 10, string? search = null);
    Task<VendorDto?> GetByIdAsync(int id);
    Task<VendorDto> CreateAsync(CreateVendorDto createDto);
    Task<VendorDto> UpdateAsync(int id, UpdateVendorDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
