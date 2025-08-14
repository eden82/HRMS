using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Backend.Models
{
    public class Organization
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? LogoUrl { get; set; } 

        [MaxLength(100)]
        public string? Timezone { get; set; } 

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
