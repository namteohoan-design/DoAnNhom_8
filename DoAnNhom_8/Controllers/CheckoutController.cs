using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom_8.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _datacontext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public CheckoutController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _datacontext = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string fullName, string phoneNumber, string address, string note, string paymentMethod)
        {
            // Lấy thông tin người dùng từ Identity
            ApplicationUser user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                // Nếu người dùng không đăng nhập, chuyển hướng đến trang đăng nhập
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            // Lấy thông tin giỏ hàng từ Session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (cartItems == null || cartItems.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Kiểm tra số lượng tồn kho trước khi tạo đơn hàng
            foreach (var cartItem in cartItems)
            {
                var product = await _datacontext.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId && !p.IsDeleted);
                if (product == null)
                {
                    TempData["error"] = $"Sản phẩm '{cartItem.ProductName}' không tồn tại hoặc đã ngừng kinh doanh.";
                    return RedirectToAction("Index", "Cart");
                }

                if (product.Quantity < cartItem.Quantity)
                {
                    TempData["error"] = $"Sản phẩm '{cartItem.ProductName}' không đủ số lượng trong kho. Chỉ còn {product.Quantity} sản phẩm.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Validate MoMo Limits BEFORE creating the order
            if (paymentMethod == "MOMO")
            {
                decimal totalDiscount = cartItems.Sum(x => x.Discount * x.Quantity);
                decimal totalBeforeDiscount = cartItems.Sum(x => x.Quantity * x.Price);
                decimal totalAmount = totalBeforeDiscount - totalDiscount;
                
                const decimal maxAmount = 50000000m; // 50 triệu VNĐ
                if (totalAmount > maxAmount)
                {
                    TempData["error"] = $"Số tiền thanh toán ({totalAmount:N0} VNĐ) vượt quá giới hạn của MoMo (tối đa {maxAmount:N0} VNĐ). Vui lòng chọn COD.";
                    return RedirectToAction("Index", "Cart");
                }
                
                const decimal minAmount = 1000m;
                if (totalAmount < minAmount)
                {
                    TempData["error"] = $"Số tiền thanh toán ({totalAmount:N0} VNĐ) quá nhỏ. Số tiền tối thiểu là {minAmount:N0} VNĐ.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Tạo mã đơn hàng

            var orderCode = Guid.NewGuid().ToString();
            var orderItem = new OrderModel
            {
                Ordercode = orderCode,
                UserName = user.UserName,
                Status = SD.Status_PendingConfirmation, 
                PaymentStatus = SD.PaymentStatus_Unpaid,
                CreatedDate = DateTime.Now
            };

            // Thêm đơn hàng vào database
            _datacontext.Add(orderItem);
            await _datacontext.SaveChangesAsync();

            // Tính tổng số lượng và tổng giá tiền của tất cả các mục OrderDetails (sau khi giảm giá)
            int totalQuantity = cartItems.Sum(od => od.Quantity);
            decimal totalPrice = cartItems.Sum(od => (od.Price - od.Discount) * od.Quantity);

            // Tạo OrderDetails cho TỪNG sản phẩm trong giỏ hàng
            foreach (var cartItem in cartItems)
            {
                // Kiểm tra xem ProductId có tồn tại trong database không
                var product = await _datacontext.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId && !p.IsDeleted);
                if (product == null)
                {
                    continue; // Bỏ qua sản phẩm không tồn tại
                }

                // Trừ số lượng tồn kho
                product.Quantity -= cartItem.Quantity;
                _datacontext.Update(product);

                var orderDetail = new OrderDetails
                {
                    OrderCode = orderCode,
                    ProductId = (int)cartItem.ProductId, // Sử dụng ProductId thực sự từ cartItem
                    Price = cartItem.Price - cartItem.Discount,
                    Quantity = cartItem.Quantity,
                    PhoneNumber = phoneNumber,
                    UserName = user.UserName,
                    Address = address,
                    FullName = fullName
                };

                // Thêm OrderDetails vào database
                _datacontext.Add(orderDetail);
            }

            // Xóa thông tin giỏ hàng từ Session
            HttpContext.Session.Remove("Cart");

            // Lưu các thay đổi vào database
            await _datacontext.SaveChangesAsync();

            // Gửi email xác nhận đơn hàng
            if (!string.IsNullOrEmpty(user.Email))
            {
                var emailSubject = "[SportZone] Xác nhận đơn hàng thành công";
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                            <h2 style='color: #4CAF50; border-bottom: 2px solid #4CAF50; padding-bottom: 10px;'>Cảm ơn bạn đã đặt hàng!</h2>
                            <p>Xin chào <strong>{fullName}</strong>,</p>
                            <p>Đơn hàng của bạn đã được xác nhận thành công.</p>
                            <h3 style='color: #4CAF50;'>Thông tin đơn hàng:</h3>
                            <ul style='list-style-type: none; padding-left: 0;'>
                                <li style='margin-bottom: 5px;'><strong>Mã đơn hàng:</strong> {orderCode}</li>
                                <li style='margin-bottom: 5px;'><strong>Họ tên:</strong> {fullName}</li>
                                <li style='margin-bottom: 5px;'><strong>Số điện thoại:</strong> {phoneNumber}</li>
                                <li style='margin-bottom: 5px;'><strong>Địa chỉ giao hàng:</strong> {address}</li>
                                <li style='margin-bottom: 5px;'><strong>Tổng số lượng:</strong> {totalQuantity}</li>
                                <li style='margin-bottom: 5px;'><strong>Tổng tiền:</strong> <span style='color: #E91E63; font-weight: bold;'>{totalPrice:N0} VNĐ</span></li>
                                <li style='margin-bottom: 5px;'><strong>Phương thức thanh toán:</strong> {(paymentMethod == "MOMO" ? "Chuyển khoản MoMo" : "Thanh toán khi nhận hàng (COD)")}</li>
                            </ul>
                            <p>Chúng tôi sẽ liên hệ với bạn trong thời gian sớm nhất để xác nhận và giao hàng.</p>
                            <p>Trân trọng,<br/>Đội ngũ SportZone</p>
                            <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
                            <p style='font-size: 12px; color: #999; text-align: center; margin-bottom: 0;'>
                                Đây là email tự động từ hệ thống SportZone.<br/>
                                <strong>Hotline:</strong> 1900 xxxx | <strong>Email:</strong> support@sportzone.vn<br/>
                                <strong>Địa chỉ:</strong> 123 Đường Thể Thao, Quận 1, TP. Hồ Chí Minh.
                            </p>
                        </div>
                    </body>
                    </html>";
                
                await _emailSender.SendEmailAsync(user.Email, emailSubject, emailBody);
            }

            // Gửi email thông báo cho Admin
            try
            {
                var itemsListHtml = string.Join("", cartItems.Select(item => $@"
                    <tr>
                        <td style='padding: 8px; border: 1px solid #ddd;'>{item.ProductName}</td>
                        <td style='padding: 8px; border: 1px solid #ddd; text-align: center;'>{item.Quantity}</td>
                        <td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Price:N0} VNĐ</td>
                        <td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Total:N0} VNĐ</td>
                    </tr>"));

                var adminEmailSubject = $"[SportZone] Đơn hàng mới ({(paymentMethod == "MOMO" ? "MoMo" : "COD")}) - Mã đơn: {orderCode}";
                var adminEmailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                        <h2 style='color: #FF5722;'>Bạn có một đơn đặt hàng mới ({(paymentMethod == "MOMO" ? "MoMo" : "COD")})!</h2>
                        <p>Hệ thống vừa nhận được đơn đặt hàng mới từ tài khoản <strong>{user.UserName}</strong>.</p>
                        
                        <h3 style='border-bottom: 2px solid #FF5722; padding-bottom: 5px; color: #FF5722;'>Thông tin khách hàng và giao nhận:</h3>
                        <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tr>
                                <td style='width: 180px; font-weight: bold; padding: 6px 0;'>Họ tên người nhận:</td>
                                <td>{fullName}</td>
                            </tr>
                            <tr>
                                <td style='font-weight: bold; padding: 6px 0;'>Số điện thoại:</td>
                                <td>{phoneNumber}</td>
                            </tr>
                            <tr>
                                <td style='font-weight: bold; padding: 6px 0;'>Địa chỉ giao hàng:</td>
                                <td>{address}</td>
                            </tr>
                            <tr>
                                <td style='font-weight: bold; padding: 6px 0;'>Phương thức thanh toán:</td>
                                <td>{(paymentMethod == "MOMO" ? "Chuyển khoản MoMo" : "Thanh toán khi nhận hàng (COD)")}</td>
                            </tr>
                            <tr>
                                <td style='font-weight: bold; padding: 6px 0;'>Ghi chú:</td>
                                <td>{(string.IsNullOrEmpty(note) ? "Không có" : note)}</td>
                            </tr>
                        </table>

                        <h3 style='border-bottom: 2px solid #FF5722; padding-bottom: 5px; color: #FF5722;'>Chi tiết sản phẩm:</h3>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <thead>
                                <tr style='background-color: #f2f2f2;'>
                                    <th style='padding: 10px; border: 1px solid #ddd; text-align: left;'>Sản phẩm</th>
                                    <th style='padding: 10px; border: 1px solid #ddd; text-align: center; width: 80px;'>SL</th>
                                    <th style='padding: 10px; border: 1px solid #ddd; text-align: right; width: 120px;'>Đơn giá</th>
                                    <th style='padding: 10px; border: 1px solid #ddd; text-align: right; width: 140px;'>Thành tiền</th>
                                </tr>
                            </thead>
                            <tbody>
                                {itemsListHtml}
                            </tbody>
                            <tfoot>
                                <tr style='font-weight: bold;'>
                                    <td colspan='3' style='padding: 10px; border: 1px solid #ddd; text-align: right;'>Tổng tiền:</td>
                                    <td style='padding: 10px; border: 1px solid #ddd; text-align: right; color: #E91E63; font-size: 16px;'>{totalPrice:N0} VNĐ</td>
                                </tr>
                            </tfoot>
                        </table>
                        
                        <p style='margin-top: 30px; font-size: 12px; color: #666; border-top: 1px solid #eee; padding-top: 10px;'>
                            Đây là email tự động từ hệ thống SportZone. Vui lòng truy cập trang quản trị để xem và xử lý đơn hàng.
                        </p>
                    </body>
                    </html>";

                await _emailSender.SendEmailAsync("namteohoan@gmail.com", adminEmailSubject, adminEmailBody);
            }
            catch (Exception)
            {
                // Bỏ qua lỗi gửi mail admin để tránh làm gián đoạn trải nghiệm của người dùng
            }


            if (paymentMethod == "MOMO")
            {
                return RedirectToAction("ManualMoMoPayment", "Cart", new { orderCode = orderCode });
            }

            // Chuyển hướng đến trang xác nhận thanh toán với OrderCode
            return RedirectToAction("ConfirmPaymentClient", "Cart", new { orderCode = orderCode });
        }
    }
}
