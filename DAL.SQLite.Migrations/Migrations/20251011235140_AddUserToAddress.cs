using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.SQLite.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Addresses",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_UserId",
                table: "Addresses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Users_UserId",
                table: "Addresses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Users_UserId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_UserId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Addresses_UserId",
                table: "Addresses");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Addresses");

            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "Active", "City", "Created", "HouseNumber", "IsActive", "PostCode", "State", "Street", "Updated" },
                values: new object[,]
                {
                    { 10, false, "Beverly Hills", new DateTime(2025, 9, 11, 10, 0, 0, 0, DateTimeKind.Local), "123", true, 90210, "California", "Rodeo Drive", null },
                    { 11, false, "New York", new DateTime(2025, 9, 16, 10, 0, 0, 0, DateTimeKind.Local), "456", true, 10001, "New York", "Broadway", null },
                    { 12, false, "Dallas", new DateTime(2025, 9, 21, 10, 0, 0, 0, DateTimeKind.Local), "789", true, 75201, "Texas", "Main Street", null }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "AddressId", "Created", "CreatedAt", "IsActive", "OrderDate", "State", "Status", "TotalAmount", "Updated", "UpdatedAt" },
                values: new object[,]
                {
                    { 10, 10, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Local), "California", "Completed", 69999, null, new DateTime(2025, 10, 3, 10, 0, 0, 0, DateTimeKind.Local) },
                    { 11, 11, new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 6, 10, 0, 0, 0, DateTimeKind.Local), "New York", "Processing", 139998, null, new DateTime(2025, 10, 8, 10, 0, 0, 0, DateTimeKind.Local) },
                    { 12, 12, new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), true, new DateTime(2025, 10, 9, 10, 0, 0, 0, DateTimeKind.Local), "Texas", "Pending", 69999, null, new DateTime(2025, 10, 10, 10, 0, 0, 0, DateTimeKind.Local) }
                });
        }
    }
}
