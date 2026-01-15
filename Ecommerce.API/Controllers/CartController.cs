using Microsoft.AspNetCore.Mvc;
using Ecommerce.API.Models;
using Ecommerce.API.Services;
using Ecommerce.Infrastructure.Persistence;

namespace Ecommerce.API.Controllers
{
    public class CartController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly ApplicationDbContext _context;

        public CartController(IBasketService basketService, ApplicationDbContext context)
        {
            _basketService = basketService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var basket = await _basketService.GetBasketAsync(userId) ?? new CartViewModel();
            return View(basket);
        }

        public async Task<IActionResult> AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return RedirectToAction("Index", "Home");

            var userId = GetUserId();
            var basket = await _basketService.GetBasketAsync(userId) ?? new CartViewModel();

            var existingItem = basket.CartItems.FirstOrDefault(x => x.ProductId == id);
            if (existingItem != null) existingItem.Quantity++;
            else basket.CartItems.Add(new CartItem { ProductId = product.Id, ProductName = product.Name, Price = product.Price, ImageUrl = product.ImageUrl, Quantity = 1 });

            await _basketService.UpdateBasketAsync(userId, basket);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var userId = GetUserId();
            var basket = await _basketService.GetBasketAsync(userId);
            if (basket != null)
            {
                var item = basket.CartItems.FirstOrDefault(x => x.ProductId == id);
                if (item != null)
                {
                    basket.CartItems.Remove(item);
                    await _basketService.UpdateBasketAsync(userId, basket);
                }
            }
            return RedirectToAction("Index");
        }

        // Çerez ile Kullanıcı Takibi
        private string GetUserId()
        {
            if (Request.Cookies.TryGetValue("VeloraBasketId", out string userId)) return userId;
            userId = Guid.NewGuid().ToString();
            Response.Cookies.Append("VeloraBasketId", userId, new CookieOptions { Expires = DateTime.Now.AddDays(7) });
            return userId;
        }
    }
}