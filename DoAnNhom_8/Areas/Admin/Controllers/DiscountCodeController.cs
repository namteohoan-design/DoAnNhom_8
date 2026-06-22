using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace DoAnNhom_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DiscountCodeController : Controller
    {
        private readonly ApplicationDbContext _dataContext;

        public DiscountCodeController(ApplicationDbContext context)
        {
            _dataContext = context;
        }

        public async Task<IActionResult> Index()
        {
            var discountCodes = await _dataContext.DiscountCodes.OrderByDescending(d => d.Id).ToListAsync();
            return View(discountCodes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DiscountCodeModel model)
        {
            if (ModelState.IsValid)
            {
                var existing = await _dataContext.DiscountCodes.FirstOrDefaultAsync(d => d.Code == model.Code);
                if (existing != null)
                {
                    ModelState.AddModelError("", "Mã giảm giá đã tồn tại.");
                    return View(model);
                }

                _dataContext.Add(model);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Thêm mã giảm giá thành công";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Có lỗi xảy ra khi thêm mã";
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _dataContext.DiscountCodes.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DiscountCodeModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var existing = await _dataContext.DiscountCodes.FirstOrDefaultAsync(d => d.Code == model.Code && d.Id != model.Id);
                if (existing != null)
                {
                    ModelState.AddModelError("", "Mã giảm giá đã tồn tại.");
                    return View(model);
                }

                _dataContext.Update(model);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Cập nhật mã giảm giá thành công";
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _dataContext.DiscountCodes.FindAsync(id);
            if (model != null)
            {
                _dataContext.DiscountCodes.Remove(model);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Xóa mã giảm giá thành công";
            }
            return RedirectToAction("Index");
        }
    }
}
