using Microsoft.AspNetCore.Identity;
using staybnb.Models;

namespace staybnb.Data;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = new[] { "Guest", "Host", "Admin", "SuperAdmin" };

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var configuration = services.GetRequiredService<IConfiguration>();

        var password = configuration["SeedAdmin:Password"];
        var email = configuration["SeedAdmin:Email"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "SuperAdmin credentials are missing. Configure SeedAdmin:Email and SeedAdmin:Password using User Secrets."
            );
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator"
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    "SuperAdmin creating failed: " +
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "SuperAdmin"))
        {
            await userManager.AddToRoleAsync(admin, "SuperAdmin");
        }
    }
}