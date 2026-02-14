using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaTecikets.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantityToMovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "movies",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "movies");
        }
    }
}
