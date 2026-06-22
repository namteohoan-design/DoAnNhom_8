using DoAnNhom_8.Data;
using DoAnNhom_8.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnNhom_8.Repository.Components
{
    public class BrandsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _dataContext;
        public BrandsViewComponent(ApplicationDbContext context)
        {
            _dataContext = context;
        }

        public async Task<IViewComponentResult> InvokeAsync() => View(await _dataContext.Brands.Where(c => !c.IsDeleted).ToListAsync());

    }
}
