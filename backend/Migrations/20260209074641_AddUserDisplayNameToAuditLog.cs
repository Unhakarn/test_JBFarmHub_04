using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jbfarmhubbend.Migrations
{
    /// <inheritdoc />
    public partial class AddUserDisplayNameToAuditLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "user_display_name",
                table: "audit_logs",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "user_display_name",
                table: "audit_logs");
        }
    }
}
