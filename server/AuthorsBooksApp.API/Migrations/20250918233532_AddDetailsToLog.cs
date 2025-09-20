using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthorsBooksApp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailsToLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Details",
                table: "Logs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Details",
                table: "Logs");
        }
    }
}
