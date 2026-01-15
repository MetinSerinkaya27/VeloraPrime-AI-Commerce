using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Persistence;

namespace Ecommerce.API.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

  // Parametre olarak categoryId alıyoruz (nullable int?)
    public IActionResult Index(int? categoryId)
    {
        // 1. EĞER HİÇ KATEGORİ YOKSA DEMO VERİLERİ YÜKLE (Burası aynı kalıyor)
        if (!_context.Categories.Any())
        {
            // ... (senin kodundaki seed data kısmı buraya gelecek) ...
            // (Burayı kısaltıyorum, senin yazdığın seed kodları aynen kalsın)
            var teknoloji = new Category { Name = "Teknoloji", ImageUrl = "tech.jpg" };
            var moda = new Category { Name = "Moda", ImageUrl = "fashion.jpg" };
            _context.Categories.AddRange(teknoloji, moda);
            _context.SaveChanges();

            var demoProducts = new List<Product>
            {
                new Product { Name = "Velora X-Watch Pro", Price = 14500, StockQuantity = 100, Description = "Titanyum kasa.", ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?q=80&w=1999&auto=format&fit=crop", Category = teknoloji },
                new Product { Name = "Sony Noise Cancelling", Price = 8999, StockQuantity = 50, Description = "Gürültü engelleyici.", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?q=80&w=2070&auto=format&fit=crop", Category = teknoloji },
                new Product { Name = "Nike Air Jordan", Price = 6499, StockQuantity = 20, Description = "Retro ayakkabı.", ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?q=80&w=2070&auto=format&fit=crop", Category = moda },
                new Product { Name = "Fujifilm X-T5", Price = 42000, StockQuantity = 5, Description = "Profesyonel kamera.", ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?q=80&w=2000&auto=format&fit=crop", Category = teknoloji }
            };
            _context.Products.AddRange(demoProducts);
            _context.SaveChanges();
        }

        // --- İŞTE FİLTRELEME MANTIĞI BURADA ---
        
        // 1. Sorguyu başlat (Henüz çalıştırma)
        var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

        // 2. Eğer bir kategori seçildiyse (Linkten categoryId geldiyse)
        if (categoryId.HasValue)
        {
            // Sadece o kategoriye ait ürünleri filtrele
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        // 3. Sorguyu veritabanına gönder ve listeyi al
        var products = productsQuery.ToList();

        return View(products);
    }

    public IActionResult Detail(int id)
    {
        var product = _context.Products
                              .Include(p => p.Category) // Detay sayfasında kategori adı görünsün diye
                              .FirstOrDefault(p => p.Id == id);

        if (product == null) return RedirectToAction("Index");
        return View(product);
    }
}