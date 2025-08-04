using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class SmallValueChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Bookmark",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "Url",
                table: "Bookmark",
                newName: "URL");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Bookmark",
                newName: "ShortDescription");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Bookmark",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "URL",
                table: "Bookmark",
                newName: "Url");

            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "Bookmark",
                newName: "Description");
        }
    }
}
