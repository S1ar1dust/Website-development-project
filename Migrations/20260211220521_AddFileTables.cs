using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _01_07_2025_tutorial_razor_pages.Migrations
{
    /// <inheritdoc />
    public partial class AddFileTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFile", x => x.Id);
                });
            migrationBuilder.CreateTable(
                name: "UserProfilePics",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FileId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfilePics", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserProfilePics_UserFile_FileId",
                        column: x => x.FileId,
                        principalTable: "UserFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateIndex(
                name: "IX_UserProfilePics_FileId",
                table: "UserProfilePics",
                column: "FileId");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropTable(
                name: "UserProfilePics");

            migrationBuilder.DropTable(
                name: "UserFile");

        }
    }
}
