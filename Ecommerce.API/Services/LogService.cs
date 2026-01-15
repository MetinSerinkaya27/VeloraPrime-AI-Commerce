using Ecommerce.API.Models; // LogEntity modelin buradaysa
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.API.Services
{
    public class LogService : ILogService
    {
        private readonly IMongoCollection<LogEntity> _logs;

        public LogService(IConfiguration configuration)
        {
            // Bağlantı cümlesini appsettings.json'dan veya direkt buradan alabiliriz.
            // Hibrit yapı gereği, Sepet ile aynı veritabanını kullanabiliriz.
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("VeloraBasketDb"); // Sepet DB'si ile aynı yer
            
            // Logları "SystemLogs" adında ayrı bir koleksiyona (tabloya) atıyoruz
            _logs = database.GetCollection<LogEntity>("SystemLogs");
        }

        public async Task LogAsync(string level, string message, string userId = null)
        {
            var newLog = new LogEntity
            {
                Level = level,       // Örn: "Info", "Error", "Warning"
                Message = message,   // Örn: "Giriş yapıldı", "Hata oluştu"
                UserId = userId,     // Kim yaptı? (Null olabilir)
                CreatedAt = DateTime.UtcNow,
                IpAddress = "127.0.0.1" // İleride gerçek IP'yi alabiliriz
            };

            await _logs.InsertOneAsync(newLog);
        }
    }
}