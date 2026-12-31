using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetProjectDefinition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectDefinitionId",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_ProjectDefinitionId",
                table: "FixedAssets",
                column: "ProjectDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_ProjectDefinitionId",
                table: "FixedAssets",
                column: "ProjectDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_ProjectDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssets_ProjectDefinitionId",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "ProjectDefinitionId",
                table: "FixedAssets");
        }
    }
}
