using Microsoft.AspNetCore.Mvc;
using Ecommerce.Infrastructure.Persistence; // Veritabanı
using Ecommerce.Domain.Entities;
using Ecommerce.API.Services; // Log servisi için
using Microsoft.EntityFrameworkCore; // Include için gerekli

namespace Ecommerce.API.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogService _logService; // Mongo Log Servisi

        public AccountController(ApplicationDbContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        // 1. SİPARİŞLERİM SAYFASI
        public async Task<IActionResult> Orders()
        {
            string userId = "1"; // Test Kullanıcısı (İleride Identity'den gelecek)

            // Postgres'ten siparişleri tarihe göre tersten (yeniden eskiye) çek
            var orders = await _context.Orders
                                       .Where(x => x.UserId == userId) // userId kontrolü eklemediysen hata verebilir, Entity'de yoksa kaldır.
                                       // Eğer Order Entity'sinde UserId yoksa, şimdilik hepsini getir:
                                       // .OrderByDescending(x => x.OrderDate)
                                       .ToListAsync();

            // Mongo'ya Log At
            await _logService.LogAsync("Info", "Kullanıcı sipariş geçmişini görüntüledi.", userId);

            return View(orders);
        }

        // 2. SİPARİŞ DETAY SAYFASI
        public async Task<IActionResult> OrderDetails(int id)
        {
            string userId = "1";

            // İlişkili verilerle (OrderItems) beraber çek
            var order = await _context.Orders
                                      .Include(o => o.OrderItems)
                                      .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
            {
                await _logService.LogAsync("Warning", $"Bulunamayan sipariş detayı istendi. ID: {id}", userId);
                return RedirectToAction("Orders");
            }

            await _logService.LogAsync("Info", $"Sipariş detayı görüntülendi: {order.OrderNumber}", userId);

            return View(order);
        }
    }
}