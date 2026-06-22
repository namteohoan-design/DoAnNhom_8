using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DoAnNhom_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Staff)]
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PostController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _dataContext.Posts.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await Task.CompletedTask;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostModel post)
        {
            await Task.CompletedTask;
            if (ModelState.IsValid)
            {
                if (post.ImageUpload != null)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/posts");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }
                    string imageName = Guid.NewGuid().ToString() + "_" + post.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await post.ImageUpload.CopyToAsync(fs);
                    }
                    post.Image = imageName;
                }

                post.CreatedAt = DateTime.Now;
                _dataContext.Add(post);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Thêm bài viết thành công";
                return RedirectToAction("Index");
            }
            return View(post);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await _dataContext.Posts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PostModel post)
        {
            await Task.CompletedTask;
            if (id != post.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingPost = await _dataContext.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                if (existingPost == null) return NotFound();

                if (post.ImageUpload != null)
                {
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/posts");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }
                    string imageName = Guid.NewGuid().ToString() + "_" + post.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadDir, imageName);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await post.ImageUpload.CopyToAsync(fs);
                    }
                    
                    // Xóa ảnh cũ
                    if (!string.Equals(existingPost.Image, "noimage.jpg"))
                    {
                        string oldImagePath = Path.Combine(uploadDir, existingPost.Image);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    post.Image = imageName;
                }
                else
                {
                    post.Image = existingPost.Image;
                }

                post.CreatedAt = existingPost.CreatedAt;

                try
                {
                    _dataContext.Update(post);
                    await _dataContext.SaveChangesAsync();
                    TempData["success"] = "Cập nhật bài viết thành công";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(post.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var post = await _dataContext.Posts.FindAsync(id);
            if (post == null)
            {
                TempData["error"] = "Bài viết không tồn tại";
                return RedirectToAction("Index");
            }

            if (!string.Equals(post.Image, "noimage.jpg"))
            {
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "media/posts");
                string oldImagePath = Path.Combine(uploadDir, post.Image);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            _dataContext.Posts.Remove(post);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Xóa bài viết thành công";
            return RedirectToAction("Index");
        }

        private bool PostExists(int id)
        {
            return _dataContext.Posts.Any(e => e.Id == id);
        }
    }
}

