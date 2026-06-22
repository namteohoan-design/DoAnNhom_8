namespace DoAnNhom_8.Models
{
    public static class SD
    {
        public const string Role_Customer = "Customer";
        public const string Role_Admin = "Admin";
        public const string Role_Staff = "Staff";

        // Order Statuses
        public const int Status_Cancelled = 0;
        public const int Status_PendingConfirmation = 1;
        public const int Status_Paid = 2;
        public const int Status_Processing = 3;
        public const int Status_Shipped = 4;
        public const int Status_Delivered = 5;

        // Payment Statuses
        public const int PaymentStatus_Unpaid = 0; // Chưa thanh toán
        public const int PaymentStatus_Paid = 1;   // Đã thanh toán
    }

}
