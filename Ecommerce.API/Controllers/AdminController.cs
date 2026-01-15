using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Domain.Entities;
using Ecommerce.API.Models; // ViewModel'i kullanmak için şart

namespace Ecommerce.API.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME (Index)
        public IActionResult Index()
        {
            var products = _context.Products
                                   .Include(p => p.Category) // Kategoriyi dahil et
                                   .OrderByDescending(p => p.Id)
                                   .ToList();
            return View(products);
        }

        // 2. EKLEME SAYFASI (GET)
        [HttpGet]
        public IActionResult Create()
        {
            var model = new ProductViewModel
            {
                Product = new Product(),
                CategoryList = _context.Categories.ToList() // Kategorileri doldur
            };
            return View(model);
        }

        // 3. EKLEME İŞLEMİ (POST)
        [HttpPost]
        public IActionResult Create(ProductViewModel model)
        {
            // Gelen modelin içindeki Product'ı alıp kaydediyoruz
            // Not: Validasyon (ModelState) şimdilik basit tutuldu
            
            _context.Products.Add(model.Product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // 4. SİLME İŞLEMİ
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // 5. DÜZENLEME SAYFASI (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return RedirectToAction("Index");

            var model = new ProductViewModel
            {
                Product = product, // Mevcut ürünü koy
                CategoryList = _context.Categories.ToList() // Kategorileri yine doldur
            };
            return View(model);
        }

        // 6. DÜZENLEME İŞLEMİ (POST)
        [HttpPost]
        public IActionResult Edit(ProductViewModel model)
        {
            _context.Products.Update(model.Product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}