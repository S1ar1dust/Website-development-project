using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _01_07_2025_tutorial_razor_pages.Migrations
{
    /// <inheritdoc />
    public partial class AddSubmitDateToSubmission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SubmitDate",
                table: "Submissions",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubmitDate",
                table: "Submissions");
        }
    }
}
