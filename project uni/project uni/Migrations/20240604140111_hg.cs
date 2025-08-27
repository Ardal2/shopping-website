using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project_uni.Migrations
{
    /// <inheritdoc />
    public partial class hg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CatgoryID",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Catgories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatgoryID = table.Column<int>(type: "int", nullable: false),
                    ProductCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductCategoryDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catgories", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CatgoryID",
                table: "Products",
                column: "CatgoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Catgories_CatgoryID",
                table: "Products",
                column: "CatgoryID",
                principalTable: "Catgories",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Catgories_CatgoryID",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Catgories");

            migrationBuilder.DropIndex(
                name: "IX_Products_CatgoryID",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CatgoryID",
                table: "Products");
        }
    }
}
