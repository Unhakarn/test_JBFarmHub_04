using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jbfarmhubbend.Migrations
{
    /// <inheritdoc />
    public partial class AddExplicitIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_uo_ms_code",
                table: "uo_ms",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_stock_transactions_document_number",
                table: "stock_transactions",
                column: "document_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_stock_transactions_transaction_date",
                table: "stock_transactions",
                column: "transaction_date");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_requests_document_number",
                table: "purchase_requests",
                column: "document_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_purchase_requests_request_date",
                table: "purchase_requests",
                column: "request_date");

            migrationBuilder.CreateIndex(
                name: "ix_items_code",
                table: "items",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_item_categories_code",
                table: "item_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_business_partners_code",
                table: "business_partners",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_date_time",
                table: "audit_logs",
                column: "date_time");

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_table_name",
                table: "audit_logs",
                column: "table_name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_users_username",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_uo_ms_code",
                table: "uo_ms");

            migrationBuilder.DropIndex(
                name: "ix_stock_transactions_document_number",
                table: "stock_transactions");

            migrationBuilder.DropIndex(
                name: "ix_stock_transactions_transaction_date",
                table: "stock_transactions");

            migrationBuilder.DropIndex(
                name: "ix_purchase_requests_document_number",
                table: "purchase_requests");

            migrationBuilder.DropIndex(
                name: "ix_purchase_requests_request_date",
                table: "purchase_requests");

            migrationBuilder.DropIndex(
                name: "ix_items_code",
                table: "items");

            migrationBuilder.DropIndex(
                name: "ix_item_categories_code",
                table: "item_categories");

            migrationBuilder.DropIndex(
                name: "ix_business_partners_code",
                table: "business_partners");

            migrationBuilder.DropIndex(
                name: "ix_audit_logs_date_time",
                table: "audit_logs");

            migrationBuilder.DropIndex(
                name: "ix_audit_logs_table_name",
                table: "audit_logs");
        }
    }
}
