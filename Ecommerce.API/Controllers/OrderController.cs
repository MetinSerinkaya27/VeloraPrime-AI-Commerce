using Microsoft.AspNetCore.Mvc;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Domain.Entities;
using Ecommerce.API.Services; // IBasketService burada
using Ecommerce.API.Models;   // CartViewModel burada
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBasketService _basketService; // <-- MongoDB Servisini buraya alıyoruz

        public OrderController(ApplicationDbContext context, IBasketService basketService)
        {
            _context = context;
            _basketService = basketService;
        }

        // 1. Ödeme Sayfası (Checkout Formu)
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            // Test için sabit ID kullanıyoruz (Login sistemi olunca burası User.Identity.Name olacak)
            string userId = "1"; 

            // Sepeti MONGO'dan Çek (Asenkron)
            var basket = await _basketService.GetBasketAsync(userId);

            // Sepet boşsa geri gönder
            if (basket == null || basket.CartItems.Count == 0)
            {
                TempData["Error"] = "Sepetiniz boş! Lütfen önce ürün ekleyin.";
                return RedirectToAction("Index", "Cart"); // CartController'a yönlendir
            }

            return View(new Order());
        }

        // 2. Siparişi Kaydet (POST)
        [HttpPost]
        
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            string userId = "1"; // Test ID

            // A. Sepeti tekrar MONGO'dan Çek (Veri güvenliği için)
            var basket = await _basketService.GetBasketAsync(userId);

            if (basket == null || basket.CartItems.Count == 0)
            {
                TempData["Error"] = "İşlem sırasında sepetiniz boşaldı.";
                return RedirectToAction("Index", "Product");
            }

            // B. Sipariş Başlık Bilgilerini Doldur
            order.OrderDate = DateTime.UtcNow;
            order.OrderNumber = "VLR-" + new Random().Next(100000, 999999);
            order.Status = OrderStatus.Approved;
            
            // CartViewModel içindeki GrandTotal'i alıyoruz
            order.TotalAmount = basket.GrandTotal; 

            // C. MongoDB'deki Sepeti -> PostgreSQL'deki OrderItem'a Çevir
            foreach (var item in basket.CartItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity
                };
                order.OrderItems.Add(orderItem);

                // D. Stok Düş (PostgreSQL Ürün Tablosundan)
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    if (product.StockQuantity >= item.Quantity)
                        product.StockQuantity -= item.Quantity;
                }
            }

            // E. Siparişi PostgreSQL'e Kaydet
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // F. Sepeti MONGO'dan Sil (Asenkron)
            await _basketService.DeleteBasketAsync(userId);

            // G. Teşekkür Sayfasına Git
            return RedirectToAction("Success", new { orderNumber = order.OrderNumber });
        }

        public IActionResult Success(string orderNumber)
        {
            ViewBag.OrderNumber = orderNumber;
            return View();
        }
    }
}