using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class qw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colors_Products_ProductID",
                table: "Colors");

            migrationBuilder.DropColumn(
                name: "Productcompany",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "ProductID",
                table: "Colors",
                newName: "CompanyID");

            migrationBuilder.RenameIndex(
                name: "IX_Colors_ProductID",
                table: "Colors",
                newName: "IX_Colors_CompanyID");

            migrationBuilder.AddForeignKey(
                name: "FK_Colors_Products_CompanyID",
                table: "Colors",
                column: "CompanyID",
                principalTable: "Products",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colors_Products_CompanyID",
                table: "Colors");

            migrationBuilder.RenameColumn(
                name: "CompanyID",
                table: "Colors",
                newName: "ProductID");

            migrationBuilder.RenameIndex(
                name: "IX_Colors_CompanyID",
                table: "Colors",
                newName: "IX_Colors_ProductID");

            migrationBuilder.AddColumn<string>(
                name: "Productcompany",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Colors_Products_ProductID",
                table: "Colors",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID");
        }
    }
}
