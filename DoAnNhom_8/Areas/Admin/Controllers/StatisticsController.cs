using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DoAnNhom_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _dataContext;

        public StatisticsController(ApplicationDbContext context)
        {
            _dataContext = context;
        }

        [Route("Admin/Statistics")]
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            // Thiết lập giá trị mặc định cho ngày lọc nếu không có
            DateTime sDate = startDate ?? DateTime.MinValue;
            DateTime eDate = endDate ?? DateTime.MaxValue;

            // Truy vấn cơ bản cho đơn hàng theo thời gian
            var ordersInPeriod = _dataContext.Orders.Where(o => o.CreatedDate >= sDate && o.CreatedDate <= eDate);
            var completedOrdersInPeriod = ordersInPeriod.Where(o => o.Status == SD.Status_Delivered);

            // --- 1. THỐNG KÊ DOANH THU THỰC TẾ (Đơn hoàn thành) ---
            var totalRevenue = await _dataContext.OrderDetails
                .Join(completedOrdersInPeriod, od => od.OrderCode, o => o.Ordercode, (od, o) => od.Price * od.Quantity)
                .SumAsync();

            var totalProductsSold = await _dataContext.OrderDetails
                .Join(completedOrdersInPeriod, od => od.OrderCode, o => o.Ordercode, (od, o) => od.Quantity)
                .SumAsync();

            // --- 2. DOANH THU HÔM NAY ---
            var today = DateTime.Today;
            var todayOrders = _dataContext.Orders.Where(o => o.CreatedDate.Date == today && o.Status == SD.Status_Delivered);
            var todayRevenue = await _dataContext.OrderDetails
                .Join(todayOrders, od => od.OrderCode, o => o.Ordercode, (od, o) => od.Price * od.Quantity)
                .SumAsync();

            // --- 3. DOANH THU ĐANG CHỜ ---
            var pendingOrders = ordersInPeriod.Where(o => o.Status != SD.Status_Cancelled && o.Status != SD.Status_Delivered);
            var revenuePending = await _dataContext.OrderDetails
                .Join(pendingOrders, od => od.OrderCode, o => o.Ordercode, (od, o) => od.Price * od.Quantity)
                .SumAsync();

            // --- 4. TRẠNG THÁI ĐƠN HÀNG ---
            var totalOrdersCount = await ordersInPeriod.CountAsync();
            var statusCounts = await ordersInPeriod
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            // --- 5. TOP 5 KHÁCH HÀNG CHI TIÊU NHIỀU NHẤT ---
            var topCustomers = await ordersInPeriod
                .Where(o => o.Status == SD.Status_Delivered) // Chỉ tính đơn thành công
                .Join(_dataContext.OrderDetails, o => o.Ordercode, od => od.OrderCode, (o, od) => new { o.UserName, od.Price, od.Quantity })
                .GroupBy(x => x.UserName)
                .Select(g => new
                {
                    UserName = g.Key,
                    TotalSpent = g.Sum(x => x.Price * x.Quantity),
                    OrderCount = g.Select(x => x).Count() // Đây là số dòng chi tiết, thực tế nên đếm DISTINCT OrderCode nếu muốn chuẩn hơn
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(5)
                .ToListAsync();

            // --- 6. CẢNH BÁO KHO (Dữ liệu tức thời, không theo ngày lọc) ---
            var lowStockProducts = await _dataContext.Products
                .Where(p => p.Quantity < 10)
                .Select(p => new { p.Name, p.Quantity, p.Image })
                .OrderBy(p => p.Quantity)
                .ToListAsync();

            // --- 7. DOANH THU THEO THÁNG ---
            var monthlyRevenue = await completedOrdersInPeriod
                .Join(_dataContext.OrderDetails, o => o.Ordercode, od => od.OrderCode, (o, od) => new { o.CreatedDate, od.Price, od.Quantity })
                .GroupBy(x => new { x.CreatedDate.Year, x.CreatedDate.Month })
                .Select(g => new { Month = g.Key.Month, Year = g.Key.Year, Revenue = g.Sum(x => x.Price * x.Quantity) })
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
                .Take(6).ToListAsync();

            // --- 8. THEO DANH MỤC & THƯƠNG HIỆU ---
            var revenueByCategory = await _dataContext.OrderDetails
                .Join(completedOrdersInPeriod, od => od.OrderCode, o => o.Ordercode, (od, o) => od)
                .Include(od => od.Product).ThenInclude(p => p.Category)
                .GroupBy(od => od.Product.Category.Name)
                .Select(g => new { CategoryName = g.Key ?? "Khác", Revenue = g.Sum(od => od.Price * od.Quantity), Quantity = g.Sum(od => od.Quantity) })
                .OrderByDescending(x => x.Revenue).ToListAsync();

            var revenueByBrand = await _dataContext.OrderDetails
                .Join(completedOrdersInPeriod, od => od.OrderCode, o => o.Ordercode, (od, o) => od)
                .Include(od => od.Product).ThenInclude(p => p.Brand)
                .GroupBy(od => od.Product.Brand.Name)
                .Select(g => new { BrandName = g.Key ?? "Khác", Revenue = g.Sum(od => od.Price * od.Quantity), Quantity = g.Sum(od => od.Quantity) })
                .OrderByDescending(x => x.Revenue).ToListAsync();

            // --- 9. TOP 5 SẢN PHẨM BÁN CHẠY ---
            var topProducts = await _dataContext.OrderDetails
                .Join(completedOrdersInPeriod, od => od.OrderCode, o => o.Ordercode, (od, o) => od)
                .Include(od => od.Product)
                .GroupBy(od => new { od.ProductId, od.Product.Name, od.Product.Image })
                .Select(g => new { ProductId = g.Key.ProductId, ProductName = g.Key.Name, ProductImage = g.Key.Image, TotalSold = g.Sum(od => od.Quantity), TotalRevenue = g.Sum(od => od.Price * od.Quantity) })
                .OrderByDescending(x => x.TotalSold).Take(5).ToListAsync();

            // Gửi dữ liệu ra View
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TodayRevenue = todayRevenue;
            ViewBag.RevenuePending = revenuePending;
            ViewBag.TotalOrders = totalOrdersCount;
            ViewBag.StatusCounts = statusCounts;
            ViewBag.TotalProductsSold = totalProductsSold;
            ViewBag.TotalCustomers = await _dataContext.Orders.Select(o => o.UserName).Distinct().CountAsync();
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.RevenueByCategory = revenueByCategory;
            ViewBag.RevenueByBrand = revenueByBrand;
            ViewBag.TopProducts = topProducts;
            ViewBag.TopCustomers = topCustomers;
            ViewBag.LowStockProducts = lowStockProducts;
            
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View();
        }
    }
}

