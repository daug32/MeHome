using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeHome.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class ShoppingReminderSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BotSettings",
                columns: table => new
                {
                    TelegramUserId = table.Column<long>(type: "INTEGER", nullable: false),
                    ReminderTimeMsk = table.Column<TimeOnly>(type: "TEXT", nullable: true),
                    LastAttemptDateMsk = table.Column<DateOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BotSettings", x => x.TelegramUserId);
                    table.ForeignKey(
                        name: "FK_BotSettings_TelegramUsers_TelegramUserId",
                        column: x => x.TelegramUserId,
                        principalTable: "TelegramUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql( "INSERT INTO BotSettings (TelegramUserId) SELECT Id FROM TelegramUsers" );

            migrationBuilder.CreateIndex(
                name: "IX_BotSettings_ReminderTimeMsk",
                table: "BotSettings",
                column: "ReminderTimeMsk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BotSettings");
        }
    }
}
