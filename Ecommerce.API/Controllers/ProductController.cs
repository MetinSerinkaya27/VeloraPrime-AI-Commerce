using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Domain.Entities;
using Ecommerce.API.Services;

namespace Ecommerce.API.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(ApplicationDbContext context, IAIService aiService, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _aiService = aiService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> SearchByImage(IFormFile upload)
        {
            Console.WriteLine(">>>>>> SEARCHBYIMAGE METODUNA GİRİLDİ! <<<<<<");

            if (upload == null || upload.Length == 0)
            {
                TempData["Error"] = "Lütfen bir resim seçin.";
                return RedirectToAction(nameof(Index));
            }

            // 1. Yapay Zekadan Vektör Al
            using var stream = upload.OpenReadStream();
            var queryVector = await _aiService.GetImageEmbeddingAsync(stream, upload.FileName);

            if (queryVector == null || queryVector.Length == 0)
            {
                TempData["Error"] = "AI servisi resmi analiz edemedi.";
                return RedirectToAction(nameof(Index));
            }

            // 2. Vektörü Olan Ürünleri Getir
            var allProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.ImageVector != null)
                .ToListAsync();

            // 3. Benzerlik Skorlarını Hesapla ve Sırala
            var scoredResults = allProducts.Select(p => new
            {
                Product = p,
                Score = CalculateSimilarity(queryVector, p.ImageVector!)
            })
            .OrderByDescending(x => x.Score)
            .ToList();

            // Terminale log bas (Debug için)
            foreach (var item in scoredResults)
            {
                Console.WriteLine($"---> Ürün: {item.Product.Name} | Skor: {item.Score:F4}");
            }

            // 4. Sadece %65 ve üzeri benzer olanları filtrele
            var finalResults = scoredResults
                .Where(x => x.Score > 0.65) 
                .Take(8)
                .Select(x => x.Product)
                .ToList();

            // Skorları arayüze göndermek için ViewBag'e atalım
            ViewBag.Scores = scoredResults.ToDictionary(x => x.Product.Id, x => x.Score);

            if (!finalResults.Any())
            {
                TempData["Error"] = "Aradığınız resme benzer bir ürün bulunamadı.";
                return View("Index", new List<Product>()); 
            }

            return View("Index", finalResults);
        }

        private double CalculateSimilarity(float[] vectorA, float[] vectorB)
        {
            if (vectorA.Length != vectorB.Length) return 0;
            double dotProduct = 0, magA = 0, magB = 0;
            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += (double)vectorA[i] * vectorB[i];
                magA += Math.Pow(vectorA[i], 2);
                magB += Math.Pow(vectorB[i], 2);
            }
            double denominator = Math.Sqrt(magA) * Math.Sqrt(magB);
            return denominator == 0 ? 0 : dotProduct / denominator;
        }

        public async Task<IActionResult> SyncVectors()
        {
            string webRoot = _webHostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var products = await _context.Products.Where(p => p.ImageVector == null).ToListAsync();
            using var httpClient = new HttpClient();
            int count = 0;

            foreach (var product in products)
            {
                if (string.IsNullOrEmpty(product.ImageUrl)) continue;
                try 
                {
                    if (product.ImageUrl.StartsWith("http"))
                    {
                        var bytes = await httpClient.GetByteArrayAsync(product.ImageUrl);
                        using var ms = new MemoryStream(bytes);
                        product.ImageVector = await _aiService.GetImageEmbeddingAsync(ms, "temp.png");
                    }
                    else
                    {
                        string fullPath = Path.Combine(webRoot, product.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(fullPath))
                        {
                            using var stream = System.IO.File.OpenRead(fullPath);
                            product.ImageVector = await _aiService.GetImageEmbeddingAsync(stream, Path.GetFileName(fullPath));
                        }
                    }
                    count++;
                }
                catch (Exception ex) { Console.WriteLine($"---> HATA ({product.Name}): {ex.Message}"); }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}