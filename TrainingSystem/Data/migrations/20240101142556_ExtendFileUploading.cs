using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingSystem.Data.migrations
{
    /// <inheritdoc />
    public partial class ExtendFileUploading : Migration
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

            migrationBuilder.CreateTable(
                name: "UploadedFiles",
                columns: table => new
                {
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StoredFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    SizeInMegaBytes = table.Column<double>(type: "float", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DownloadCount = table.Column<int>(type: "int", nullable: false),
                    LastDownloadedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploaderUserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadedFiles", x => x.FileId);
                    table.ForeignKey(
                        name: "FK_UploadedFiles_AspNetUsers_UploaderUserId",
                        column: x => x.UploaderUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationUserUploadedFiles",
                columns: table => new
                {
                    DownloadersId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserDownloadedFilesFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationUserUploadedFiles", x => new { x.DownloadersId, x.UserDownloadedFilesFileId });
                    table.ForeignKey(
                        name: "FK_ApplicationUserUploadedFiles_AspNetUsers_DownloadersId",
                        column: x => x.DownloadersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicationUserUploadedFiles_UploadedFiles_UserDownloadedFilesFileId",
                        column: x => x.UserDownloadedFilesFileId,
                        principalTable: "UploadedFiles",
                        principalColumn: "FileId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUserUploadedFiles_UserDownloadedFilesFileId",
                table: "ApplicationUserUploadedFiles",
                column: "UserDownloadedFilesFileId");

            migrationBuilder.CreateIndex(
                name: "IX_UploadedFiles_UploaderUserId",
                table: "UploadedFiles",
                column: "UploaderUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationUserUploadedFiles");

            migrationBuilder.DropTable(
                name: "UploadedFiles");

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