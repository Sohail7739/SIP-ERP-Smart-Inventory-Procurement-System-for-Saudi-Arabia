using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartInventory.Core.DTOs.Vendor;
using SmartInventory.Core.Interfaces;

namespace SmartInventory.Api.Controllers;

[ApiController]
[Route("api/v1/vendors")]
[Authorize]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetVendors([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var result = await _vendorService.GetPagedAsync(page, pageSize, search);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetVendor(int id)
    {
        var vendor = await _vendorService.GetByIdAsync(id);
        if (vendor == null)
            return NotFound();

        return Ok(vendor);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Procurement")]
    public async Task<IActionResult> CreateVendor([FromBody] CreateVendorDto createDto)
    {
        try
        {
            var vendor = await _vendorService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetVendor), new { id = vendor.Id }, vendor);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Procurement")]
    public async Task<IActionResult> UpdateVendor(int id, [FromBody] UpdateVendorDto updateDto)
    {
        try
        {
            var vendor = await _vendorService.UpdateAsync(id, updateDto);
            return Ok(vendor);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteVendor(int id)
    {
        var success = await _vendorService.DeleteAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
