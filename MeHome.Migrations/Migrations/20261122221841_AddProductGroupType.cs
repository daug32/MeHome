using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeHome.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddProductGroupType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupType",
                table: "Products",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupType",
                table: "Products");
        }
    }
}
