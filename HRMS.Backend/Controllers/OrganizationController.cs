using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMS.Backend.Data;
using HRMS.Backend.Models;
using HRMS.Backend.DTOs;

namespace HRMS.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrganizationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Organizations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Organization>>> GetOrganizations()
        {
            return await _context.Organizations.ToListAsync();
        }

        // GET: api/Organizations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Organization>> GetOrganization(int id)
        {
            var org = await _context.Organizations.FindAsync(id);
            if (org == null) return NotFound();
            return org;
        }

        // POST: api/Organizations
        [HttpPost]
        public async Task<ActionResult<Organization>> CreateOrganization([FromBody] OrganizationDto dto)
        {
            // Validate tenant exists dynamically
            var tenantExists = await _context.Tenants.AnyAsync(t => t.Id == dto.TenantId);
            if (!tenantExists)
                return BadRequest($"Tenant with Id={dto.TenantId} does not exist");

            var org = new Organization
            {
                TenantId = dto.TenantId,   // <-- dynamic assignment
                Name = dto.Name,
                Domain = dto.Domain,
                Industry = dto.Industry,
                CompanySize = dto.CompanySize,
                Description = dto.Description,
                CountryCode = dto.CountryCode,
                TimeZone = dto.TimeZone,
                AdminFirstName = dto.AdminFirstName,
                AdminLastName = dto.AdminLastName,
                AdminEmail = dto.AdminEmail,
                AdminPhone = dto.AdminPhone,
                EmployeeManagement = dto.EmployeeManagement,
                AttendanceTimeTracking = dto.AttendanceTimeTracking,
                LeaveManagement = dto.LeaveManagement,
                RecruitmentATS = dto.RecruitmentATS,
                PerformanceManagement = dto.PerformanceManagement,
                TrainingDevelopment = dto.TrainingDevelopment,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Organizations.Add(org);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrganization), new { id = org.Id }, org);
        }

        // PUT: api/Organizations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, [FromBody] OrganizationDto dto)
        {
            var org = await _context.Organizations.FindAsync(id);
            if (org == null) return NotFound();

            // Update string fields safely
            org.Name = dto.Name ?? org.Name;
            org.Domain = dto.Domain ?? org.Domain;
            org.Industry = dto.Industry ?? org.Industry;
            org.CompanySize = dto.CompanySize ?? org.CompanySize;
            org.Description = dto.Description ?? org.Description;
            org.CountryCode = dto.CountryCode ?? org.CountryCode;
            org.TimeZone = dto.TimeZone ?? org.TimeZone;

            org.AdminFirstName = dto.AdminFirstName ?? org.AdminFirstName;
            org.AdminLastName = dto.AdminLastName ?? org.AdminLastName;
            org.AdminEmail = dto.AdminEmail ?? org.AdminEmail;
            org.AdminPhone = dto.AdminPhone ?? org.AdminPhone;

            // Update booleans dynamically
            org.EmployeeManagement = dto.EmployeeManagement;
            org.AttendanceTimeTracking = dto.AttendanceTimeTracking;
            org.LeaveManagement = dto.LeaveManagement;
            org.RecruitmentATS = dto.RecruitmentATS;
            org.PerformanceManagement = dto.PerformanceManagement;
            org.TrainingDevelopment = dto.TrainingDevelopment;

            org.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Error updating organization: {ex.Message}");
            }

            return Ok(org);
        }


        // DELETE: api/Organizations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganization(int id)
        {
            var org = await _context.Organizations.FindAsync(id);
            if (org == null) return NotFound();

            _context.Organizations.Remove(org);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
