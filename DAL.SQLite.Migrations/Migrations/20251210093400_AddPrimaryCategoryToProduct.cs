using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.SQLite.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddPrimaryCategoryToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Add PrimaryCategoryId column as NULLABLE initially
            migrationBuilder.AddColumn<int>(
                name: "PrimaryCategoryId",
                table: "Products",
                type: "INTEGER",
                nullable: true);

            // Step 2: Populate PrimaryCategoryId with first category from ProductCategories
            // For each product, set PrimaryCategoryId to the first associated category
            migrationBuilder.Sql(@"
                UPDATE Products
                SET PrimaryCategoryId = (
                    SELECT pc.CategoryID
                    FROM ProductCategories pc
                    WHERE pc.ProductID = Products.Id
                      AND pc.IsActive = 1
                    ORDER BY pc.Id
                    LIMIT 1
                )
                WHERE EXISTS (
                    SELECT 1
                    FROM ProductCategories pc2
                    WHERE pc2.ProductID = Products.Id
                      AND pc2.IsActive = 1
                );
            ");

            // Step 3: Create "Uncategorized" category for products without categories
            migrationBuilder.Sql(@"
                INSERT INTO Categories (Name, Description, Created, IsActive)
                SELECT 'Uncategorized', 'Default category for products without categories', datetime('now'), 1
                WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Uncategorized');
            ");

            // Step 4: Set default category for products without any categories
            migrationBuilder.Sql(@"
                UPDATE Products
                SET PrimaryCategoryId = (SELECT Id FROM Categories WHERE Name = 'Uncategorized' LIMIT 1)
                WHERE PrimaryCategoryId IS NULL AND IsActive = 1;
            ");

            // Step 5: Alter column to NOT NULL after data migration
            migrationBuilder.AlterColumn<int>(
                name: "PrimaryCategoryId",
                table: "Products",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            // Step 6: Create foreign key constraint and index
            migrationBuilder.CreateIndex(
                name: "IX_Products_PrimaryCategoryId",
                table: "Products",
                column: "PrimaryCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_PrimaryCategoryId",
                table: "Products",
                column: "PrimaryCategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop foreign key constraint
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_PrimaryCategoryId",
                table: "Products");

            // Drop index
            migrationBuilder.DropIndex(
                name: "IX_Products_PrimaryCategoryId",
                table: "Products");

            // Drop column
            migrationBuilder.DropColumn(
                name: "PrimaryCategoryId",
                table: "Products");

            // Optionally remove the Uncategorized category if it was created
            migrationBuilder.Sql(@"
                DELETE FROM Categories
                WHERE Name = 'Uncategorized'
                  AND Description = 'Default category for products without categories';
            ");
        }
    }
}
