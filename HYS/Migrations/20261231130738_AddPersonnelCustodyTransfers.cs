using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonnelCustodyTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PersonnelId",
                table: "AssetCustodies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnDepartment",
                table: "AssetCustodies",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnDestinationName",
                table: "AssetCustodies",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnDestinationType",
                table: "AssetCustodies",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReturnWarehouseId",
                table: "AssetCustodies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetCustodies_PersonnelId",
                table: "AssetCustodies",
                column: "PersonnelId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetCustodies_ReturnWarehouseId",
                table: "AssetCustodies",
                column: "ReturnWarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetCustodies_Personnel_PersonnelId",
                table: "AssetCustodies",
                column: "PersonnelId",
                principalTable: "Personnel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetCustodies_Warehouses_ReturnWarehouseId",
                table: "AssetCustodies",
                column: "ReturnWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetCustodies_Personnel_PersonnelId",
                table: "AssetCustodies");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetCustodies_Warehouses_ReturnWarehouseId",
                table: "AssetCustodies");

            migrationBuilder.DropIndex(
                name: "IX_AssetCustodies_PersonnelId",
                table: "AssetCustodies");

            migrationBuilder.DropIndex(
                name: "IX_AssetCustodies_ReturnWarehouseId",
                table: "AssetCustodies");

            migrationBuilder.DropColumn(
                name: "PersonnelId",
                table: "AssetCustodies");

            migrationBuilder.DropColumn(
                name: "ReturnDepartment",
                table: "AssetCustodies");

            migrationBuilder.DropColumn(
                name: "ReturnDestinationName",
                table: "AssetCustodies");

            migrationBuilder.DropColumn(
                name: "ReturnDestinationType",
                table: "AssetCustodies");

            migrationBuilder.DropColumn(
                name: "ReturnWarehouseId",
                table: "AssetCustodies");
        }
    }
}
