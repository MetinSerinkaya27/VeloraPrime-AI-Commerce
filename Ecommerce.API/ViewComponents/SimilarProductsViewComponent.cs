using Microsoft.AspNetCore.Mvc;
using Ecommerce.Domain.Entities;

namespace Ecommerce.API.ViewComponents
{
    public class SimilarProductsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Şimdilik veritabanı olmadığı için elle karışık ürünler oluşturuyoruz.
            // Burası "Genel Mağaza" konseptine uygun.
            var similarProducts = new List<Product>
            {
                new Product { Id = 101, Name = "Dyson V15 Süpürge", Price = 22000, ImageUrl = "https://images.unsplash.com/photo-1558317374-a3594743e9c7?q=80&w=2070&auto=format&fit=crop", Description = "Lazerli toz tespiti." },
                new Product { Id = 102, Name = "Bosch Matkap Seti", Price = 3500, ImageUrl = "https://images.unsplash.com/photo-1504148455328-c376907d081c?q=80&w=2000&auto=format&fit=crop", Description = "Profesyonel tadilat seti." },
                new Product { Id = 103, Name = "Stanley Termos 1.5L", Price = 1800, ImageUrl = "https://images.unsplash.com/photo-1621255745235-5154d8825227?q=80&w=2000&auto=format&fit=crop", Description = "24 saat sıcak/soğuk." },
                new Product { Id = 104, Name = "Logitech MX Master 3", Price = 4200, ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?q=80&w=2000&auto=format&fit=crop", Description = "Yazılımcılar için efsane mouse." }
            };

            return View(similarProducts);
        }
    }
}