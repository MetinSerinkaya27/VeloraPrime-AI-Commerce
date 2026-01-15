using Ecommerce.Domain.Entities;

namespace Ecommerce.API.Models
{
    public class ProductViewModel
    {
        // Ürün Bilgileri
        public Product Product { get; set; }

        // Dropdown için Kategori Listesi (ViewBag yerine bunu kullanacağız)
        public List<Category> CategoryList { get; set; }
    }
}