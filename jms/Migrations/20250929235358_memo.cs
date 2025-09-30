using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace jms.Migrations
{
    /// <inheritdoc />
    public partial class memo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "Memo");

            migrationBuilder.DropColumn(
                name: "FontColor",
                table: "Memo");

            migrationBuilder.RenameColumn(
                name: "FontSize",
                table: "Memo",
                newName: "Content");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Memo",
                newName: "FontSize");

            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "Memo",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FontColor",
                table: "Memo",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
