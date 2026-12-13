using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorldWide.Data;

namespace WorldWide.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Roles.Any())
            {
                return;
            }

            context.Roles.AddRange(
                new IdentityRole { Id = "a1a163c8-c879-43d8-8919-f4649bbc4349", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                new IdentityRole { Id = "8ced4dda-7a61-4434-92c1-b87c364bbed3", Name = "User", NormalizedName = "User".ToUpper() }
            );

            var hasher = new PasswordHasher<ApplicationUser>();

            context.Users.AddRange(
                new ApplicationUser
                {
                    Id = "901b58e0-f023-4ad6-9aaf-484d787b2b59",
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                },
                new ApplicationUser
                {
                    Id = "d33addcb-22e2-4a8a-ac5f-8cd510cf8052",
                    UserName = "user@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "USER@TEST.COM",
                    Email = "user@test.com",
                    NormalizedUserName = "USER@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "User1!")
                }
            );

            context.UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = "a1a163c8-c879-43d8-8919-f4649bbc4349",
                    UserId = "901b58e0-f023-4ad6-9aaf-484d787b2b59"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "8ced4dda-7a61-4434-92c1-b87c364bbed3",
                    UserId = "d33addcb-22e2-4a8a-ac5f-8cd510cf8052"
                }
            );

            context.SaveChanges();
        }
    }
}