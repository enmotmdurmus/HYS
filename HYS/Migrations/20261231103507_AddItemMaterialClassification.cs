using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddItemMaterialClassification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaterialGroupId",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaterialScopeId",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaterialSpecialCodeId",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaterialSubgroupId",
                table: "Items",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_MaterialGroupId",
                table: "Items",
                column: "MaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_MaterialScopeId",
                table: "Items",
                column: "MaterialScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_MaterialSpecialCodeId",
                table: "Items",
                column: "MaterialSpecialCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_MaterialSubgroupId",
                table: "Items",
                column: "MaterialSubgroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_MaterialGroups_MaterialGroupId",
                table: "Items",
                column: "MaterialGroupId",
                principalTable: "MaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Items_MaterialScopes_MaterialScopeId",
                table: "Items",
                column: "MaterialScopeId",
                principalTable: "MaterialScopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Items_MaterialSpecialCodes_MaterialSpecialCodeId",
                table: "Items",
                column: "MaterialSpecialCodeId",
                principalTable: "MaterialSpecialCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Items_MaterialSubgroups_MaterialSubgroupId",
                table: "Items",
                column: "MaterialSubgroupId",
                principalTable: "MaterialSubgroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_MaterialGroups_MaterialGroupId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_MaterialScopes_MaterialScopeId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_MaterialSpecialCodes_MaterialSpecialCodeId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_MaterialSubgroups_MaterialSubgroupId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_MaterialGroupId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_MaterialScopeId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_MaterialSpecialCodeId",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Items_MaterialSubgroupId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "MaterialGroupId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "MaterialScopeId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "MaterialSpecialCodeId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "MaterialSubgroupId",
                table: "Items");
        }
    }
}
