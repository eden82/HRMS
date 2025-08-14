using Microsoft.AspNetCore.Mvc;
using HRMS.Backend.Models;
using HRMS.Backend.Data;
using HRMS.Backend.DTOs;


[Route("api/[controller]")]
[ApiController]
public class OrganizationController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrganizationController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrganization([FromBody] OrganizationCreateDto dto)
    {
        var organization = new Organization
        {
            Name = dto.Name,
            LogoUrl = dto.LogoUrl,
            TenantId = 1, // or use logic to assign correct tenant
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Organizations.Add(organization);
        await _context.SaveChangesAsync();

        return Ok(organization); // or CreatedAtAction(...) for RESTful design
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrganization(int id, [FromBody] OrganizationUpdateDto dto)
    {
        var org = await _context.Organizations.FindAsync(id);
        if (org == null) return NotFound();

        org.Name = dto.Name ?? org.Name;
        org.LogoUrl = dto.LogoUrl ?? org.LogoUrl;
        org.Timezone = dto.Timezone ?? org.Timezone;
        org.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(org);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrganization(int id)
    {
        var org = await _context.Organizations.FindAsync(id);
        if (org == null) return NotFound();

        _context.Organizations.Remove(org);
        await _context.SaveChangesAsync();
        return NoContent(); // 204
    }


}
