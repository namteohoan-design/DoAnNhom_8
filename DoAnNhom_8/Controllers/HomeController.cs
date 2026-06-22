using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DoAnNhom_8.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _dataContext;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _dataContext = context;
        }

        public IActionResult Index()
        {
            List<CartItemModel> cartitems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var products = _dataContext.Products
                                         .OrderByDescending(p => p.Id)
                                         .Include(p => p.Category)
                                         .Include(p => p.Brand)
                                         .Where(p => p.IsDeleted == false && p.IsNew == true) // Chỉ lấy ra sản phẩm mới
                                         .Take(8) // Giới hạn số lượng sản phẩm lấy ra
                                         .ToList();

            // Lấy sản phẩm cho section Sản Phẩm Nổi Bật
            var watchProducts = _dataContext.Products
                                         .OrderByDescending(p => p.Id)
                                         .Include(p => p.Category)
                                         .Include(p => p.Brand)
                                         .Where(p => p.IsDeleted == false && p.IsFeatured == true) // Chỉ lấy ra sản phẩm nổi bật
                                         .Take(8)
                                         .ToList();

            var latestPosts = _dataContext.Posts.Where(p => p.IsActive).OrderByDescending(p => p.CreatedAt).Take(3).ToList();

            ViewBag.CartItemCount = GetCartItemCount();
            ViewBag.WatchProducts = watchProducts;
            ViewBag.LatestPosts = latestPosts;
            return View(products);
        }

        private int GetCartItemCount()
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            return cart.Sum(item => item.Quantity);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public IActionResult CheckQuantity(int id)
        {
            var product = _dataContext.Products.FirstOrDefault(p => p.Id == id);
            if (product != null && product.Quantity > 0)
            {
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}