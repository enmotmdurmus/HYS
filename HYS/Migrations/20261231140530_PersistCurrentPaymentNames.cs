using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class PersistCurrentPaymentNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ODEMESEKLI",
                table: "CurrentAccounts",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ODEMEVADESI",
                table: "CurrentAccounts",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE account
                SET ODEMESEKLI = definition.Name
                FROM CurrentAccounts AS account
                INNER JOIN CurrentDefinitions AS definition
                    ON definition.Id = account.ODEMESEKLIID
                    AND definition.Kind = N'payment-method';

                UPDATE account
                SET ODEMEVADESI = definition.Name
                FROM CurrentAccounts AS account
                INNER JOIN CurrentDefinitions AS definition
                    ON definition.Id = account.ODEMEVADESIID
                    AND definition.Kind = N'payment-term';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ODEMESEKLI",
                table: "CurrentAccounts");

            migrationBuilder.DropColumn(
                name: "ODEMEVADESI",
                table: "CurrentAccounts");
        }
    }
}
