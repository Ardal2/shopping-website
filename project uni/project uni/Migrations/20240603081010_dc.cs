using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class dc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Productcolor",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Productcompany",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Productcolor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Productcompany",
                table: "Products");
        }
    }
}
