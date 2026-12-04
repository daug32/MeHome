using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeHome.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddTelegramCallbacks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TelegramCallbacks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 39, nullable: false),
                    HandlerTypeName = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    AdditionalData = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramCallbacks", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TelegramCallbacks");
        }
    }
}
