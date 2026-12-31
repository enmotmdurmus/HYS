using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HYS.Migrations
{
    /// <inheritdoc />
    public partial class AddItemManufacturerAndSpecialCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ManufacturerCode",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode1",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode10",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode2",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode3",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode4",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode5",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode6",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode7",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode8",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialCode9",
                table: "Items",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManufacturerCode",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode1",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode10",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode2",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode3",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode4",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode5",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode6",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode7",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode8",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SpecialCode9",
                table: "Items");
        }
    }
}
