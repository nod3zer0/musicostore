using DataAccessLayer.Models;
using DataAccessLayer.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Data
{
    public class MusicoStoreDBContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }

        public MusicoStoreDBContext(DbContextOptions<MusicoStoreDBContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Apply entity configurations (including seed data)
            // Note: Seed data configurations temporarily removed due to build issues
            // modelBuilder.ApplyConfiguration(new AddressConfiguration());
            // modelBuilder.ApplyConfiguration(new OrderConfiguration());
            // Note: OrderItem configuration removed - depends on Product seed data
            // Note: Product/Manufacturer configurations will be added by colleague

            base.OnModelCreating(modelBuilder);

            // Configure User-Address relationship (optional, since UserId is nullable)
            modelBuilder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
