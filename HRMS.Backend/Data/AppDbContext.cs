using Microsoft.EntityFrameworkCore;
using HRMS.Backend.Models;


namespace HRMS.Backend.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Tenant> Tenants { get; set; }
		public DbSet<Role> Roles { get; set; }
		public DbSet<User> Users { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Prevent multiple cascade paths: restrict one of them
			modelBuilder.Entity<Tenant>()
				.HasMany(t => t.Users)
				.WithOne(u => u.Tenant)
				.HasForeignKey(u => u.TenantId)
				.OnDelete(DeleteBehavior.Restrict); // <- Prevents cascade path issue

			modelBuilder.Entity<Tenant>()
				.HasMany(t => t.Roles)
				.WithOne(r => r.Tenant)
				.HasForeignKey(r => r.TenantId)
				.OnDelete(DeleteBehavior.Cascade); // <- Allow cascade here

            // Organization to Employee relationship
            modelBuilder.Entity<Organization>()
                .HasMany(o => o.Departments)
                .WithOne(d => d.Organization)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Organization>()
                .HasMany(o => o.Employees)
                .WithOne(e => e.Organization)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict); // Change this

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Role)
                .WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);  // or DeleteBehavior.NoAction



            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.Organizations)
                .WithOne(o => o.Tenant)
                .HasForeignKey(o => o.TenantId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<Tenant>()
				.Property(t => t.CreatedAt)
				.HasDefaultValueSql("GETUTCDATE()");


			modelBuilder.Entity<Role>()
				.HasMany(r => r.Users)
				.WithOne(u => u.Role)
				.HasForeignKey(u => u.RoleId)
				.OnDelete(DeleteBehavior.Cascade);



            // Tenant
            modelBuilder.Entity<Tenant>().HasData(new Tenant
            {
                Id = 1,
                Name = "Tenant One",
                Domain = "tenant1.example.com",
                CreatedAt = new DateTime(2024, 1, 1)
            });

            // Roles
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    TenantId = 1,
                    Name = "Admin",
                    Description = "System Administrator"
                },
                new Role
                {
                    Id = 2,
                    TenantId = 1,
                    Name = "HR",
                    Description = "Human Resource"
                },
                new Role
                {
                    Id = 3,
                    TenantId = 1,
                    Name = "Employee",
                    Description = "Regular Employee"
                }
            );

            // Users (password not hashed for now)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@example.com",
                PasswordHash = "admin123", // Not hashed
                FullName = "System Admin",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1),
                TenantId = 1,
                RoleId = 1
            });

        }




	}
}
