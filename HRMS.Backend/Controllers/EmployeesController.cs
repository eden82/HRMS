using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMS.Backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using HRMS.Backend.Data;

namespace HRMS.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetEmployees()
        {
            var employees = await _context.Employees
                .Include(e => e.Organization)
                .Include(e => e.Department)
                .Include(e => e.Role)
                .ToListAsync();

            var employeeDtos = employees.Select(employee => new EmployeeDto
            {
                EmployeeID = employee.EmployeeID,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Nationality = employee.Nationality,
                MaritalStatus = employee.MaritalStatus,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                EmergencyContact = employee.EmergencyContact,
                JobTitle = employee.JobTitle,
                EmploymentType = employee.EmploymentType,
                Manager = employee.Manager,
                JoiningDate = employee.JoiningDate,
                Salary = employee.Salary,
                Currency = employee.Currency,
                PaymentMethod = employee.PaymentMethod,
                BankAccountNumber = employee.BankAccountNumber,
                TaxIdentificationNumber = employee.TaxIdentificationNumber,
                BenefitsEnrollment = employee.BenefitsEnrollment,
                PassportNumber = employee.PassportNumber,
                ResumePath = employee.ResumePath,
                ContractFilePath = employee.ContractFilePath,
                CertificationPath = employee.CertificationPath,
                Username = employee.Username,
                WorkLocation = employee.WorkLocation,
                ShiftDetails = employee.ShiftDetails,
                OrganizationName = employee.Organization?.Name,
                DepartmentName = employee.Department?.DepartmentName,
                RoleName = employee.Role?.Name,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt,
            }).ToList();

            return Ok(employeeDtos);
        }

        // GET: api/employees/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Organization)
                .Include(e => e.Department)
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.EmployeeID == id);

            if (employee == null)
                return NotFound();

            var employeeDto = new EmployeeDto
            {
                EmployeeID = employee.EmployeeID,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Nationality = employee.Nationality,
                MaritalStatus = employee.MaritalStatus,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                EmergencyContact = employee.EmergencyContact,
                JobTitle = employee.JobTitle,
                EmploymentType = employee.EmploymentType,
                Manager = employee.Manager,
                JoiningDate = employee.JoiningDate,
                Salary = employee.Salary,
                Currency = employee.Currency,
                PaymentMethod = employee.PaymentMethod,
                BankAccountNumber = employee.BankAccountNumber,
                TaxIdentificationNumber = employee.TaxIdentificationNumber,
                BenefitsEnrollment = employee.BenefitsEnrollment,
                PassportNumber = employee.PassportNumber,
                ResumePath = employee.ResumePath,
                ContractFilePath = employee.ContractFilePath,
                CertificationPath = employee.CertificationPath,
                Username = employee.Username,
                WorkLocation = employee.WorkLocation,
                ShiftDetails = employee.ShiftDetails,
                OrganizationName = employee.Organization?.Name,
                DepartmentName = employee.Department?.DepartmentName,
                RoleName = employee.Role?.Name,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt,
            };


            return Ok(employeeDto);
        }


        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            employee.CreatedAt = DateTime.UtcNow;
            employee.UpdatedAt = DateTime.UtcNow;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeID }, employee);
        }

        // PUT: api/employees/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            // Update fields if dto properties are not null (for optional updates)
            if (dto.FirstName != null) employee.FirstName = dto.FirstName;
            if (dto.LastName != null) employee.LastName = dto.LastName;
            if (dto.DateOfBirth.HasValue) employee.DateOfBirth = dto.DateOfBirth.Value;
            if (dto.Gender != null) employee.Gender = dto.Gender;
            if (dto.Nationality != null) employee.Nationality = dto.Nationality;
            if (dto.MaritalStatus != null) employee.MaritalStatus = dto.MaritalStatus;
            if (dto.Email != null) employee.Email = dto.Email;
            if (dto.PhoneNumber != null) employee.PhoneNumber = dto.PhoneNumber;
            if (dto.Address != null) employee.Address = dto.Address;
            if (dto.EmergencyContact != null) employee.EmergencyContact = dto.EmergencyContact;
            if (dto.JobTitle != null) employee.JobTitle = dto.JobTitle;
            if (dto.EmploymentType != null) employee.EmploymentType = dto.EmploymentType;
            if (dto.Manager != null) employee.Manager = dto.Manager;
            if (dto.JoiningDate.HasValue) employee.JoiningDate = dto.JoiningDate.Value;
            if (dto.Salary != null) employee.Salary = dto.Salary;
            if (dto.Currency != null) employee.Currency = dto.Currency;
            if (dto.PaymentMethod != null) employee.PaymentMethod = dto.PaymentMethod;
            if (dto.BankAccountNumber != null) employee.BankAccountNumber = dto.BankAccountNumber;
            if (dto.TaxIdentificationNumber != null) employee.TaxIdentificationNumber = dto.TaxIdentificationNumber;
            if (dto.BenefitsEnrollment != null) employee.BenefitsEnrollment = dto.BenefitsEnrollment;
            if (dto.PassportNumber != null) employee.PassportNumber = dto.PassportNumber;
            if (dto.ResumePath != null) employee.ResumePath = dto.ResumePath;
            if (dto.ContractFilePath != null) employee.ContractFilePath = dto.ContractFilePath;
            if (dto.CertificationPath != null) employee.CertificationPath = dto.CertificationPath;
            if (dto.Username != null) employee.Username = dto.Username;
            if (dto.PasswordHash != null) employee.PasswordHash = dto.PasswordHash; // Be careful updating passwords!
            if (dto.WorkLocation != null) employee.WorkLocation = dto.WorkLocation;
            if (dto.ShiftDetails != null) employee.ShiftDetails = dto.ShiftDetails;
            if (dto.DepartmentId.HasValue) employee.DepartmentId = dto.DepartmentId.Value;
            if (dto.RoleId.HasValue) employee.RoleId = dto.RoleId.Value;
            if (dto.OrganizationId.HasValue) employee.OrganizationId = dto.OrganizationId.Value;

            employee.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.EmployeeID == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }


        // DELETE: api/employees/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.EmployeeID == id);
        }
    }
}
