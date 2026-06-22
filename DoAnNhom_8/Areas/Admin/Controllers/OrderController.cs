using DoAnNhom_8.Models;
using DoAnNhom_8.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Staff)]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        public OrderController(ApplicationDbContext context)
        {
            _dataContext = context;
        }
        public async Task<IActionResult> Index(int? status, int? paymentStatus)
        {
            await Task.CompletedTask;
            var query = _dataContext.Orders.AsQueryable();
            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }
            if (paymentStatus.HasValue)
            {
                query = query.Where(o => o.PaymentStatus == paymentStatus.Value);
            }
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPaymentStatus = paymentStatus;
            return View(await query.OrderByDescending(p => p.Id).ToListAsync());
        }

        public async Task<IActionResult> Details(string orderCode)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.Ordercode == orderCode);
            if (order == null)
            {
                return NotFound();
            }

            var orderDetails = await _dataContext.OrderDetails
                .Include(od => od.Product)
                .Where(od => od.OrderCode == orderCode)
                .ToListAsync();

            ViewBag.Order = order;
            return View(orderDetails);
        }

        [HttpPost]
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Staff)]
        public async Task<IActionResult> UpdateStatus(string orderCode, int status, int paymentStatus)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.Ordercode == orderCode);
            if (order == null)
            {
                return NotFound();
            }

            // Nếu hủy đơn hàng, cộng lại tồn kho
            if (status == SD.Status_Cancelled && order.Status != SD.Status_Cancelled)
            {
                var orderDetails = await _dataContext.OrderDetails
                    .Where(od => od.OrderCode == orderCode)
                    .ToListAsync();

                foreach (var detail in orderDetails)
                {
                    var product = await _dataContext.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.Quantity += detail.Quantity;
                        _dataContext.Update(product);
                    }
                }
            }
            // Nếu từ trạng thái hủy chuyển sang trạng thái khác, cần trừ tồn kho
            else if (order.Status == SD.Status_Cancelled && status != SD.Status_Cancelled)
            {
                 var orderDetails = await _dataContext.OrderDetails
                    .Where(od => od.OrderCode == orderCode)
                    .ToListAsync();

                foreach (var detail in orderDetails)
                {
                    var product = await _dataContext.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        if (product.Quantity >= detail.Quantity) {
                            product.Quantity -= detail.Quantity;
                        } else {
                            product.Quantity = 0;
                        }
                        _dataContext.Update(product);
                    }
                }
            }

            order.Status = status;
            
            // Chỉ Admin mới được quyền đổi trạng thái thanh toán
            if (User.IsInRole(SD.Role_Admin))
            {
                order.PaymentStatus = paymentStatus;
            }

            _dataContext.Update(order);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Cập nhật trạng thái đơn hàng thành công";
            return RedirectToAction("Index");
        }
    }
}
