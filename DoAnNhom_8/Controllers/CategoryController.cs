using DoAnNhom_8.Data;
using DoAnNhom_8.Models;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom_8.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _dataContext;
        public CategoryController(ApplicationDbContext context) 
        {
            _dataContext = context;
        }
      
        public IActionResult Index(string Slug = "")
        {
            if (string.IsNullOrEmpty(Slug))
            {
                return RedirectToAction("Index", "Shop");
            }
            return RedirectToAction("Index", "Shop", new { category = Slug });
        }
    }
}
