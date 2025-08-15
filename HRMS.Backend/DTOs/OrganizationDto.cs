namespace HRMS.Backend.DTOs
{
    public class OrganizationDto
    {
        public int TenantId { get; set; }
        // Organization Info
        public string Name { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string? Industry { get; set; }
        public string? CompanySize { get; set; }
        public string? Description { get; set; }
        public string? CountryCode { get; set; }
        public string? TimeZone { get; set; }

        // Admin Info
        public string? AdminFirstName { get; set; }
        public string? AdminLastName { get; set; }
        public string? AdminEmail { get; set; }
        public string? AdminPhone { get; set; }

        // Modules
        public bool EmployeeManagement { get; set; } = true;
        public bool AttendanceTimeTracking { get; set; } = false;
        public bool LeaveManagement { get; set; } = false;
        public bool RecruitmentATS { get; set; } = false;
        public bool PerformanceManagement { get; set; } = false;
        public bool TrainingDevelopment { get; set; } = false;

    }
}
