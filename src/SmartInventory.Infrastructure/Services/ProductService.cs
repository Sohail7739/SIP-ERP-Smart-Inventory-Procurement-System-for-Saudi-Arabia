using Microsoft.EntityFrameworkCore;
using SmartInventory.Core.DTOs.Common;
using SmartInventory.Core.DTOs.Product;
using SmartInventory.Core.Interfaces;
using SmartInventory.Infrastructure.Data;

namespace SmartInventory.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParams queryParams)
    {
        var query = _context.Products.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(queryParams.Search))
        {
            query = query.Where(p => p.Name.Contains(queryParams.Search) || 
                                   p.Sku.Contains(queryParams.Search) ||
                                   (p.Barcode != null && p.Barcode.Contains(queryParams.Search)));
        }

        if (!string.IsNullOrEmpty(queryParams.Category))
        {
            query = query.Where(p => p.Category == queryParams.Category);
        }

        if (!string.IsNullOrEmpty(queryParams.Barcode))
        {
            query = query.Where(p => p.Barcode == queryParams.Barcode);
        }

        // Apply sorting
        query = queryParams.SortBy.ToLower() switch
        {
            "name" => queryParams.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "sku" => queryParams.SortDescending ? query.OrderByDescending(p => p.Sku) : query.OrderBy(p => p.Sku),
            "category" => queryParams.SortDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
            "costprice" => queryParams.SortDescending ? query.OrderByDescending(p => p.CostPrice) : query.OrderBy(p => p.CostPrice),
            "retailprice" => queryParams.SortDescending ? query.OrderByDescending(p => p.RetailPrice) : query.OrderBy(p => p.RetailPrice),
            "createdat" => queryParams.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
            _ => query.OrderBy(p => p.Name)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Barcode = p.Barcode,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category,
                Unit = p.Unit,
                CostPrice = p.CostPrice,
                RetailPrice = p.RetailPrice,
                ReorderThreshold = p.ReorderThreshold,
                ReorderQuantity = p.ReorderQuantity,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Barcode = p.Barcode,
                Name = p.Name,
                Description = p.Description,
                Category = p.Category,
                Unit = p.Unit,
                CostPrice = p.CostPrice,
                RetailPrice = p.RetailPrice,
                ReorderThreshold = p.ReorderThreshold,
                ReorderQuantity = p.ReorderQuantity,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync();

        return product;
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto createDto)
    {
        var product = new Core.Entities.Product
        {
            Sku = createDto.Sku,
            Barcode = createDto.Barcode,
            Name = createDto.Name,
            Description = createDto.Description,
            Category = createDto.Category,
            Unit = createDto.Unit,
            CostPrice = createDto.CostPrice,
            RetailPrice = createDto.RetailPrice,
            ReorderThreshold = createDto.ReorderThreshold,
            ReorderQuantity = createDto.ReorderQuantity,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Barcode = product.Barcode,
            Name = product.Name,
            Description = product.Description,
            Category = product.Category,
            Unit = product.Unit,
            CostPrice = product.CostPrice,
            RetailPrice = product.RetailPrice,
            ReorderThreshold = product.ReorderThreshold,
            ReorderQuantity = product.ReorderQuantity,
            CreatedAt = product.CreatedAt
        };
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto updateDto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            throw new ArgumentException("Product not found");

        product.Barcode = updateDto.Barcode;
        product.Name = updateDto.Name;
        product.Description = updateDto.Description;
        product.Category = updateDto.Category;
        product.Unit = updateDto.Unit;
        product.CostPrice = updateDto.CostPrice;
        product.RetailPrice = updateDto.RetailPrice;
        product.ReorderThreshold = updateDto.ReorderThreshold;
        product.ReorderQuantity = updateDto.ReorderQuantity;

        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Barcode = product.Barcode,
            Name = product.Name,
            Description = product.Description,
            Category = product.Category,
            Unit = product.Unit,
            CostPrice = product.CostPrice,
            RetailPrice = product.RetailPrice,
            ReorderThreshold = product.ReorderThreshold,
            ReorderQuantity = product.ReorderQuantity,
            CreatedAt = product.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.Id == id);
    }
}
