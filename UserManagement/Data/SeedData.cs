using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using UserManagement.Entities;
using UserManagement.Services;

namespace UserManagement.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(AppDbContext db)
        {
            if (!await db.Roles.AnyAsync())
            {
                var admin = new Role { Id = Guid.NewGuid(), Name = "Admin", Description = "Administrative role" };
                var userRole = new Role { Id = Guid.NewGuid(), Name = "User", Description = "Default user role" };
                db.Roles.AddRange(admin, userRole);
            }

            if (!await db.Users.AnyAsync())
            {
                var (hash, salt) = AuthService.HashPassword("Admin@123");
                var u = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    CreatedAt = DateTime.UtcNow
                };
                db.Users.Add(u);
                await db.SaveChangesAsync();

                var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
                db.UserRoles.Add(new UserRole { UserId = u.Id, RoleId = adminRole.Id });
            }

            await db.SaveChangesAsync();
        }
    }
}
