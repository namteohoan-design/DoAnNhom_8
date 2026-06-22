using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnNhom_8.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentStatusToOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT * FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_NAME = 'Orders' AND COLUMN_NAME = 'PaymentStatus'
                )
                BEGIN
                    ALTER TABLE [Orders] ADD [PaymentStatus] int NOT NULL DEFAULT 0;
                END
            ");

            // Tự động chuyển đổi các đơn hàng cũ có Status = 2 (Đã thanh toán) thành Status = 1 (Chờ xác nhận) và PaymentStatus = 1 (Đã thanh toán)
            migrationBuilder.Sql("UPDATE Orders SET PaymentStatus = 1, Status = 1 WHERE Status = 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Phục hồi dữ liệu cũ nếu rollback migration
            migrationBuilder.Sql("UPDATE Orders SET Status = 2 WHERE PaymentStatus = 1 AND Status = 1");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "Orders");
        }
    }
}
