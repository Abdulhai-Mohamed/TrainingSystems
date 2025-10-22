using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrainingSystem.Data.migrations
{
    /// <inheritdoc />
    public partial class addUpdateInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "92d96b80-1bbd-4e14-b68d-52a2da625dd2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fdcd5fee-6137-4250-a281-232ab11a2e42");

            migrationBuilder.CreateTable(
                name: "UpdateInfo",
                columns: table => new
                {
                    UpdateInfoId = table.Column<Guid>(name: "Update Info Id", type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewUserName = table.Column<string>(name: "New User Name", type: "nvarchar(max)", nullable: true),
                    NewEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewPhoneNumber = table.Column<string>(name: "New Phone Number", type: "nvarchar(max)", nullable: true),
                    CurrentPassword = table.Column<string>(name: "Current Password", type: "nvarchar(max)", nullable: true),
                    NewPassword = table.Column<string>(name: "New Password", type: "nvarchar(max)", nullable: true),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UpdateInfo", x => x.UpdateInfoId);
                    table.ForeignKey(
                        name: "FK_UpdateInfo_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UpdateInfo_ApplicationUserId",
                table: "UpdateInfo",
                column: "ApplicationUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UpdateInfo");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "92d96b80-1bbd-4e14-b68d-52a2da625dd2", "96df91a7-32df-477e-80b0-5bc99aad8471", "Adminstrator", "ADMINSTRATOR" },
                    { "fdcd5fee-6137-4250-a281-232ab11a2e42", "024c7923-a9aa-4497-849d-d7224c12f0f7", "Manager", "MANAGER" }
                });
        }
    }
}
