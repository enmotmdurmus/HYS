using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class MapLegacyCurrentAccountFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_CategoryId",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_PaymentMethodId",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_PaymentTermId",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_TypeId",
                table: "CurrentAccounts");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "CurrentAccounts",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "TypeId",
                table: "CurrentAccounts",
                newName: "TIP");

            migrationBuilder.RenameColumn(
                name: "TaxOffice",
                table: "CurrentAccounts",
                newName: "VERGIDAIRESI");

            migrationBuilder.RenameColumn(
                name: "TaxNumber",
                table: "CurrentAccounts",
                newName: "VERGINO");

            migrationBuilder.RenameColumn(
                name: "Section",
                table: "CurrentAccounts",
                newName: "KISIM");

            migrationBuilder.RenameColumn(
                name: "ResponsibleName",
                table: "CurrentAccounts",
                newName: "ARACI");

            migrationBuilder.RenameColumn(
                name: "Phone2",
                table: "CurrentAccounts",
                newName: "TELEFON2");

            migrationBuilder.RenameColumn(
                name: "Phone1",
                table: "CurrentAccounts",
                newName: "TELEFON1");

            migrationBuilder.RenameColumn(
                name: "PaymentTermId",
                table: "CurrentAccounts",
                newName: "ODEMEVADESIID");

            migrationBuilder.RenameColumn(
                name: "PaymentMethodId",
                table: "CurrentAccounts",
                newName: "ODEMESEKLIID");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "CurrentAccounts",
                newName: "TANIMI");

            migrationBuilder.RenameColumn(
                name: "FaxNumber",
                table: "CurrentAccounts",
                newName: "FAXNO");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "CurrentAccounts",
                newName: "MAIL");

            migrationBuilder.RenameColumn(
                name: "District",
                table: "CurrentAccounts",
                newName: "ILCE");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "CurrentAccounts",
                newName: "ULKE");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "CurrentAccounts",
                newName: "KODU");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "CurrentAccounts",
                newName: "SEHIR");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "CurrentAccounts",
                newName: "KATEGORI");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "CurrentAccounts",
                newName: "ADRES");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_TypeId",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_TIP");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_PaymentTermId",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_ODEMEVADESIID");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_PaymentMethodId",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_ODEMESEKLIID");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_Code",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_KODU");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_CategoryId",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_KATEGORI");

            migrationBuilder.AddColumn<int>(
                name: "ULKEID",
                table: "CurrentAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_KATEGORI",
                table: "CurrentAccounts",
                column: "KATEGORI",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_ODEMESEKLIID",
                table: "CurrentAccounts",
                column: "ODEMESEKLIID",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_ODEMEVADESIID",
                table: "CurrentAccounts",
                column: "ODEMEVADESIID",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_TIP",
                table: "CurrentAccounts",
                column: "TIP",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_KATEGORI",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_ODEMESEKLIID",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_ODEMEVADESIID",
                table: "CurrentAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_TIP",
                table: "CurrentAccounts");

            migrationBuilder.DropColumn(
                name: "ULKEID",
                table: "CurrentAccounts");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "CurrentAccounts",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "VERGINO",
                table: "CurrentAccounts",
                newName: "TaxNumber");

            migrationBuilder.RenameColumn(
                name: "VERGIDAIRESI",
                table: "CurrentAccounts",
                newName: "TaxOffice");

            migrationBuilder.RenameColumn(
                name: "ULKE",
                table: "CurrentAccounts",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "TIP",
                table: "CurrentAccounts",
                newName: "TypeId");

            migrationBuilder.RenameColumn(
                name: "TELEFON2",
                table: "CurrentAccounts",
                newName: "Phone2");

            migrationBuilder.RenameColumn(
                name: "TELEFON1",
                table: "CurrentAccounts",
                newName: "Phone1");

            migrationBuilder.RenameColumn(
                name: "TANIMI",
                table: "CurrentAccounts",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "SEHIR",
                table: "CurrentAccounts",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "ODEMEVADESIID",
                table: "CurrentAccounts",
                newName: "PaymentTermId");

            migrationBuilder.RenameColumn(
                name: "ODEMESEKLIID",
                table: "CurrentAccounts",
                newName: "PaymentMethodId");

            migrationBuilder.RenameColumn(
                name: "MAIL",
                table: "CurrentAccounts",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "KODU",
                table: "CurrentAccounts",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "KISIM",
                table: "CurrentAccounts",
                newName: "Section");

            migrationBuilder.RenameColumn(
                name: "KATEGORI",
                table: "CurrentAccounts",
                newName: "CategoryId");

            migrationBuilder.RenameColumn(
                name: "ILCE",
                table: "CurrentAccounts",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "FAXNO",
                table: "CurrentAccounts",
                newName: "FaxNumber");

            migrationBuilder.RenameColumn(
                name: "ARACI",
                table: "CurrentAccounts",
                newName: "ResponsibleName");

            migrationBuilder.RenameColumn(
                name: "ADRES",
                table: "CurrentAccounts",
                newName: "Address");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_TIP",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_TypeId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_ODEMEVADESIID",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_PaymentTermId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_ODEMESEKLIID",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_PaymentMethodId");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_KODU",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_Code");

            migrationBuilder.RenameIndex(
                name: "IX_CurrentAccounts_KATEGORI",
                table: "CurrentAccounts",
                newName: "IX_CurrentAccounts_CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_CategoryId",
                table: "CurrentAccounts",
                column: "CategoryId",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_PaymentMethodId",
                table: "CurrentAccounts",
                column: "PaymentMethodId",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_PaymentTermId",
                table: "CurrentAccounts",
                column: "PaymentTermId",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CurrentAccounts_CurrentDefinitions_TypeId",
                table: "CurrentAccounts",
                column: "TypeId",
                principalTable: "CurrentDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
