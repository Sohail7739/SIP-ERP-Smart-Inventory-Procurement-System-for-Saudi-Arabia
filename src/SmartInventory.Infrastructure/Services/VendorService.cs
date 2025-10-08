using Microsoft.EntityFrameworkCore;
using SmartInventory.Core.DTOs.Common;
using SmartInventory.Core.DTOs.Vendor;
using SmartInventory.Core.Interfaces;
using SmartInventory.Infrastructure.Data;

namespace SmartInventory.Infrastructure.Services;

public class VendorService : IVendorService
{
    private readonly ApplicationDbContext _context;

    public VendorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<VendorDto>> GetPagedAsync(int page = 1, int pageSize = 10, string? search = null)
    {
        var query = _context.Vendors.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(v => v.Name.Contains(search) || 
                                   (v.ContactName != null && v.ContactName.Contains(search)) ||
                                   (v.Email != null && v.Email.Contains(search)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(v => v.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VendorDto
            {
                Id = v.Id,
                Name = v.Name,
                ContactName = v.ContactName,
                Phone = v.Phone,
                Email = v.Email,
                Address = v.Address,
                Rating = v.Rating,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<VendorDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<VendorDto?> GetByIdAsync(int id)
    {
        var vendor = await _context.Vendors
            .Where(v => v.Id == id)
            .Select(v => new VendorDto
            {
                Id = v.Id,
                Name = v.Name,
                ContactName = v.ContactName,
                Phone = v.Phone,
                Email = v.Email,
                Address = v.Address,
                Rating = v.Rating,
                CreatedAt = v.CreatedAt
            })
            .FirstOrDefaultAsync();

        return vendor;
    }

    public async Task<VendorDto> CreateAsync(CreateVendorDto createDto)
    {
        var vendor = new Core.Entities.Vendor
        {
            Name = createDto.Name,
            ContactName = createDto.ContactName,
            Phone = createDto.Phone,
            Email = createDto.Email,
            Address = createDto.Address,
            Rating = createDto.Rating,
            CreatedAt = DateTime.UtcNow
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync();

        return new VendorDto
        {
            Id = vendor.Id,
            Name = vendor.Name,
            ContactName = vendor.ContactName,
            Phone = vendor.Phone,
            Email = vendor.Email,
            Address = vendor.Address,
            Rating = vendor.Rating,
            CreatedAt = vendor.CreatedAt
        };
    }

    public async Task<VendorDto> UpdateAsync(int id, UpdateVendorDto updateDto)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null)
            throw new ArgumentException("Vendor not found");

        vendor.Name = updateDto.Name;
        vendor.ContactName = updateDto.ContactName;
        vendor.Phone = updateDto.Phone;
        vendor.Email = updateDto.Email;
        vendor.Address = updateDto.Address;
        vendor.Rating = updateDto.Rating;

        await _context.SaveChangesAsync();

        return new VendorDto
        {
            Id = vendor.Id,
            Name = vendor.Name,
            ContactName = vendor.ContactName,
            Phone = vendor.Phone,
            Email = vendor.Email,
            Address = vendor.Address,
            Rating = vendor.Rating,
            CreatedAt = vendor.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null)
            return false;

        _context.Vendors.Remove(vendor);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Vendors.AnyAsync(v => v.Id == id);
    }
}
