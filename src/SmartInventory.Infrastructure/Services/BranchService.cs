using Microsoft.EntityFrameworkCore;
using SmartInventory.Core.DTOs.Branch;
using SmartInventory.Core.Interfaces;
using SmartInventory.Infrastructure.Data;

namespace SmartInventory.Infrastructure.Services;

public class BranchService : IBranchService
{
    private readonly ApplicationDbContext _context;

    public BranchService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BranchDto>> GetAllAsync()
    {
        return await _context.Branches
            .Select(b => new BranchDto
            {
                Id = b.Id,
                Name = b.Name,
                City = b.City,
                Address = b.Address,
                Phone = b.Phone,
                IsCentral = b.IsCentral
            })
            .ToListAsync();
    }

    public async Task<BranchDto?> GetByIdAsync(int id)
    {
        var branch = await _context.Branches
            .Where(b => b.Id == id)
            .Select(b => new BranchDto
            {
                Id = b.Id,
                Name = b.Name,
                City = b.City,
                Address = b.Address,
                Phone = b.Phone,
                IsCentral = b.IsCentral
            })
            .FirstOrDefaultAsync();

        return branch;
    }

    public async Task<BranchDto> CreateAsync(CreateBranchDto createDto)
    {
        var branch = new Core.Entities.Branch
        {
            Name = createDto.Name,
            City = createDto.City,
            Address = createDto.Address,
            Phone = createDto.Phone,
            IsCentral = createDto.IsCentral
        };

        _context.Branches.Add(branch);
        await _context.SaveChangesAsync();

        return new BranchDto
        {
            Id = branch.Id,
            Name = branch.Name,
            City = branch.City,
            Address = branch.Address,
            Phone = branch.Phone,
            IsCentral = branch.IsCentral
        };
    }

    public async Task<BranchDto> UpdateAsync(int id, UpdateBranchDto updateDto)
    {
        var branch = await _context.Branches.FindAsync(id);
        if (branch == null)
            throw new ArgumentException("Branch not found");

        branch.Name = updateDto.Name;
        branch.City = updateDto.City;
        branch.Address = updateDto.Address;
        branch.Phone = updateDto.Phone;
        branch.IsCentral = updateDto.IsCentral;

        await _context.SaveChangesAsync();

        return new BranchDto
        {
            Id = branch.Id,
            Name = branch.Name,
            City = branch.City,
            Address = branch.Address,
            Phone = branch.Phone,
            IsCentral = branch.IsCentral
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var branch = await _context.Branches.FindAsync(id);
        if (branch == null)
            return false;

        _context.Branches.Remove(branch);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Branches.AnyAsync(b => b.Id == id);
    }
}
