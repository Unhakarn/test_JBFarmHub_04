using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jbfarmhubbend.Migrations
{
    /// <inheritdoc />
    public partial class AddStockBalanceConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "stock_balances",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "stock_balances");
        }
    }
}
