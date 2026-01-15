namespace Ecommerce.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }

        // --- YAPAY ZEKA ALANI (Şimdilik dursun) ---
        public float[]? ImageVector { get; set; }
        public double? SentimentScore { get; set; }

        // --- YENİ EKLENEN: KATEGORİ İLİŞKİSİ ---
        public int CategoryId { get; set; } // Hangi kategoriye ait?
        public Category Category { get; set; } // İlişki köprüsü
    }
}   