using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetBrandAndModelDefinitions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrandDefinitionId",
                table: "FixedAssetDefinitions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryDefinitionId",
                table: "FixedAssetDefinitions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssetDefinitions_BrandDefinitionId",
                table: "FixedAssetDefinitions",
                column: "BrandDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssetDefinitions_CategoryDefinitionId",
                table: "FixedAssetDefinitions",
                column: "CategoryDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_BrandDefinitionId",
                table: "FixedAssetDefinitions",
                column: "BrandDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_CategoryDefinitionId",
                table: "FixedAssetDefinitions",
                column: "CategoryDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_BrandDefinitionId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_CategoryDefinitionId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssetDefinitions_BrandDefinitionId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssetDefinitions_CategoryDefinitionId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropColumn(
                name: "BrandDefinitionId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropColumn(
                name: "CategoryDefinitionId",
                table: "FixedAssetDefinitions");
        }
    }
}
