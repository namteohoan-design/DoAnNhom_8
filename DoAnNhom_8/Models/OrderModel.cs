namespace DoAnNhom_8.Models
{
    public class OrderModel
    {
        public int Id { get; set; }
        public string Ordercode { get; set; }
        public string UserName { get; set; }

        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public int PaymentStatus { get; set; } // 0: Chưa thanh toán, 1: Đã thanh toán
    }
}
