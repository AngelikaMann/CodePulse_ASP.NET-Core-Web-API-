using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //var readerRoleId = "0ce24900-845e-4757-8970-a6f004161466";
            //var writerRoleId = "12a082bf-8db9-4d02-bb04-0bc7ec6338b9";

            // Create Reader and Writer Role
            var roles = new List<IdentityRole>
            {
                new IdentityRole()
                {
                    Id = "0ce24900-845e-4757-8970-a6f004161466",
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper(),
                    ConcurrencyStamp = "0ce24900-845e-4757-8970-a6f004161466"
                },
                new IdentityRole()
                {
                    Id = "12a082bf-8db9-4d02-bb04-0bc7ec6338b9",
                    Name = "Writer",
                    NormalizedName = "Writer".ToUpper(),
                    ConcurrencyStamp = "12a082bf-8db9-4d02-bb04-0bc7ec6338b9"
                }
            };

            // Seed the roles
            builder.Entity<IdentityRole>().HasData(roles);


            // Create an Admin User
            //var adminUserId = "d130e4ab-4066-4d5f-9962-b41049ec4710";
            var admin = new IdentityUser()
            {
                Id = "d130e4ab-4066-4d5f-9962-b41049ec4710",
                UserName = "admin@codepulse.com",
                Email = "admin@codepulse.com",
                NormalizedEmail = "admin@codepulse.com".ToUpper(),
                NormalizedUserName = "admin@codepulse.com".ToUpper()
            };

            admin.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(admin, "Admin@123");

            builder.Entity<IdentityUser>().HasData(admin);

            // Give Roles To Admin

            var adminRoles = new List<IdentityUserRole<string>>()
            {
                new()
                {
                    UserId = "e30f919f-53fe-48e1-a942-4dd21bbb3ca0",
                    RoleId = "0ce24900-845e-4757-8970-a6f004161466"
                },
                new()
                {
                    UserId = "e30f919f-53fe-48e1-a942-4dd21bbb3ca0",
                    RoleId ="12a082bf-8db9-4d02-bb04-0bc7ec6338b9"
                }
            };

            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);
        }
    }
}