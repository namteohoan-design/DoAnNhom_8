using DoAnNhom_8.Models.ViewModels;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Mvc;
using MoMo;
using Newtonsoft.Json.Linq;
using DoAnNhom_8.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.Scripting;
using System.Net;
using Microsoft.Extensions.Logging;

namespace DoAnNhom_8.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDiscountCodeRepository _discountCodeRepository;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<CartController> _logger;
        
        public CartController(ApplicationDbContext _context, UserManager<ApplicationUser> userManage, IDiscountCodeRepository discountCodeRepository, IEmailSender emailSender, ILogger<CartController> logger)
        {
            _dataContext = _context;
            _userManager = userManage;
            _discountCodeRepository = discountCodeRepository;
            _emailSender = emailSender;
            _logger = logger;
        }
        [Route("gio-hang")]
        public IActionResult Index()
        {
            List<CartItemModel> cartitems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số tiền trước giảm giá
            decimal totalBeforeDiscount = cartitems.Sum(x => x.Quantity * x.Price);

            // Tính tổng số tiền đã giảm giá (giảm giá trên mỗi đơn vị nhân với số lượng)
            decimal totalDiscount = cartitems.Sum(x => x.Discount * x.Quantity);

            // Tính tổng số tiền sau khi đã giảm giá
            decimal grandTotal = totalBeforeDiscount - totalDiscount;

            // Tính tổng giá cũ sau khi đã giảm giá

            UserIndexViewModel cartVN = new()
            {
                CartItems = cartitems,
                GrandTotal = grandTotal,
                Total = totalBeforeDiscount,
                Discound = totalDiscount,

            };

            ViewBag.CartItemCount = GetCartItemCount(); // Truyền số lượng sản phẩm qua ViewBag
            return View(cartVN);
        }

        // Phương thức để lấy số lượng sản phẩm trong giỏ hàng
        private int GetCartItemCount()
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            return cart.Sum(item => item.Quantity);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int Id)
        {
            // Kiểm tra xem user đã đăng nhập chưa
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { 
                    success = false, 
                    requiresLogin = true,
                    message = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng",
                    loginUrl = Url.Action("Login", "Account", new { area = "Identity", returnUrl = Request.Path + Request.QueryString })
                });
            }

            ProductModel product = await _dataContext.Products.FindAsync(Id);
            
            if (product == null)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại" });
            }

            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == Id);

            int currentQtyInCart = cartItem?.Quantity ?? 0;
            if (currentQtyInCart + 1 > product.Quantity)
            {
                return Json(new { 
                    success = false, 
                    message = product.Quantity <= 0 
                        ? "Sản phẩm này đã tạm thời hết hàng." 
                        : $"Không thể thêm. Chỉ còn {product.Quantity} sản phẩm trong kho." 
                });
            }

            if (cartItem != null)
            {
                cartItem.Quantity += 1;
            }
            else
            {
                cart.Add(new CartItemModel(product));
            }

            HttpContext.Session.SetJson("Cart", cart);

            return Json(new { success = true, message = "Đã Thêm Sản Phẩm Vào Giỏ Hàng Của Bạn Thành Công Rồi Nè" });
        }

        public IActionResult Decrease(int Id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == Id);

            if (cartItem != null && cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
            }
            else
            {
                cart.RemoveAll(p => p.ProductId == Id);
            }

            UpdateSessionCart(cart);
            TempData["success"] = "Bớt Sản Phẩm Trong Giỏ Hàng Thành Công";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Increase(int Id)
        {
            ProductModel product = await _dataContext.Products.FindAsync(Id);
            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại";
                return RedirectToAction("Index");
            }

            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == Id);

            if (cartItem != null)
            {
                if (cartItem.Quantity + 1 > product.Quantity)
                {
                    TempData["error"] = $"Không thể tăng số lượng. Chỉ còn {product.Quantity} sản phẩm trong kho.";
                    return RedirectToAction("Index");
                }
                cartItem.Quantity++;
            }

            UpdateSessionCart(cart);
            TempData["success"] = "Thêm Sản Phẩm Vào Giỏ Hàng Thành Công";
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int Id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            cart.RemoveAll(p => p.ProductId == Id);
            UpdateSessionCart(cart);
            TempData["success"] = "Xóa Sản Phẩm Trong Giỏ Hàng Thành Công";
            return RedirectToAction("Index");
        }

        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");
            TempData["success"] = "Xóa Tất Cả Sản Phẩm Trong Giỏ Hàng Thành Công";
            return RedirectToAction("Index");
        }

        private void UpdateSessionCart(List<CartItemModel> cart)
        {
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }
        }

        public IActionResult Payment()
        {
            List<CartItemModel> cartitems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            
            if (cartitems == null || cartitems.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Kiểm tra số lượng tồn kho trước khi thanh toán MoMo
            foreach (var cartItem in cartitems)
            {
                var product = _dataContext.Products.FirstOrDefault(p => p.Id == cartItem.ProductId && !p.IsDeleted);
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
            
            // Tính tổng tiền - sử dụng decimal để tránh mất độ chính xác
            decimal totalDiscount = cartitems.Sum(x => x.Discount);
            decimal totalBeforeDiscount = cartitems.Sum(x => x.Quantity * x.Price);
            decimal totalAmount = totalBeforeDiscount - totalDiscount; // Tổng tiền sau khi áp dụng giảm giá
            
            // Log để debug
            _logger.LogInformation($"MoMo Payment - Total before discount: {totalBeforeDiscount:N0}, Discount: {totalDiscount:N0}, Total amount: {totalAmount:N0}");
            
            // Kiểm tra giới hạn thanh toán MoMo
            // Lưu ý: 
            // - MoMo test environment: giới hạn 20-50 triệu VNĐ
            // - MoMo production: giới hạn 50 triệu VNĐ cho giao dịch tiêu chuẩn
            // - Đối với đơn hàng lớn hơn, cần liên hệ MoMo để nâng cấp tài khoản hoặc sử dụng COD
            const decimal maxAmount = 50000000m; // 50 triệu VNĐ (giới hạn của MoMo)
            if (totalAmount > maxAmount)
            {
                TempData["error"] = $"Số tiền thanh toán ({totalAmount:N0} VNĐ) vượt quá giới hạn của MoMo (tối đa {maxAmount:N0} VNĐ). Vui lòng chọn phương thức thanh toán COD cho đơn hàng lớn hoặc liên hệ bộ phận hỗ trợ để được tư vấn.";
                return RedirectToAction("Index", "Cart");
            }
            
            // Kiểm tra số tiền tối thiểu (MoMo yêu cầu tối thiểu 1000 VNĐ)
            const decimal minAmount = 1000m;
            if (totalAmount < minAmount)
            {
                TempData["error"] = $"Số tiền thanh toán ({totalAmount:N0} VNĐ) quá nhỏ. Số tiền tối thiểu là {minAmount:N0} VNĐ.";
                return RedirectToAction("Index", "Cart");
            }
            
            // Chuyển decimal sang int để lưu vào TempData (TempData không hỗ trợ decimal)
            TempData["TotalAmount"] = (int)Math.Round(totalAmount);

            // MoMo Payment Gateway Configuration
            string endpoint = "https://test-payment.momo.vn/gw_payment/transactionProcessor";
            string partnerCode = "MOMOOJOI20210710";
            string accessKey = "iPXneGmrJH0G8FOP";
            string serectkey = "sFcbSGRSJjwGxwhhcEktCHWYUuTuPNDB";
            string orderInfo = "Thanh Toán Đơn Hàng SportZone";
            string returnUrl = $"{Request.Scheme}://{Request.Host}/Cart/ConfirmPaymentClient";
            string notifyurl = $"{Request.Scheme}://{Request.Host}/Cart/SavePayment";

            // Chuyển đổi sang long cho MoMo API để tránh overflow (MoMo chỉ nhận số nguyên)
            // Sử dụng long thay vì int để hỗ trợ số tiền lớn hơn
            long amountForMoMo = (long)Math.Round(totalAmount);
            string amount = amountForMoMo.ToString();
            
            // Log để debug
            _logger.LogInformation($"MoMo Payment - Amount for API: {amount} (long: {amountForMoMo})");
            string orderid = DateTime.Now.Ticks.ToString();
            string requestId = DateTime.Now.Ticks.ToString();
            string extraData = "";


            string rawHash = "partnerCode=" +
                partnerCode + "&accessKey=" +
                accessKey + "&requestId=" +
                requestId + "&amount=" +
                amount + "&orderId=" +
                orderid + "&orderInfo=" +
                orderInfo + "&returnUrl=" +
                returnUrl + "&notifyUrl=" +
                notifyurl + "&extraData=" +
                extraData;

            MoMoSecurity crypto = new MoMoSecurity();

            string signature = crypto.signSHA256(rawHash, serectkey);

            JObject message = new JObject
            {
                { "partnerCode", partnerCode },
                { "accessKey", accessKey },
                { "requestId", requestId },
                { "amount", amount },
                { "orderId", orderid },
                { "orderInfo", orderInfo },
                { "returnUrl", returnUrl },
                { "notifyUrl", notifyurl },
                { "extraData", extraData },
                { "requestType", "captureMoMoWallet" },
                { "signature", signature }
            };

            // Log request trước khi gửi
            _logger.LogInformation($"MoMo Payment Request - Amount: {amount}, OrderId: {orderid}, RequestId: {requestId}");
            _logger.LogInformation($"MoMo Payment Request JSON: {message.ToString()}");
            
            string responseFromMomo = PaymentRequest.sendPaymentRequest(endpoint, message.ToString());
            
            // Log response
            _logger.LogInformation($"MoMo Payment Response: {responseFromMomo}");
            
            // Kiểm tra response có rỗng không
            if (string.IsNullOrEmpty(responseFromMomo))
            {
                TempData["error"] = "Không nhận được phản hồi từ MoMo. Vui lòng thử lại sau hoặc chọn phương thức thanh toán COD.";
                return RedirectToAction("Index", "Cart");
            }
            
            try
            {
                JObject jmessage = JObject.Parse(responseFromMomo);
                var errorCode = jmessage.GetValue("errorCode");
                var messageValue = jmessage.GetValue("message");
                var localMessage = jmessage.GetValue("localMessage");
                
                // Kiểm tra errorCode từ MoMo
                // errorCode = 0 nghĩa là thành công
                string errorCodeStr = errorCode?.ToString() ?? "";
                bool isSuccess = errorCodeStr == "0" || errorCodeStr == "0.0";
                
                if (!isSuccess)
                {
                    // Có lỗi từ MoMo
                    string errorMsg = messageValue?.ToString() ?? "Lỗi không xác định từ MoMo";
                    string localMsg = localMessage?.ToString() ?? "";
                    string fullErrorMsg = !string.IsNullOrEmpty(localMsg) ? $"{errorMsg} ({localMsg})" : errorMsg;
                    
                    _logger.LogWarning($"MoMo Payment Error - ErrorCode: {errorCode}, Message: {messageValue}, LocalMessage: {localMessage}");
                    
                    // Nếu là lỗi Amount invalid, thêm gợi ý
                    if (errorCodeStr == "4")
                    {
                        TempData["error"] = $"Lỗi từ MoMo: {fullErrorMsg} (Mã lỗi: {errorCode}). Số tiền {totalAmount:N0} VNĐ vượt quá giới hạn của MoMo (tối đa 50 triệu VNĐ). Vui lòng chọn phương thức thanh toán COD cho đơn hàng lớn hoặc liên hệ bộ phận hỗ trợ.";
                    }
                    else
                    {
                        TempData["error"] = $"Lỗi từ MoMo: {fullErrorMsg} (Mã lỗi: {errorCode}). Vui lòng thử lại hoặc chọn phương thức thanh toán COD.";
                    }
                    return RedirectToAction("Index", "Cart");
                }
                
                // Thành công - lấy payUrl
                var payUrlToken = jmessage.GetValue("payUrl");
                
                if (payUrlToken != null && !string.IsNullOrEmpty(payUrlToken.ToString()))
                {
                    string payUrl = payUrlToken.ToString();
                    _logger.LogInformation($"MoMo Payment Success - Redirecting to: {payUrl}");
                    return Redirect(payUrl);
                }
                else
                {
                    _logger.LogWarning($"MoMo Payment Success but no payUrl - Response: {responseFromMomo}");
                    TempData["error"] = "MoMo không trả về URL thanh toán. Vui lòng thử lại hoặc chọn phương thức thanh toán COD.";
                    return RedirectToAction("Index", "Cart");
                }
            }
            catch (Newtonsoft.Json.JsonReaderException jsonEx)
            {
                _logger.LogError($"Error parsing MoMo JSON response: {jsonEx.Message}. Response: {responseFromMomo}");
                TempData["error"] = $"Lỗi xử lý phản hồi từ MoMo: {jsonEx.Message}. Vui lòng thử lại hoặc chọn phương thức thanh toán COD.";
                return RedirectToAction("Index", "Cart");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error processing MoMo response: {ex.Message}. Response: {responseFromMomo}");
                TempData["error"] = $"Lỗi xử lý response từ MoMo: {ex.Message}. Vui lòng thử lại hoặc chọn phương thức thanh toán COD.";
                return RedirectToAction("Index", "Cart");
            }
        }

        public IActionResult Error()
        {
            // Có thể thêm logic xử lý lỗi ở đây nếu cần thiết
            return View();
        }

        public async Task<IActionResult> ConfirmPaymentClient(Result result, string fullName, string phoneNumber, string address, string orderCode)
        {
            ApplicationUser user = await _userManager.GetUserAsync(User);
            
            // Nếu có orderCode từ COD thì chỉ hiển thị, không tạo order mới
            bool isCodPayment = !string.IsNullOrEmpty(orderCode);
            
            if (!isCodPayment)
            {
                // Thanh toán MoMo - KIỂM TRA KẾT QUẢ TRƯỚC KHI TẠO ORDER
                
                // Xử lý kết quả từ MoMo
                string rMessage = result?.message ?? "";
                string rOrderId = result?.orderId ?? "";
                string rErrorCode = result?.errorCode ?? "";
                
                // Log để debug
                _logger.LogInformation($"MoMo Payment Callback - ErrorCode: {rErrorCode}, Message: {rMessage}, OrderId: {rOrderId}");
                
                // KIỂM TRA: Chỉ tạo order khi thanh toán THÀNH CÔNG (errorCode == "0")
                bool isPaymentSuccess = rErrorCode == "0" || rErrorCode == "0.0";
                
                if (!isPaymentSuccess)
                {
                    // Thanh toán KHÔNG thành công - KHÔNG tạo order
                    string errorMsg = !string.IsNullOrEmpty(rMessage) ? rMessage : "Giao dịch không thành công";
                    _logger.LogWarning($"MoMo Payment Failed - ErrorCode: {rErrorCode}, Message: {errorMsg}");
                    
                    TempData["error"] = $"Thanh toán MoMo không thành công: {errorMsg}. Đơn hàng chưa được tạo. Vui lòng thử lại hoặc chọn phương thức thanh toán khác.";
                    return RedirectToAction("Index", "Cart");
                }
                
                // Thanh toán THÀNH CÔNG - Tạo order mới
                orderCode = Guid.NewGuid().ToString();
                
                // Lấy thông tin từ TempData nếu có (từ MoMo payment)
                if (string.IsNullOrEmpty(fullName) && TempData.ContainsKey("FullName"))
                {
                    fullName = TempData["FullName"]?.ToString();
                }
                if (string.IsNullOrEmpty(phoneNumber) && TempData.ContainsKey("PhoneNumber"))
                {
                    phoneNumber = TempData["PhoneNumber"]?.ToString();
                }
                if (string.IsNullOrEmpty(address) && TempData.ContainsKey("Address"))
                {
                    address = TempData["Address"]?.ToString();
                }
                string note = "";
                if (TempData.ContainsKey("Note"))
                {
                    note = TempData["Note"]?.ToString() ?? "";
                }
                
                // Lấy thông tin giỏ hàng từ Session
                List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

                if (cartItems == null || cartItems.Count == 0)
                {
                    TempData["error"] = "Giỏ hàng trống. Không thể tạo đơn hàng.";
                    return RedirectToAction("Index", "Cart");
                }

                // Tính tổng số lượng và tổng giá tiền của tất cả các mục OrderDetails (sau khi giảm giá)
                int totalQuantity = cartItems.Sum(od => od.Quantity);
                decimal totalPrice = cartItems.Sum(od => (od.Price - od.Discount) * od.Quantity);
                
                // Tạo OrderModel
                var orderItem = new OrderModel
                {
                    Ordercode = orderCode,
                    UserName = user.UserName,
                    Status = SD.Status_PendingConfirmation, 
                    PaymentStatus = SD.PaymentStatus_Paid,
                    CreatedDate = DateTime.Now
                };

                // Thêm đơn hàng vào database
                _dataContext.Add(orderItem);
                await _dataContext.SaveChangesAsync();

                // Tạo OrderDetails cho TỪNG sản phẩm trong giỏ hàng
                foreach (var cartItem in cartItems)
                {
                    // Kiểm tra xem ProductId có tồn tại trong database không
                    var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId && !p.IsDeleted);
                    if (product == null)
                    {
                        continue; // Bỏ qua sản phẩm không tồn tại
                    }

                    // Trừ số lượng tồn kho
                    product.Quantity -= cartItem.Quantity;
                    _dataContext.Update(product);

                    var orderDetail = new OrderDetails
                    {
                        OrderCode = orderCode,
                        ProductId = (int)cartItem.ProductId, // Sử dụng ProductId thực sự từ cartItem
                        Price = cartItem.Price - cartItem.Discount,
                        Quantity = cartItem.Quantity,
                        PhoneNumber = phoneNumber ?? user.PhoneNumber,
                        UserName = user.UserName,
                        Address = address,
                        FullName = fullName ?? user.UserName
                    };

                    // Thêm OrderDetails vào database
                    _dataContext.Add(orderDetail);
                }

                // Tạo một đối tượng MoMoPayment để lưu vào cơ sở dữ liệu
                MoMoPayment payment = new MoMoPayment
                {
                    OrderId = rOrderId,
                    Message = rMessage,
                    ErrorCode = rErrorCode,
                    Price = totalPrice,
                    Quantity = totalQuantity,
                    PhoneNumber = phoneNumber ?? user.PhoneNumber,
                    OrderCode = orderCode,
                    ProductId = cartItems.FirstOrDefault()?.ProductId ?? 0, // Lấy ProductId đầu tiên hoặc 0
                    Address = address,
                    UserName = user.UserName
                };

                // Thêm payment vào cơ sở dữ liệu
                _dataContext.MoMoPayments.Add(payment);
                
                // XÓA GIỎ HÀNG chỉ khi thanh toán thành công
                HttpContext.Session.Remove("Cart");
                
                // Lưu tất cả thay đổi
                await _dataContext.SaveChangesAsync();
                
                _logger.LogInformation($"MoMo Payment Success - Order created: {orderCode}");

                // Gửi email xác nhận đơn hàng khi thanh toán MoMo thành công
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    var emailSubject = "[SportZone] Xác nhận thanh toán đơn hàng thành công";
                    var emailBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; color: #333; line-height: 1.6;'>
                            <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px;'>
                                <h2 style='color: #4CAF50; border-bottom: 2px solid #4CAF50; padding-bottom: 10px;'>Thanh toán thành công!</h2>
                                <p>Xin chào <strong>{user.UserName}</strong>,</p>
                                <p>Đơn hàng của bạn đã được thanh toán thành công qua ví điện tử MoMo.</p>
                                <h3 style='color: #4CAF50;'>Thông tin đơn hàng:</h3>
                                <ul style='list-style-type: none; padding-left: 0;'>
                                    <li style='margin-bottom: 5px;'><strong>Mã đơn hàng:</strong> {orderCode}</li>
                                    <li style='margin-bottom: 5px;'><strong>Mã giao dịch MoMo:</strong> {rOrderId}</li>
                                    <li style='margin-bottom: 5px;'><strong>Tổng số lượng:</strong> {totalQuantity}</li>
                                    <li style='margin-bottom: 5px;'><strong>Tổng tiền:</strong> <span style='color: #E91E63; font-weight: bold;'>{totalPrice:N0} VNĐ</span></li>
                                    <li style='margin-bottom: 5px;'><strong>Phương thức thanh toán:</strong> Ví điện tử MoMo</li>
                                    <li style='margin-bottom: 5px;'><strong>Trạng thái:</strong> Đã thanh toán</li>
                                </ul>
                                <p>Chúng tôi sẽ xử lý và giao hàng cho bạn trong thời gian sớm nhất.</p>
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

                // Gửi email thông báo cho Admin khi thanh toán MoMo thành công
                try
                {
                    var itemsListHtml = string.Join("", cartItems.Select(item => $@"
                        <tr>
                            <td style='padding: 8px; border: 1px solid #ddd;'>{item.ProductName}</td>
                            <td style='padding: 8px; border: 1px solid #ddd; text-align: center;'>{item.Quantity}</td>
                            <td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Price:N0} VNĐ</td>
                            <td style='padding: 8px; border: 1px solid #ddd; text-align: right;'>{item.Total:N0} VNĐ</td>
                        </tr>"));

                    var adminEmailSubject = $"[SportZone] Đơn hàng mới (MoMo) - Mã đơn: {orderCode}";
                    var adminEmailBody = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                            <h2 style='color: #FF5722;'>Bạn có một đơn đặt hàng mới (Đã thanh toán qua MoMo)!</h2>
                            <p>Hệ thống vừa nhận được đơn đặt hàng mới từ tài khoản <strong>{user.UserName}</strong>.</p>
                            
                            <h3 style='border-bottom: 2px solid #FF5722; padding-bottom: 5px; color: #FF5722;'>Thông tin khách hàng và giao nhận:</h3>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                                <tr>
                                    <td style='width: 180px; font-weight: bold; padding: 6px 0;'>Họ tên người nhận:</td>
                                    <td>{(string.IsNullOrEmpty(fullName) ? user.UserName : fullName)}</td>
                                </tr>
                                <tr>
                                    <td style='font-weight: bold; padding: 6px 0;'>Số điện thoại:</td>
                                    <td>{(string.IsNullOrEmpty(phoneNumber) ? user.PhoneNumber : phoneNumber)}</td>
                                </tr>
                                <tr>
                                    <td style='font-weight: bold; padding: 6px 0;'>Địa chỉ giao hàng:</td>
                                    <td>{address}</td>
                                </tr>
                                <tr>
                                    <td style='font-weight: bold; padding: 6px 0;'>Phương thức thanh toán:</td>
                                    <td>Ví điện tử MoMo (Đã thanh toán)</td>
                                </tr>
                                <tr>
                                    <td style='font-weight: bold; padding: 6px 0;'>Mã giao dịch MoMo:</td>
                                    <td>{rOrderId}</td>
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
            }
            // Nếu là COD payment, order đã được tạo trong CheckoutController, chỉ cần hiển thị

            // Set ViewBag để hiển thị trong view
            ViewBag.OrderCode = orderCode;
            return View();
        }

        public async Task<IActionResult> ManualMoMoPayment(string orderCode)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.Ordercode == orderCode);
            if (order == null)
            {
                return NotFound();
            }

            // Lấy chi tiết đơn để tính tổng
            var orderDetails = await _dataContext.OrderDetails.Where(od => od.OrderCode == orderCode).ToListAsync();
            decimal totalAmount = orderDetails.Sum(od => od.Price * od.Quantity);

            ViewBag.OrderCode = orderCode;
            ViewBag.TotalAmount = totalAmount;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SavePayment(MoMoPayment payment)
        {
            _dataContext.MoMoPayments.Add(payment);
            await _dataContext.SaveChangesAsync();

            
            return StatusCode(200); 
        }

        public IActionResult Details(int id)
        {
            var product = _dataContext.Products.Include(p => p.Category).Include(p => p.Brand).FirstOrDefault(p => p.Id == id && p.IsDeleted == false);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> ApplyDiscount(string discountCode)
        {
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var discountCodeEntity = await _discountCodeRepository.GetDiscountCodeByCodeAsync(discountCode);
            if (discountCodeEntity != null)
            {
                decimal discountRate = discountCodeEntity.Discount;
                string successMessage = $"Đã áp dụng mã giảm giá {discountCode} thành công.";

                foreach (var item in cartItems)
                {
                    decimal discountAmount = item.Price * discountRate;
                    item.Discount = discountAmount;
                }

                HttpContext.Session.SetJson("Cart", cartItems);
                TempData["success"] = successMessage;
            }
            else
            {
                TempData["error"] = "Mã giảm giá không hợp lệ.";
            }

            return RedirectToAction("Index");
        }


    }
}


