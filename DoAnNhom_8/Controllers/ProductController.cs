using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using DoAnNhom_8.Models.ViewModels;

namespace DoAnNhom_8.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        private readonly ApplicationDbContext _dataContext;

        public ProductController(ILogger<ProductController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _dataContext = context;
        }

        // Action to display product list with optional category filter
        [Route("san-pham")]
        public IActionResult Index(int? page, string type = null, string sortBy = "newest", int? categoryId = null, int? brandId = null)
        {
            // Retrieve cart items if needed
            List<CartItemModel> cartitems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            int pageNumber = page ?? 1;
            int pageSize = 12;

            var query = _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => !p.IsDeleted);

            // Filter by product type
            if (type == "moi" || type == "new")
            {
                query = query.Where(p => p.IsNew);
                ViewData["PageTitle"] = "Hàng Mới Về";
                ViewData["PageDescription"] = "Giày đá bóng, áo đấu và bóng mới nhất từ Nike, Adidas, Puma";
                ViewData["ProductType"] = "moi";
            }
            else if (type == "cu" || type == "old")
            {
                query = query.Where(p => p.IsClearance);
                ViewData["PageTitle"] = "Thanh Lý Bóng Đá";
                ViewData["PageDescription"] = "Đồ bóng đá giảm giá — giày, áo đấu, bóng và phụ kiện sân cỏ";
                ViewData["ProductType"] = "cu";
            }
            else
            {
                ViewData["PageTitle"] = "Tất cả sản phẩm";
                ViewData["PageDescription"] = "Khám phá bộ sưu tập đồ bóng đá chính hãng";
                ViewData["ProductType"] = null;
            }

            // Category filter
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
                // Set page title/description for selected category
                var selectedCategory = _dataContext.Categories.FirstOrDefault(c => c.Id == categoryId.Value);
                if (selectedCategory != null)
                {
                    ViewData["PageTitle"] = selectedCategory.Name;
                    ViewData["PageDescription"] = $"Sản phẩm thuộc danh mục {selectedCategory.Name}";
                }
            }

            // Brand filter
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
                var selectedBrand = _dataContext.Brands.FirstOrDefault(b => b.Id == brandId.Value);
                if (selectedBrand != null)
                {
                    ViewData["PageTitle"] = $"Thương hiệu {selectedBrand.Name}";
                    ViewData["PageDescription"] = $"Các sản phẩm của thương hiệu {selectedBrand.Name}";
                }
            }

            // Sorting (Applied after all Where filters)
            switch (sortBy?.ToLower())
            {
                case "price-asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "price-desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "name-asc":
                    query = query.OrderBy(p => p.Name);
                    break;
                case "name-desc":
                    query = query.OrderByDescending(p => p.Name);
                    break;
                case "newest":
                default:
                    query = query.OrderByDescending(p => p.Id);
                    break;
            }

            // Populate category & brand navigation
            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name");
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name");

            var products = query.ToPagedList(pageNumber, pageSize);

            // Preserve current sort for UI
            ViewData["CurrentSort"] = sortBy;

            return View("Index", products);
        }

        // Shortcut routes for new and clearance product pages
        [Route("hang-moi-bong-da")]
        public IActionResult HangMoiBongDa(int? page, string sortBy = "newest", int? categoryId = null, int? brandId = null)
        {
            return Index(page, "moi", sortBy, categoryId, brandId);
        }

        [Route("thanh-ly-bong-da")]
        public IActionResult ThanhLyBongDa(int? page, string sortBy = "newest", int? categoryId = null, int? brandId = null)
        {
            return Index(page, "cu", sortBy, categoryId, brandId);
        }

        // Product details view
        public IActionResult Details(string slug)
        {
            if (string.IsNullOrEmpty(slug))
            {
                _logger.LogWarning("Product Details: Slug is null or empty");
                return BadRequest();
            }

            _logger.LogInformation($"Product Details: Looking for product with slug: {slug}");
            ProductModel product = null;

            if (slug.StartsWith("product-"))
            {
                var idPart = slug.Replace("product-", "");
                if (int.TryParse(idPart, out int productId))
                {
                    product = _dataContext.Products
                        .Include(p => p.Category)
                        .Include(p => p.Brand)
                        .FirstOrDefault(p => p.Id == productId && !p.IsDeleted);
                }
            }
            else
            {
                product = _dataContext.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .FirstOrDefault(p => p.Slug != null && p.Slug.ToLower() == slug.ToLower() && !p.IsDeleted);

                if (product == null)
                {
                    product = _dataContext.Products
                        .Include(p => p.Category)
                        .Include(p => p.Brand)
                        .FirstOrDefault(p => p.Slug == slug && !p.IsDeleted);
                }
            }

            if (product == null)
            {
                _logger.LogWarning($"Product Details: Product not found with slug: {slug}");
                return NotFound();
            }

            _logger.LogInformation($"Product Details: Found product: {product.Name} (ID: {product.Id})");
            return View(product);
        }

        // Search functionality
        [HttpPost]
        public IActionResult Search(string searchTerm, int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 3;
            var results = _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => !p.IsDeleted && (p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm)))
                .ToPagedList(pageNumber, pageSize);

            return View("SearchResult", results);
        }

        // Autocomplete endpoint for search boxes
        [HttpGet]
        public IActionResult Autocomplete(string term)
        {
            var results = _dataContext.Products
                .Where(p => !p.IsDeleted && p.Name.Contains(term))
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    slug = !string.IsNullOrEmpty(p.Slug) ? p.Slug : "product-" + p.Id,
                    image = p.Image ?? "default.jpg",
                    price = p.Price
                })
                .Take(10)
                .ToList();

            return Json(results);
        }

        // Helper to check stock quantity via AJAX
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

        // Retrieve slug by product ID (used by client scripts)
        [HttpGet]
        public IActionResult GetSlugById(int id)
        {
            var product = _dataContext.Products
                .Where(p => p.Id == id && !p.IsDeleted)
                .Select(p => new { slug = p.Slug ?? string.Empty })
                .FirstOrDefault();

            if (product != null && !string.IsNullOrEmpty(product.slug))
            {
                return Json(new { slug = product.slug });
            }
            return Json(new { slug = string.Empty });
        }

        // GET: Product/Create
        [HttpGet]
        [Route("san-pham/them")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name");
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name");
            var model = new ProductEditViewModel();
            return View(model);
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("san-pham/them")]
        public async Task<IActionResult> Create(ProductEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", vm.CategoryId);
                ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", vm.BrandId);
                return View(vm);
            }

            var product = new ProductModel
            {
                Name = vm.Name,
                Slug = vm.Name.Replace(" ", "-").ToLower(),
                Description = vm.Description,
                Price = vm.Price,
                OldPrice = vm.OldPrice,
                Quantity = vm.Quantity,
                Size = vm.Size,
                StockStatus = vm.StockStatus,
                CategoryId = vm.CategoryId,
                BrandId = vm.BrandId,
                IsFeatured = vm.IsFeatured,
                IsNew = vm.IsNew,
                IsClearance = vm.IsClearance,
                Image = "noimage.jpg",
                Image2 = "noimage.jpg",
                Image3 = "noimage.jpg",
                VideoUrl = vm.VideoUrl
            };

            if (vm.ImageUpload != null && vm.ImageUpload.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(vm.ImageUpload.FileName);
                var filePath = System.IO.Path.Combine("wwwroot/media/products", fileName);
                using var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
                await vm.ImageUpload.CopyToAsync(stream);
                product.Image = fileName;
            }

            if (vm.AuxiliaryImages != null && vm.AuxiliaryImages.Count > 0)
            {
                int imgIndex = 0;
                foreach (var file in vm.AuxiliaryImages)
                {
                    if (file != null && file.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(file.FileName);
                        var filePath = System.IO.Path.Combine("wwwroot/media/products", fileName);
                        using var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
                        await file.CopyToAsync(stream);
                        if (imgIndex == 0)
                        {
                            product.Image2 = fileName;
                        }
                        else if (imgIndex == 1)
                        {
                            product.Image3 = fileName;
                            break;
                        }
                        imgIndex++;
                    }
                }
            }

            _dataContext.Products.Add(product);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Thêm sản phẩm thành công!";
            return RedirectToAction("Details", new { slug = product.Slug });
        }

        // GET: Product/Edit/5
        [HttpGet]
        [Route("san-pham/chinh-sua/{id}")]
        public IActionResult Edit(int id)
        {
            var product = _dataContext.Products.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            if (product == null)
                return NotFound();

            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);

            var model = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                Quantity = product.Quantity,
                Size = product.Size,
                StockStatus = product.StockStatus,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                IsFeatured = product.IsFeatured,
                IsNew = product.IsNew,
                IsClearance = product.IsClearance,
                ExistingImage = product.Image,
                ExistingImage2 = product.Image2,
                ExistingImage3 = product.Image3,
                VideoUrl = product.VideoUrl
            };
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("san-pham/chinh-sua/{id}")]
        public async Task<IActionResult> Edit(int id, ProductEditViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            var product = await _dataContext.Products.FindAsync(id);
            if (product == null || product.IsDeleted)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", vm.CategoryId);
                ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", vm.BrandId);
                return View(vm);
            }

            // Update fields
            product.Name = vm.Name;
            product.Slug = vm.Name.Replace(" ", "-").ToLower();
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.OldPrice = vm.OldPrice;
            product.Quantity = vm.Quantity;
            product.Size = vm.Size;
            product.StockStatus = vm.StockStatus;
            product.CategoryId = vm.CategoryId;
            product.BrandId = vm.BrandId;
            product.IsFeatured = vm.IsFeatured;
            product.IsNew = vm.IsNew;
            product.IsClearance = vm.IsClearance;
            product.VideoUrl = vm.VideoUrl;

            // Handle image upload if provided
            if (vm.ImageUpload != null && vm.ImageUpload.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(vm.ImageUpload.FileName);
                var filePath = System.IO.Path.Combine("wwwroot/media/products", fileName);
                using var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
                await vm.ImageUpload.CopyToAsync(stream);
                product.Image = fileName;
            }

            if (vm.AuxiliaryImages != null && vm.AuxiliaryImages.Count > 0)
            {
                int imgIndex = 0;
                foreach (var file in vm.AuxiliaryImages)
                {
                    if (file != null && file.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(file.FileName);
                        var filePath = System.IO.Path.Combine("wwwroot/media/products", fileName);
                        using var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
                        await file.CopyToAsync(stream);
                        if (imgIndex == 0)
                        {
                            product.Image2 = fileName;
                        }
                        else if (imgIndex == 1)
                        {
                            product.Image3 = fileName;
                            break;
                        }
                        imgIndex++;
                    }
                }
            }

            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Cập nhật sản phẩm thành công!";
            return RedirectToAction("Details", new { slug = product.Slug });
        }
       
    }
}

