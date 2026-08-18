using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasySystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingPackageIdToStoreRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PricingPackageId",
                table: "StoreRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoreRequests_PricingPackageId",
                table: "StoreRequests",
                column: "PricingPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StoreRequests_PricingPackages_PricingPackageId",
                table: "StoreRequests",
                column: "PricingPackageId",
                principalTable: "PricingPackages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StoreRequests_PricingPackages_PricingPackageId",
                table: "StoreRequests");

            migrationBuilder.DropIndex(
                name: "IX_StoreRequests_PricingPackageId",
                table: "StoreRequests");

            migrationBuilder.DropColumn(
                name: "PricingPackageId",
                table: "StoreRequests");
        }
    }
}
