using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedPricingPackages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PricingPackages",
                columns: new[] { "Id", "BadgeText", "ButtonText", "Currency", "Description", "IsFeatured", "IsVisible", "Name", "OriginalPrice", "Price", "ShowBadge", "ShowDiscount", "ShowOriginalPrice", "SortOrder" },
                values: new object[,]
                {
                    { 1, "", "Choose Starter", "kr", "Perfect for new small businesses starting online.", false, true, "Starter", null, 4900m, false, false, false, 1 },
                    { 2, "Most Popular", "Choose Business", "kr", "For businesses ready to sell seriously online.", true, true, "Business", null, 9900m, true, false, false, 2 },
                    { 3, "", "Choose Premium", "kr", "For brands that want a premium full solution.", false, true, "Premium", null, 19900m, false, false, false, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PricingPackages",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
