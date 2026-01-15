using Ecommerce.API.Models;

namespace Ecommerce.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        
        // DEĞİŞTİ: Artık bool değil string dönüyor (Hata mesajını taşımak için)
        Task<string> RegisterAsync(RegisterRequest request);
    }
}