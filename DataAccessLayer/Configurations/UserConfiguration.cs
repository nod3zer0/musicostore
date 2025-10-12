using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasData(
                new User
                {
                    Id = 1,
                    Username = "john_doe",
                    Email = "john.doe@example.com",
                    FirstName = "John",
                    LastName = "Doe",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    Username = "jane_smith",
                    Email = "jane.smith@example.com",
                    FirstName = "Jane",
                    LastName = "Smith",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new User
                {
                    Id = 3,
                    Username = "bob_wilson",
                    Email = "bob.wilson@example.com",
                    FirstName = "Bob",
                    LastName = "Wilson",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new User
                {
                    Id = 4,
                    Username = "alice_brown",
                    Email = "alice.brown@example.com",
                    FirstName = "Alice",
                    LastName = "Brown",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new User
                {
                    Id = 5,
                    Username = "charlie_davis",
                    Email = "charlie.davis@example.com",
                    FirstName = "Charlie",
                    LastName = "Davis",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}