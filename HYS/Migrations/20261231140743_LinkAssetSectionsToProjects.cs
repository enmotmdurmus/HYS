using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class LinkAssetSectionsToProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "FixedAssetDefinitions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssetDefinitions_ProjectId",
                table: "FixedAssetDefinitions",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_ProjectId",
                table: "FixedAssetDefinitions",
                column: "ProjectId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssetDefinitions_FixedAssetDefinitions_ProjectId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_FixedAssetDefinitions_ProjectId",
                table: "FixedAssetDefinitions");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "FixedAssetDefinitions");
        }
    }
}
