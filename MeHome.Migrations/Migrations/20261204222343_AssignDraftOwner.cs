using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeHome.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AssignDraftOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql( "DELETE FROM Drafts;" );
            // At this schema version states 2 through 12 are product draft workflows, and 1 is Free.
            migrationBuilder.Sql( "UPDATE TelegramUsers SET State = 1 WHERE State BETWEEN 2 AND 12;" );

            migrationBuilder.Sql( "ALTER TABLE Drafts ADD COLUMN UserId INTEGER NOT NULL REFERENCES Users(Id);" );

            migrationBuilder.CreateIndex(
                name: "IX_Drafts_UserId_Type_IsCompleted",
                table: "Drafts",
                columns: new[] { "UserId", "Type", "IsCompleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Drafts_UserId_Type_IsCompleted",
                table: "Drafts");

            migrationBuilder.Sql( "ALTER TABLE Drafts DROP COLUMN UserId;" );
        }
    }
}
