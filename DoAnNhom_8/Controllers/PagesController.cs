using Microsoft.AspNetCore.Mvc;
using DoAnNhom_8.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace DoAnNhom_8.Controllers
{
    public class PagesController : Controller
    {
        private readonly ApplicationDbContext _dataContext;

        public PagesController(ApplicationDbContext context)
        {
            _dataContext = context;
        }

        public IActionResult About()
        {
            return View();
        }

        public async Task<IActionResult> Blog()
        {
            var posts = await _dataContext.Posts.Where(p => p.IsActive).OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(posts);
        }

        [Route("blog/{id}")]
        public async Task<IActionResult> BlogDetail(int id)
        {
            var post = await _dataContext.Posts.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Holiday()
        {
            return View();
        }
    }
}

