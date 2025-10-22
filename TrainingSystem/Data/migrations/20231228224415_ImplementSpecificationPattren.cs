using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingSystem.Data.migrations
{
    /// <inheritdoc />
    public partial class ImplementSpecificationPattren : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "RefreshToken",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Companies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFANG",
                table: "Companies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProfitsPerYear",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Companies",
                keyColumn: "ComapnyId",
                keyValue: new Guid("455cdf8b-9469-45e4-aa05-0c24b3541503"),
                columns: new[] { "IsActive", "IsFANG", "ProfitsPerYear" },
                values: new object[] { false, false, 0 });

            migrationBuilder.UpdateData(
                table: "Companies",
                keyColumn: "ComapnyId",
                keyValue: new Guid("92f04823-3b8f-48c4-a37f-32529f8724f5"),
                columns: new[] { "IsActive", "IsFANG", "ProfitsPerYear" },
                values: new object[] { false, false, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsFANG",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ProfitsPerYear",
                table: "Companies");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "RefreshToken",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
