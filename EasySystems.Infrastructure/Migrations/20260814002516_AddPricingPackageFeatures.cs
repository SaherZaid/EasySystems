using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingPackageFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PricingPackageFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PricingPackageId = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingPackageFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingPackageFeatures_PricingPackages_PricingPackageId",
                        column: x => x.PricingPackageId,
                        principalTable: "PricingPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PricingPackageFeatures",
                columns: new[] { "Id", "IsVisible", "PricingPackageId", "SortOrder", "Text" },
                values: new object[,]
                {
                    { 1, true, 1, 1, "Modern landing store" },
                    { 2, true, 1, 2, "Up to 10 products" },
                    { 3, true, 1, 3, "Mobile friendly" },
                    { 4, true, 1, 4, "Contact / order form" },
                    { 5, true, 1, 5, "Basic SEO setup" },
                    { 6, true, 1, 6, "7 days delivery" },
                    { 7, true, 2, 1, "Full online store" },
                    { 8, true, 2, 2, "Up to 75 products" },
                    { 9, true, 2, 3, "Payment integration" },
                    { 10, true, 2, 4, "Categories & filters" },
                    { 11, true, 2, 5, "Multi-language option" },
                    { 12, true, 2, 6, "14 days delivery" },
                    { 13, true, 2, 7, "Priority support" },
                    { 14, true, 3, 1, "Advanced custom store" },
                    { 15, true, 3, 2, "Unlimited products" },
                    { 16, true, 3, 3, "Premium UI/UX design" },
                    { 17, true, 3, 4, "Advanced features" },
                    { 18, true, 3, 5, "Speed optimization" },
                    { 19, true, 3, 6, "Growth strategy" },
                    { 20, true, 3, 7, "VIP support" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PricingPackageFeatures_PricingPackageId",
                table: "PricingPackageFeatures",
                column: "PricingPackageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PricingPackageFeatures");
        }
    }
}
