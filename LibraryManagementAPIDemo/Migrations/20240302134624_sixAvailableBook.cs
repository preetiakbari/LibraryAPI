using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementAPIDemo.Migrations
{
    /// <inheritdoc />
    public partial class sixAvailableBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvailableBook",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableBook",
                table: "Book");
        }
    }
}
