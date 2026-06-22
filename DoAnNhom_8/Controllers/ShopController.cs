using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace DoAnNhom_8.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        private readonly ILogger<ShopController> _logger;

        public ShopController(ApplicationDbContext context, ILogger<ShopController> logger)
        {
            _dataContext = context;
            _logger = logger;
        }

        [Route("shop")]
        [Route("shop.html")]
        public IActionResult Index(int? page, string category = null, string brand = null, string sortBy = "newest")
        {
            int pageNumber = page ?? 1;
            int pageSize = 12;

            var query = _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => !p.IsDeleted); // ✅ ĐÚNG cho bool

            // Filter theo danh mục
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category.Slug == category);
            }

            // Filter theo thương hiệu
            if (!string.IsNullOrEmpty(brand))
            {
                query = query.Where(p => p.Brand.Slug == brand);
            }

            // Sắp xếp
            switch (sortBy.ToLower())
            {
                case "price-asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "price-desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "name":
                    query = query.OrderBy(p => p.Name);
                    break;
                case "newest":
                default:
                    query = query.OrderByDescending(p => p.Id);
                    break;
            }

            var products = query.ToPagedList(pageNumber, pageSize);

            // 2. Fetch categories and brands (excluding soft-deleted)
            var allCategories = _dataContext.Categories.Where(c => !c.IsDeleted).ToList();
            var allBrands = _dataContext.Brands.Where(b => !b.IsDeleted).ToList();
            ViewBag.Brands = allBrands
                .OrderBy(b => b.Name)
                .ToList();

            ViewBag.Categories = allCategories
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.CurrentCategory = category;
            ViewBag.CurrentBrand = brand;
            ViewBag.CurrentSort = sortBy;

            return View(products);
        }
    }
}
