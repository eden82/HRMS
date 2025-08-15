using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Backend.Models
{
    public class Organization
    {
        [Key]
        public int Id { get; set; }

        // =========================
        // Organization Details
        // =========================
        [Required, MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Domain { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Industry { get; set; }

        [MaxLength(50)]
        public string? CompanySize { get; set; }

        public string? Description { get; set; }

        [MaxLength(2)]
        public string? CountryCode { get; set; }

        [MaxLength(100)]
        public string? TimeZone { get; set; }

        // =========================
        // Primary Admin
        // =========================
        [Required, MaxLength(100)]
        public string AdminFirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string AdminLastName { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string AdminEmail { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? AdminPhone { get; set; }

        // =========================
        // Module Toggles
        // =========================
        public bool EmployeeManagement { get; set; } = true;
        public bool AttendanceTimeTracking { get; set; } = false;
        public bool LeaveManagement { get; set; } = false;
        public bool RecruitmentATS { get; set; } = false;
        public bool PerformanceManagement { get; set; } = false;
        public bool TrainingDevelopment { get; set; } = false;

        public int TenantId { get; set; }
        public Tenant Tenant { get; set; } = null!;

        // =========================
        // Timestamps
        // =========================
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
