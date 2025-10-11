using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.SQLite.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductCategoryData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Active = table.Column<bool>(type: "INTEGER", nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    PostCode = table.Column<int>(type: "INTEGER", nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Street = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    HouseNumber = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Updated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    State = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AddressId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Updated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    PriceAtPurchase = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Updated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Description", "IsActive", "Name", "ParentCategoryID", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8010), "String instruments", true, "Guitars", null, null },
                    { 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8020), "Keyboard instruments", true, "Keyboards", null, null },
                    { 7, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8030), "Percussion instruments", true, "Drums", null, null },
                    { 8, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8040), "Musical instrument accessories", true, "Accessories", null, null }
                });

            migrationBuilder.InsertData(
                table: "Manufacturers",
                columns: new[] { "Id", "Country", "Created", "Description", "Established", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, "USA", new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(7900), "American guitar manufacturer", new DateTime(1946, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Fender", null },
                    { 2, "USA", new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(7900), "Iconic American guitar brand", new DateTime(1902, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Gibson", null },
                    { 3, "Japan", new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(7910), "Japanese musical instrument manufacturer", new DateTime(1887, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Yamaha", null },
                    { 4, "Japan", new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(7910), "Electronic musical instrument manufacturer", new DateTime(1972, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Roland", null },
                    { 5, "USA", new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(7920), "Premium piano manufacturer", new DateTime(1853, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Steinway & Sons", null }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Description", "IsActive", "Name", "ParentCategoryID", "Updated" },
                values: new object[,]
                {
                    { 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8010), "Electric string instruments", true, "Electric Guitars", 1, null },
                    { 3, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8020), "Acoustic string instruments", true, "Acoustic Guitars", 1, null },
                    { 5, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8020), "Acoustic keyboard instruments", true, "Pianos", 4, null },
                    { 6, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8030), "Electronic keyboard instruments", true, "Synthesizers", 4, null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Created", "Description", "IsActive", "ManufacturerId", "Name", "Price", "Stock", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8060), "Classic electric guitar", true, 1, "Fender Stratocaster", 1299.99m, 15, null },
                    { 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8070), "Legendary electric guitar", true, 2, "Gibson Les Paul", 2499.99m, 8, null },
                    { 3, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8070), "Acoustic guitar for beginners", true, 3, "Yamaha FG800", 199.99m, 25, null },
                    { 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8080), "Versatile electric guitar", true, 1, "Fender Telecaster", 1099.99m, 12, null },
                    { 5, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8080), "Digital piano with weighted keys", true, 4, "Roland FP-30X", 699.99m, 10, null },
                    { 6, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8080), "Portable digital piano", true, 3, "Yamaha P-125", 649.99m, 14, null },
                    { 7, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8090), "88-key synthesizer", true, 4, "Roland JUNO-DS88", 999.99m, 6, null },
                    { 8, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8090), "Concert grand piano", true, 5, "Steinway Model D", 175000.00m, 2, null },
                    { 9, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8100), "Versatile electric guitar", true, 3, "Yamaha Pacifica 112V", 299.99m, 20, null },
                    { 10, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8100), "Rock electric guitar", true, 2, "Gibson SG Standard", 1799.99m, 7, null }
                });

            migrationBuilder.InsertData(
                table: "ProductCategories",
                columns: new[] { "Id", "CategoryID", "Created", "IsActive", "ProductID", "Updated" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8130), true, 1, null },
                    { 2, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8130), true, 1, null },
                    { 3, 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8130), true, 2, null },
                    { 4, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8140), true, 2, null },
                    { 5, 3, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8140), true, 3, null },
                    { 6, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8140), true, 3, null },
                    { 7, 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8150), true, 4, null },
                    { 8, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8150), true, 4, null },
                    { 9, 5, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8150), true, 5, null },
                    { 10, 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8160), true, 5, null },
                    { 11, 5, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8160), true, 6, null },
                    { 12, 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8170), true, 6, null },
                    { 13, 6, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8170), true, 7, null },
                    { 14, 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8170), true, 7, null },
                    { 15, 5, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8180), true, 8, null },
                    { 16, 4, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8180), true, 8, null },
                    { 17, 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8180), true, 9, null },
                    { 18, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8190), true, 9, null },
                    { 19, 2, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8190), true, 10, null },
                    { 20, 1, new DateTime(2025, 10, 9, 21, 9, 51, 80, DateTimeKind.Local).AddTicks(8190), true, 10, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_OrderId",
                table: "Addresses",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AddressId",
                table: "Orders",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Orders_OrderId",
                table: "Addresses",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Orders_OrderId",
                table: "Addresses");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ProductCategories",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Manufacturers",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
