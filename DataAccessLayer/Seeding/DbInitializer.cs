using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DataAccessLayer.Seeding;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider sp)
    {
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
        var context = sp.GetRequiredService<MusicoStoreDBContext>();
        var userManager = sp.GetRequiredService<UserManager<User>>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var config = sp.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied");

        await DatabaseSeeder.SeedAsync(context);
        logger.LogInformation("Database seeded");

        await EnsureRolesAsync(roleManager, logger);
        await EnsureAdminAsync(userManager, logger, config);
        await EnsureWebApiClientAsync(userManager, logger, config);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole<int>> roleManager, ILogger logger)
    {
        foreach (var role in new[] { RoleInitializer.AdminRole, RoleInitializer.UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var res = await roleManager.CreateAsync(new IdentityRole<int>(role));
                if (!res.Succeeded)
                    throw new Exception(string.Join("; ", res.Errors.Select(e => e.Description)));

                logger.LogInformation("Role created: {Role}", role);
            }
        }
    }

    private static async Task EnsureAdminAsync(
        UserManager<User> userManager,
        ILogger logger,
        IConfiguration config)
    {
        var adminEmail = config["SeedUsers:Admin:Email"];
        var adminUserName = config["SeedUsers:Admin:UserName"];
        var adminPassword = config["SeedUsers:Admin:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminUserName) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning("Admin seed skipped – missing configuration");
            return;
        }

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new User
            {
                UserName = adminUserName,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                IsActive = true,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var res = await userManager.CreateAsync(admin, adminPassword);
            if (!res.Succeeded)
                throw new Exception(string.Join("; ", res.Errors.Select(e => e.Description)));

            logger.LogInformation("Admin user created");
        }

        if (!await userManager.IsInRoleAsync(admin, RoleInitializer.AdminRole))
        {
            var add = await userManager.AddToRoleAsync(admin, RoleInitializer.AdminRole);
            if (!add.Succeeded)
                throw new Exception(string.Join("; ", add.Errors.Select(e => e.Description)));

            logger.LogInformation("Admin role assigned to admin");
        }
    }

    private static async Task EnsureWebApiClientAsync(
        UserManager<User> userManager,
        ILogger logger,
        IConfiguration config)
    {
        var userName = config["SeedUsers:WebApiClient:UserName"];
        var email = config["SeedUsers:WebApiClient:Email"];
        var password = config["SeedUsers:WebApiClient:Password"];

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("WebApi client seed skipped – missing configuration");
            return;
        }

        var client = await userManager.FindByNameAsync(userName);
        if (client == null)
        {
            client = new User
            {
                UserName = userName,
                Email = email,
                FirstName = "WebApi",
                LastName = "Client",
                IsActive = true,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var res = await userManager.CreateAsync(client, password);
            if (!res.Succeeded)
                throw new Exception(string.Join("; ", res.Errors.Select(e => e.Description)));

            logger.LogInformation("WebApi client user created");
        }

        if (!await userManager.IsInRoleAsync(client, RoleInitializer.AdminRole))
        {
            var add = await userManager.AddToRoleAsync(client, RoleInitializer.AdminRole);
            if (!add.Succeeded)
                throw new Exception(string.Join("; ", add.Errors.Select(e => e.Description)));

            logger.LogInformation("Admin role assigned to WebApi client");
        }
    }

}
