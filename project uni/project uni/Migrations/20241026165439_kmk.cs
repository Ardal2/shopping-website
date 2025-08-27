using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class kmk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productColors_Color_ColorID",
                table: "productColors");

            migrationBuilder.DropTable(
                name: "Color");

            migrationBuilder.DropIndex(
                name: "IX_productColors_ColorID",
                table: "productColors");

            migrationBuilder.AddColumn<string>(
                name: "Colorname",
                table: "productColors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HexCode",
                table: "productColors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Colorname",
                table: "productColors");

            migrationBuilder.DropColumn(
                name: "HexCode",
                table: "productColors");

            migrationBuilder.CreateTable(
                name: "Color",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorID = table.Column<int>(type: "int", nullable: false),
                    Colorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HexCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Color", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_productColors_ColorID",
                table: "productColors",
                column: "ColorID");

            migrationBuilder.AddForeignKey(
                name: "FK_productColors_Color_ColorID",
                table: "productColors",
                column: "ColorID",
                principalTable: "Color",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
