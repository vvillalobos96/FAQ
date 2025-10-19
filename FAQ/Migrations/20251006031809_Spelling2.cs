using Microsoft.EntityFrameworkCore.Migrations;

namespace FAQ.Migrations
{
    public partial class Spelling2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "QuestionId",
                keyValue: 5,
                column: "QuestionText",
                value: "When was C# first released?");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "QuestionId",
                keyValue: 5,
                column: "QuestionText",
                value: "When was C# forst released?");
        }
    }
}
