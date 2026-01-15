namespace Ecommerce.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; } // Kategori resmi (isteğe bağlı)

        // --- YENİ EKLENEN: ÜRÜNLER LİSTESİ ---
        // Bir kategoride birden fazla ürün olabilir
        public List<Product> Products { get; set; }
    }
}