using System.Threading.Tasks;

namespace Ecommerce.API.Services
{
    public interface ILogService
    {
        // Log atarken seviye (Info/Error), mesaj ve varsa kullanıcı ID'si alacağız
        Task LogAsync(string level, string message, string userId = null);
    }
}