using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DoAnNhom_8.Controllers
{
    [Authorize]
    public class OrderHistoryController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderHistoryController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _dataContext = context;
            _userManager = userManager;
        }

        [Route("lich-su-don-hang")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            var orders = await _dataContext.Orders
                .Where(o => o.UserName == user.UserName)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            var orderCodes = orders.Select(o => o.Ordercode).ToList();
            var orderTotals = await _dataContext.OrderDetails
                .Where(od => orderCodes.Contains(od.OrderCode))
                .GroupBy(od => od.OrderCode)
                .Select(g => new { OrderCode = g.Key, Total = g.Sum(x => x.Price * x.Quantity) })
                .ToDictionaryAsync(x => x.OrderCode, x => x.Total);
                
            ViewBag.OrderTotals = orderTotals;

            return View(orders);
        }

        [Route("chi-tiet-don-hang/{orderCode}")]
        public async Task<IActionResult> Details(string orderCode)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.Ordercode == orderCode && o.UserName == user.UserName);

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
        public async Task<IActionResult> CancelOrder(string orderCode)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }

            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.Ordercode == orderCode && o.UserName == user.UserName);

            if (order == null || order.Status != SD.Status_PendingConfirmation)
            {
                TempData["error"] = "Không thể hủy đơn hàng này.";
                return RedirectToAction("Index");
            }

            // Hủy đơn hàng và cộng lại tồn kho
            order.Status = SD.Status_Cancelled;
            _dataContext.Update(order);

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

            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Đã hủy đơn hàng thành công.";
            return RedirectToAction("Index");
        }
    }
}

