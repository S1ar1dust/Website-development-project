using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _01_07_2025_tutorial_razor_pages.Migrations
{
    /// <inheritdoc />
    public partial class CourseUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentCode",
                table: "Course",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepartmentCode",
                table: "Course");
        }
    }
}
