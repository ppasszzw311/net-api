using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NET_API.Migrations
{
    /// <inheritdoc />
    public partial class AddNugRefreshTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "nug_refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    user_id = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    token_hash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    expires_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "TEXT", nullable: true),
                    created_by_ip = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    revoked_by_ip = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    replaced_by_token_hash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nug_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_nug_refresh_tokens_nug_users_user_id",
                        column: x => x.user_id,
                        principalTable: "nug_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_nug_refresh_tokens_token_hash",
                table: "nug_refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_nug_refresh_tokens_user_id",
                table: "nug_refresh_tokens",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "nug_refresh_tokens");
        }
    }
}
