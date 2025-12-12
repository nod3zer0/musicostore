using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Web.Services
{
    public interface IDbInitializer
    {
        Task InitializeAsync();
    }

    public class DbInitializer : IDbInitializer
    {
        private readonly MusicoStoreDBContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly ILogger<DbInitializer> _logger;

        public DbInitializer(
            MusicoStoreDBContext context,
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            ILogger<DbInitializer> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                // Apply pending migrations
                await _context.Database.MigrateAsync();
                _logger.LogInformation("Database migrations applied successfully");

                // Seed database with bogus data (Orders, Addresses, Products, etc.)
                await DatabaseSeeder.SeedAsync(_context);
                _logger.LogInformation("Database seeded with sample data");

                // Seed admin user
                await SeedAdminUserAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the database");
                throw;
            }
        }

        private async Task SeedAdminUserAsync()
        {
            try
            {
                // Create Admin role if it doesn't exist
                if (!await _roleManager.RoleExistsAsync("Admin"))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole<int>("Admin"));
                    if (roleResult.Succeeded)
                    {
                        _logger.LogInformation("Admin role created successfully");
                    }
                    else
                    {
                        _logger.LogError("Failed to create Admin role: {Errors}",
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        return;
                    }
                }

                // Create admin user if it doesn't exist
                var adminEmail = "admin@musicostore.com";
                var adminUser = await _userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new User
                    {
                        UserName = "admin",
                        Email = adminEmail,
                        FirstName = "Admin",
                        LastName = "User",
                        IsActive = true,
                        Created = DateTime.UtcNow,
                        Updated = DateTime.UtcNow,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(adminUser, "REDACTED");

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Admin user created successfully with username: admin");

                        var addRoleResult = await _userManager.AddToRoleAsync(adminUser, "Admin");
                        if (addRoleResult.Succeeded)
                        {
                            _logger.LogInformation("Admin role assigned to admin user successfully");
                        }
                        else
                        {
                            _logger.LogError("Failed to assign Admin role: {Errors}",
                                string.Join(", ", addRoleResult.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        _logger.LogError("Failed to create admin user: {Errors}",
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    _logger.LogInformation("Admin user already exists");

                    // Ensure existing admin user has the Admin role
                    if (!await _userManager.IsInRoleAsync(adminUser, "Admin"))
                    {
                        await _userManager.AddToRoleAsync(adminUser, "Admin");
                        _logger.LogInformation("Admin role assigned to existing admin user");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SeedAdminUserAsync");
                throw;
            }
        }
    }
}
