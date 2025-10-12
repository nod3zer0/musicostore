using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.SQLite.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderAndAddressSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "Active", "City", "Created", "HouseNumber", "IsActive", "PostCode", "State", "Street", "Updated", "UserId" },
                values: new object[,]
                {
                    { 10, false, "Beverly Hills", new DateTime(2025, 9, 11, 10, 0, 0, 0, DateTimeKind.Local), "123", true, 90210, "California", "Rodeo Drive", null, null },
                    { 11, false, "New York", new DateTime(2025, 9, 16, 10, 0, 0, 0, DateTimeKind.Local), "456", true, 10001, "New York", "Broadway", null, null },
                    { 12, false, "Dallas", new DateTime(2025, 9, 21, 10, 0, 0, 0, DateTimeKind.Local), "789", true, 75201, "Texas", "Main Street", null, null }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "AddressId", "Created", "CreatedAt", "IsActive", "OrderDate", "State", "Status", "TotalAmount", "Updated", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 10, 10, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), "California", "Completed", 69999, null, new DateTime(2025, 10, 3, 10, 0, 0, 0, DateTimeKind.Local), null },
                    { 11, 11, new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), "New York", "Processing", 139998, null, new DateTime(2025, 10, 8, 10, 0, 0, 0, DateTimeKind.Local), null },
                    { 12, 12, new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), "Texas", "Pending", 69999, null, new DateTime(2025, 10, 10, 10, 0, 0, 0, DateTimeKind.Local), null }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "Created", "IsActive", "OrderId", "PriceAtPurchase", "ProductId", "Quantity", "Updated" },
                values: new object[,]
                {
                    { 10, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), true, 10, 699.99m, 1, 1, null },
                    { 11, new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), true, 11, 699.99m, 1, 2, null },
                    { 12, new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), true, 12, 699.99m, 1, 1, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
