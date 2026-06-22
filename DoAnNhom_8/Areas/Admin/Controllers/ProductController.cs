using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Authorization;
using DoAnNhom_8.Data;


namespace DoAnNhom_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _dataContext.Products.OrderByDescending(p => p.Id).Include(p => p.Category).Include(p => p.Brand).Where(p => p.IsDeleted == false).ToListAsync());
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await Task.CompletedTask;
            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name");
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name");
            ViewBag.StockStatuses = new SelectList(Enum.GetValues(typeof(StockStatus)));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModel product)
        {
            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);
            if (ModelState.IsValid)
            {
                product.Slug = product.Name.Replace(" ", "-").Replace("/", "-");
                var slug = await _dataContext.Products.FirstOrDefaultAsync(p => p.Slug == product.Slug);
                if (slug != null)
                {
                    ModelState.AddModelError("", "Sản Phẩm đã có trong db ");
                    return View(product);
                }

                if (product.ImageUpload != null)
                {
                    string uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
                    string imageName = Guid.NewGuid().ToString() + "_" + product.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadsDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageUpload.CopyToAsync(fs);
                    }
                    product.Image = imageName;
                }
                if (product.AuxiliaryImages != null && product.AuxiliaryImages.Count > 0)
                {
                    string uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
                    int imgIndex = 0;
                    foreach (var file in product.AuxiliaryImages)
                    {
                        if (file != null && file.Length > 0)
                        {
                            string imageName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadsDir, imageName);
                            using (FileStream fs = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fs);
                            }
                            if (imgIndex == 0)
                            {
                                product.Image2 = imageName;
                            }
                            else if (imgIndex == 1)
                            {
                                product.Image3 = imageName;
                                break;
                            }
                            imgIndex++;
                        }
                    }
                }

                _dataContext.Add(product);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Thêm sản phẩm thành công";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["error"] = "Có một vài lỗi xảy ra. Vui lòng kiểm tra lại thông tin sản phẩm.";
                ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
                ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);
                ViewBag.StockStatuses = new SelectList(Enum.GetValues(typeof(StockStatus)));
                return View(product);
            }
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            ProductModel product = await _dataContext.Products.FindAsync(Id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);
            ViewBag.StockStatuses = new SelectList(Enum.GetValues(typeof(StockStatus)));

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, ProductModel product)
        {
            await Task.CompletedTask;
            ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
            ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);
            if (Id != product.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                product.Slug = product.Name.Replace(" ", "-").Replace("/", "-");
                var slug = await _dataContext.Products.FirstOrDefaultAsync(p => p.Slug == product.Slug && p.Id != product.Id);
                if (slug != null)
                {
                    ModelState.AddModelError("", "Sản Phẩm đã có trong db ");
                    return View(product);
                }
                // Lấy giá cũ từ database
                var oldProduct = await _dataContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == Id);
                if (oldProduct == null)
                {
                    return NotFound();
                }

                if (product.ImageUpload != null)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
                    string imageName = Guid.NewGuid().ToString() + "_" + product.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageUpload.CopyToAsync(fs);
                    }
                    product.Image = imageName;
                }
                else
                {
                    product.Image = oldProduct.Image;
                }
                
                // Khởi tạo mặc định với ảnh cũ
                product.Image2 = oldProduct.Image2;
                product.Image3 = oldProduct.Image3;

                if (product.AuxiliaryImages != null && product.AuxiliaryImages.Count > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/products");
                    int imgIndex = 0;
                    foreach (var file in product.AuxiliaryImages)
                    {
                        if (file != null && file.Length > 0)
                        {
                            string imageName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadDir, imageName);
                            using (FileStream fs = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fs);
                            }
                            if (imgIndex == 0)
                            {
                                product.Image2 = imageName;
                            }
                            else if (imgIndex == 1)
                            {
                                product.Image3 = imageName;
                                break;
                            }
                            imgIndex++;
                        }
                    }
                }

                // Kiểm tra nếu giá mới khác giá cũ, cập nhật giá cũ và giá mới
                if (product.Price != oldProduct.Price)
                {
                    product.OldPrice = oldProduct.Price; // Lưu giá cũ
                }
                else
                {
                    product.OldPrice = oldProduct.OldPrice; // Giữ nguyên giá cũ nếu giá mới không thay đổi
                }

                try
                {
                    _dataContext.Update(product);
                    await _dataContext.SaveChangesAsync();
                    TempData["success"] = "Cập nhật sản phẩm thành công";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                TempData["error"] = "Có một vài lỗi xảy ra. Vui lòng kiểm tra lại thông tin sản phẩm.";
                ViewBag.Categories = new SelectList(_dataContext.Categories.Where(c => !c.IsDeleted), "Id", "Name", product.CategoryId);
                ViewBag.Brands = new SelectList(_dataContext.Brands.Where(b => !b.IsDeleted), "Id", "Name", product.BrandId);
                ViewBag.StockStatuses = new SelectList(Enum.GetValues(typeof(StockStatus)));
                return View(product);
            }
        }

        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int Id)
        {
            ProductModel product = await _dataContext.Products.FindAsync(Id);
            if (product != null)
            {
                product.IsDeleted = true;
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Đã xóa sản phẩm thành công";
                return RedirectToAction("Index");
            }
            else
            {
                return NotFound();
            }
        }

        private bool ProductExists(int id)
        {
            return _dataContext.Products.Any(e => e.Id == id);
        }
    }
}

