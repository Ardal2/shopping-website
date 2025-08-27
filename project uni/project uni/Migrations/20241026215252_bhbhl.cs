using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class bhbhl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productColors_Colors_ColorID",
                table: "productColors");

            migrationBuilder.DropIndex(
                name: "IX_productColors_ColorID",
                table: "productColors");

            migrationBuilder.AddColumn<int>(
                name: "ProductID",
                table: "Colors",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colors_ProductID",
                table: "Colors",
                column: "ProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_Colors_Products_ProductID",
                table: "Colors",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colors_Products_ProductID",
                table: "Colors");

            migrationBuilder.DropIndex(
                name: "IX_Colors_ProductID",
                table: "Colors");

            migrationBuilder.DropColumn(
                name: "ProductID",
                table: "Colors");

            migrationBuilder.CreateIndex(
                name: "IX_productColors_ColorID",
                table: "productColors",
                column: "ColorID");

            migrationBuilder.AddForeignKey(
                name: "FK_productColors_Colors_ColorID",
                table: "productColors",
                column: "ColorID",
                principalTable: "Colors",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
