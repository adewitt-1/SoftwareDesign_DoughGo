using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SoftwareDesign_DoughGo.Migrations
{
    /// <inheritdoc />
    public partial class SeedStarterMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Coffees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Calories = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCaffeinated = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsIced = table.Column<bool>(type: "INTEGER", nullable: false),
                    AddedFlavor = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coffees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Donuts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Calories = table.Column<int>(type: "INTEGER", nullable: false),
                    IsVegan = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsServedWarm = table.Column<bool>(type: "INTEGER", nullable: false),
                    DonutShape = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donuts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Coffees",
                columns: new[] { "Id", "AddedFlavor", "Calories", "Description", "ImageUrl", "IsCaffeinated", "IsIced", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Vanilla", 150, "A rich and creamy coffee", "", true, false, "Latte", 3.50m },
                    { 2, "None", 100, "A strong black coffee with water", "", true, false, "Americano", 2.75m },
                    { 3, "Chocolate", 200, "A chocolate-flavored coffee", "", true, false, "Mocha", 4.00m },
                    { 4, "None", 120, "A refreshing iced coffee", "", true, true, "Iced Coffee", 3.00m },
                    { 5, "Hazelnut", 180, "A delightful hazelnut-flavored coffee", "", true, false, "Hazelnut Delight", 3.75m },
                    { 6, "None", 100, "A decaffeinated coffee option", "", false, false, "Decaf Coffee", 2.50m }
                });

            migrationBuilder.InsertData(
                table: "Donuts",
                columns: new[] { "Id", "Calories", "Description", "DonutShape", "ImageUrl", "IsServedWarm", "IsVegan", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 250, "A classic donut", "Ring", "", true, false, "Classic", 1.00m },
                    { 2, 300, "A chocolate donut", "Ring", "", true, false, "Chocolate", 2.00m },
                    { 3, 350, "A Boston cream donut", "Long John", "", false, false, "Boston Cream", 2.50m },
                    { 4, 200, "A glazed donut", "Ring", "", true, false, "Glazed", 1.50m },
                    { 5, 200, "A vegan-friendly donut", "Ring", "", false, true, "Vegan Delight", 3.00m },
                    { 6, 400, "A delicious apple fritter", "Fritter", "", true, false, "Apple Fritter", 2.75m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Coffees");

            migrationBuilder.DropTable(
                name: "Donuts");
        }
    }
}
