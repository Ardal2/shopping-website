using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class bn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "password",
                table: "AspNetUsers",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "Repeatpassword",
                table: "AspNetUsers",
                newName: "RepeatPassword");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RepeatPassword",
                table: "AspNetUsers",
                newName: "Repeatpassword");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "AspNetUsers",
                newName: "password");
        }
    }
}
