using SmartInventory.Core.DTOs.Branch;

namespace SmartInventory.Core.Interfaces;

public interface IBranchService
{
    Task<IEnumerable<BranchDto>> GetAllAsync();
    Task<BranchDto?> GetByIdAsync(int id);
    Task<BranchDto> CreateAsync(CreateBranchDto createDto);
    Task<BranchDto> UpdateAsync(int id, UpdateBranchDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
