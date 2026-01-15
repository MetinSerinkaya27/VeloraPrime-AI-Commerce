using Microsoft.AspNetCore.Mvc;
using Ecommerce.API.Services; // IBasketService
using Ecommerce.API.Models;   // CartViewModel
using Ecommerce.Infrastructure.Persistence; // Veritabanı için gerekli
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers
{
    public class CartController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly ApplicationDbContext _context; // <-- YENİ: Veritabanı bağlantısı

        // Constructor'a context'i de ekliyoruz
        public CartController(IBasketService basketService, ApplicationDbContext context)
        {
            _basketService = basketService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var basket = await _basketService.GetBasketAsync("1"); 
            return View(basket ?? new CartViewModel());
        }

        // SEPETE EKLEME (GÜNCELLENDİ: Veriyi DB'den çeker) 🚀
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            string userId = "1"; // Test kullanıcısı

            // 1. Önce ürünün gerçek bilgilerini Veritabanından bul
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                TempData["Error"] = "Ürün bulunamadı!";
                return RedirectToAction("Index", "Home"); // Veya Product/Index
            }

            // 2. Mevcut sepeti Mongo'dan çek
            var basket = await _basketService.GetBasketAsync(userId) ?? new CartViewModel();

            // 3. Sepette bu ürün var mı kontrol et
            var existingItem = basket.CartItems.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                // Varsa adedini artır
                existingItem.Quantity += quantity;
            }
            else
            {
                // Yoksa yeni ekle (Bilgileri DB'den alıyoruz, garantili!)
                basket.CartItems.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price, // Güncel fiyat
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            // 4. Sepeti kaydet
            await _basketService.UpdateBasketAsync(userId, basket);

            TempData["Success"] = "Ürün sepete eklendi";
            
            // Sepet sayfasına gitmek yerine, geldiği yere dönsün istersen:
            // return Redirect(Request.Headers["Referer"].ToString());
            return RedirectToAction("Index"); // Sepete git
        }

        // Adet Azalt
        public async Task<IActionResult> Decrease(int productId)
        {
            string userId = "1";
            var basket = await _basketService.GetBasketAsync(userId);

            if (basket != null)
            {
                var item = basket.CartItems.FirstOrDefault(x => x.ProductId == productId);
                if (item != null)
                {
                    if (item.Quantity > 1) item.Quantity--;
                    else basket.CartItems.Remove(item);
                    
                    await _basketService.UpdateBasketAsync(userId, basket);
                }
            }
            return RedirectToAction("Index");
        }

        // Sil
        public async Task<IActionResult> Remove(int productId)
        {
            string userId = "1";
            var basket = await _basketService.GetBasketAsync(userId);

            if (basket != null)
            {
                var item = basket.CartItems.FirstOrDefault(x => x.ProductId == productId);
                if (item != null)
                {
                    basket.CartItems.Remove(item);
                    await _basketService.UpdateBasketAsync(userId, basket);
                }
            }
            return RedirectToAction("Index");
        }
        
        // Hatalı (0 ID'li) sepeti temizlemek için geçici metod
        public async Task<IActionResult> ClearBasket()
        {
            await _basketService.DeleteBasketAsync("1");
            return RedirectToAction("Index");
        }
    }
}