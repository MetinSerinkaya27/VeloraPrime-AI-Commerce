using Microsoft.AspNetCore.Mvc;
using Ecommerce.Infrastructure.Persistence; 


namespace Ecommerce.API.ViewComponents
{
    public class CategoryMenu : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CategoryMenu(ApplicationDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Veritabanındaki tüm kategorileri çekip View'e gönder
            var categories = _context.Categories.ToList();
            return View(categories);
        }
    }
}