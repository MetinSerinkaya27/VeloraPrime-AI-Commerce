using Microsoft.AspNetCore.Mvc;
using Ecommerce.API.Services;

namespace Ecommerce.API.Controllers
{
    public class AIController : Controller
    {
        private readonly IAIService _aiService;
        public AIController(IAIService aiService) => _aiService = aiService;

        public IActionResult Index() => View();

       [HttpPost]
public async Task<IActionResult> Test(string text)
{
    var vector = await _aiService.GetEmbeddingAsync(text);
    ViewBag.Vector = vector;
    ViewBag.Text = text;
    return View("Index");
}

[HttpPost]
public async Task<IActionResult> TestImage(IFormFile imageFile)
{
    if (imageFile != null)
    {
        using var stream = imageFile.OpenReadStream();
        var vector = await _aiService.GetImageEmbeddingAsync(stream, imageFile.FileName);
        ViewBag.Vector = vector;
        ViewBag.Text = "Resim: " + imageFile.FileName;
    }
    return View("Index");
}
    }
}