namespace HRMS.Backend.DTOs
{
    public class OrganizationUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Timezone { get; set; }
    }
}
