using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddLegacyFixedAssetFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_CurrentAccounts_CurrentId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_TypeDefinitionId",
                table: "FixedAssets");

            migrationBuilder.RenameColumn(
                name: "Model",
                table: "FixedAssets",
                newName: "MODEL");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "FixedAssets",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "TypeDefinitionId",
                table: "FixedAssets",
                newName: "KATEGORIID");

            migrationBuilder.RenameColumn(
                name: "ResponsiblePhone",
                table: "FixedAssets",
                newName: "TELEFON");

            migrationBuilder.RenameColumn(
                name: "ResponsibleName",
                table: "FixedAssets",
                newName: "SORUMLU");

            migrationBuilder.RenameColumn(
                name: "OwnerName",
                table: "FixedAssets",
                newName: "SAHIP");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "FixedAssets",
                newName: "TANIMI");

            migrationBuilder.RenameColumn(
                name: "EngineNumber",
                table: "FixedAssets",
                newName: "MOTORNO");

            migrationBuilder.RenameColumn(
                name: "CurrentId",
                table: "FixedAssets",
                newName: "SAHIPID");

            migrationBuilder.RenameColumn(
                name: "Color",
                table: "FixedAssets",
                newName: "RENK");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "FixedAssets",
                newName: "KODU");

            migrationBuilder.RenameColumn(
                name: "ChassisNumber",
                table: "FixedAssets",
                newName: "SASENO");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "FixedAssets",
                newName: "KATEGORI");

            migrationBuilder.RenameColumn(
                name: "Brand",
                table: "FixedAssets",
                newName: "MARKA");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_TypeDefinitionId",
                table: "FixedAssets",
                newName: "IX_FixedAssets_KATEGORIID");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_CurrentId",
                table: "FixedAssets",
                newName: "IX_FixedAssets_SAHIPID");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_Code",
                table: "FixedAssets",
                newName: "IX_FixedAssets_KODU");

            migrationBuilder.AddColumn<string>(
                name: "KAPINO",
                table: "FixedAssets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MARKAID",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MODELID",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RENKID",
                table: "FixedAssets",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_CurrentAccounts_SAHIPID",
                table: "FixedAssets",
                column: "SAHIPID",
                principalTable: "CurrentAccounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_KATEGORIID",
                table: "FixedAssets",
                column: "KATEGORIID",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_CurrentAccounts_SAHIPID",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_KATEGORIID",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "KAPINO",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MARKAID",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "MODELID",
                table: "FixedAssets");

            migrationBuilder.DropColumn(
                name: "RENKID",
                table: "FixedAssets");

            migrationBuilder.RenameColumn(
                name: "MODEL",
                table: "FixedAssets",
                newName: "Model");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "FixedAssets",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TELEFON",
                table: "FixedAssets",
                newName: "ResponsiblePhone");

            migrationBuilder.RenameColumn(
                name: "TANIMI",
                table: "FixedAssets",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "SORUMLU",
                table: "FixedAssets",
                newName: "ResponsibleName");

            migrationBuilder.RenameColumn(
                name: "SASENO",
                table: "FixedAssets",
                newName: "ChassisNumber");

            migrationBuilder.RenameColumn(
                name: "SAHIPID",
                table: "FixedAssets",
                newName: "CurrentId");

            migrationBuilder.RenameColumn(
                name: "SAHIP",
                table: "FixedAssets",
                newName: "OwnerName");

            migrationBuilder.RenameColumn(
                name: "RENK",
                table: "FixedAssets",
                newName: "Color");

            migrationBuilder.RenameColumn(
                name: "MOTORNO",
                table: "FixedAssets",
                newName: "EngineNumber");

            migrationBuilder.RenameColumn(
                name: "MARKA",
                table: "FixedAssets",
                newName: "Brand");

            migrationBuilder.RenameColumn(
                name: "KODU",
                table: "FixedAssets",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "KATEGORIID",
                table: "FixedAssets",
                newName: "TypeDefinitionId");

            migrationBuilder.RenameColumn(
                name: "KATEGORI",
                table: "FixedAssets",
                newName: "Category");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_SAHIPID",
                table: "FixedAssets",
                newName: "IX_FixedAssets_CurrentId");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_KODU",
                table: "FixedAssets",
                newName: "IX_FixedAssets_Code");

            migrationBuilder.RenameIndex(
                name: "IX_FixedAssets_KATEGORIID",
                table: "FixedAssets",
                newName: "IX_FixedAssets_TypeDefinitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_CurrentAccounts_CurrentId",
                table: "FixedAssets",
                column: "CurrentId",
                principalTable: "CurrentAccounts",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_FixedAssetDefinitions_TypeDefinitionId",
                table: "FixedAssets",
                column: "TypeDefinitionId",
                principalTable: "FixedAssetDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
