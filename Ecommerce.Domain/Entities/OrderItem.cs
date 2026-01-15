    namespace Ecommerce.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        
        // Hangi Siparişe ait?
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // Hangi Ürün?
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // O anki satış fiyatı ve adedi
        public string ProductName { get; set; } 
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}