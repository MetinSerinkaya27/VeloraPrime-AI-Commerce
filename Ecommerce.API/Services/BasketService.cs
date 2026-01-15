using Ecommerce.API.Models;
using MongoDB.Driver;

namespace Ecommerce.API.Services
{
    public class BasketService : IBasketService
    {
        private readonly IMongoCollection<BasketEntity> _basketCollection;

        public BasketService()
        {
            // Windows'a kurduğun MongoDB adresi
            var connectionString = "mongodb://localhost:27017";
            var databaseName = "VeloraBasketDb";
            var collectionName = "Baskets";

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _basketCollection = database.GetCollection<BasketEntity>(collectionName);
        }

        public async Task<CartViewModel?> GetBasketAsync(string userId)
        {
            var entity = await _basketCollection.Find(x => x.UserId == userId).FirstOrDefaultAsync();
            return entity?.Basket;
        }

        public async Task UpdateBasketAsync(string userId, CartViewModel basket)
        {
            var entity = new BasketEntity { UserId = userId, Basket = basket };
            
            // Varsa üzerine yaz, yoksa oluştur
            await _basketCollection.ReplaceOneAsync(
                x => x.UserId == userId, 
                entity, 
                new ReplaceOptions { IsUpsert = true });
        }

        public async Task DeleteBasketAsync(string userId)
        {
            await _basketCollection.DeleteOneAsync(x => x.UserId == userId);
        }
    }

    // MongoDB Veri Kutusu
    public class BasketEntity
    {
        [MongoDB.Bson.Serialization.Attributes.BsonId]
        public string UserId { get; set; }
        public CartViewModel Basket { get; set; }
    }
}