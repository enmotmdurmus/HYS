using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddFinanceDefinitionListsAndCurrencyPairs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FinanceExchangeRates_CurrencyCode_RateDate",
                table: "FinanceExchangeRates");

            migrationBuilder.RenameColumn(
                name: "SellRate",
                table: "FinanceExchangeRates",
                newName: "SATISKUR");

            migrationBuilder.RenameColumn(
                name: "BuyRate",
                table: "FinanceExchangeRates",
                newName: "ALISKUR");

            migrationBuilder.RenameColumn(
                name: "CurrencyCode",
                table: "FinanceExchangeRates",
                newName: "KAYNAKDOVIZ");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "FinanceExchangeRates",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HEDEFDOVIZ",
                table: "FinanceExchangeRates",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "FinanceExchangeRates",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "FinanceExchangeRates",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "FinanceDefinitions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Expense",
                table: "FinanceDefinitions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Income",
                table: "FinanceDefinitions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResponsiblePersonnelId",
                table: "FinanceDefinitions",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE FinanceExchangeRates
                SET HEDEFDOVIZ = N'TRY',
                    IsActive = 1,
                    Code = CONCAT(KAYNAKDOVIZ, N'-TRY-', CONVERT(char(8), RateDate, 112)),
                    Name = CONCAT(KAYNAKDOVIZ, N' / TRY');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_FinanceExchangeRates_Code",
                table: "FinanceExchangeRates",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinanceExchangeRates_KAYNAKDOVIZ_HEDEFDOVIZ_RateDate",
                table: "FinanceExchangeRates",
                columns: new[] { "KAYNAKDOVIZ", "HEDEFDOVIZ", "RateDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinanceDefinitions_ResponsiblePersonnelId",
                table: "FinanceDefinitions",
                column: "ResponsiblePersonnelId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinanceDefinitions_Personnel_ResponsiblePersonnelId",
                table: "FinanceDefinitions",
                column: "ResponsiblePersonnelId",
                principalTable: "Personnel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinanceDefinitions_Personnel_ResponsiblePersonnelId",
                table: "FinanceDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_FinanceExchangeRates_Code",
                table: "FinanceExchangeRates");

            migrationBuilder.DropIndex(
                name: "IX_FinanceExchangeRates_KAYNAKDOVIZ_HEDEFDOVIZ_RateDate",
                table: "FinanceExchangeRates");

            migrationBuilder.DropIndex(
                name: "IX_FinanceDefinitions_ResponsiblePersonnelId",
                table: "FinanceDefinitions");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "FinanceExchangeRates");

            migrationBuilder.DropColumn(
                name: "HEDEFDOVIZ",
                table: "FinanceExchangeRates");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "FinanceExchangeRates");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "FinanceExchangeRates");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "FinanceDefinitions");

            migrationBuilder.DropColumn(
                name: "Expense",
                table: "FinanceDefinitions");

            migrationBuilder.DropColumn(
                name: "Income",
                table: "FinanceDefinitions");

            migrationBuilder.DropColumn(
                name: "ResponsiblePersonnelId",
                table: "FinanceDefinitions");

            migrationBuilder.RenameColumn(
                name: "SATISKUR",
                table: "FinanceExchangeRates",
                newName: "SellRate");

            migrationBuilder.RenameColumn(
                name: "ALISKUR",
                table: "FinanceExchangeRates",
                newName: "BuyRate");

            migrationBuilder.RenameColumn(
                name: "KAYNAKDOVIZ",
                table: "FinanceExchangeRates",
                newName: "CurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_FinanceExchangeRates_CurrencyCode_RateDate",
                table: "FinanceExchangeRates",
                columns: new[] { "CurrencyCode", "RateDate" },
                unique: true);
        }
    }
}
