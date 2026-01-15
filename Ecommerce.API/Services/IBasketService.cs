using Ecommerce.API.Models;

namespace Ecommerce.API.Services
{
    public interface IBasketService
    {
        Task<CartViewModel?> GetBasketAsync(string userId);
        Task UpdateBasketAsync(string userId, CartViewModel basket);
        Task DeleteBasketAsync(string userId);
    }
}