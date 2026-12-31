using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddFixedAssetCatalogFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "FixedAssets",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BarcodeCode",
                table: "FixedAssets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DowntimeCost",
                table: "FixedAssets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DowntimeCurrencyCode",
                table: "FixedAssets",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExpenseCenter",
                table: "FixedAssets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCirculatingAsset",
                table: "FixedAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLine",
                table: "FixedAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMainAsset",
                table: "FixedAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRentalAsset",
                table: "FixedAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MaintenanceCost",
                table: "FixedAssets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaintenanceCurrencyCode",
                table: "FixedAssets",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaintenanceScore",
                table: "FixedAssets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinuteProductionCost",
                table: "FixedAssets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MinuteProductionCurrencyCode",
                table: "FixedAssets",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperationDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParentAssetCode",
                table: "FixedAssets",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseCurrencyCode",
                table: "FixedAssets",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectionDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsagePlaceDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FixedAssetDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kind = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedAssetDefinitions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_GroupDefinitionId",
                table: "FixedAssets",
                column: "GroupDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_OperationDefinitionId",
                table: "FixedAssets",
                column: "OperationDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_SectionDefinitionId",
                table: "FixedAssets",
                column: "SectionDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_StatusDefinitionId",
                table: "FixedAssets",
                column: "StatusDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_TypeDefinitionId",
                table: "FixedAssets",
                column: "TypeDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_UsagePlaceDefinitionId",
                table: "FixedAssets",
                column: "UsagePlaceDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssetDefinitions_Kind_Code",
                table: "FixedAssetDefinitions",
                columns: new[] { "Kind", "Code" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_GroupDefinitionId",
                table: "FixedAssets",
                column: "GroupDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_OperationDefinitionId",
                table: "FixedAssets",
                column: "OperationDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_SectionDefinitionId",
                table: "FixedAssets",
                column: "SectionDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_StatusDefinitionId",
                table: "FixedAssets",
                column: "StatusDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_TypeDefinitionId",
                table: "FixedAssets",
                column: "TypeDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_UsagePlaceDefinitionId",
                table: "FixedAssets",
                column: "UsagePlaceDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_GroupDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_OperationDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_SectionDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_StatusDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_TypeDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_UsagePlaceDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropTable(
                name: "FixedAssetDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_GroupDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_OperationDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_SectionDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_StatusDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_TypeDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_UsagePlaceDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "BarcodeCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "DowntimeCost",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "DowntimeCurrencyCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "ExpenseCenter",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "GroupDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "IsCirculatingAsset",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "IsLine",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "IsMainAsset",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "IsRentalAsset",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MaintenanceCost",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MaintenanceCurrencyCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MaintenanceScore",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MinuteProductionCost",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MinuteProductionCurrencyCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "OperationDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "ParentAssetCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "PurchaseCurrencyCode",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "SectionDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "StatusDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "TypeDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "UsagePlaceDefinitionId",
                table: "FixedAssets");
        }
    }
}
