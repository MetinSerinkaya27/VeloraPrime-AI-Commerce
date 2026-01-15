using Microsoft.AspNetCore.Mvc;
using Ecommerce.API.Services; // AuthService ve LogService
using Ecommerce.API.Models;   // DTO'lar

namespace Ecommerce.API.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogService _logService; // Mongo Loglama

        public AuthController(IAuthService authService, ILogService logService)
        {
            _authService = authService;
            _logService = logService;
        }

        // --- KAYIT OL (REGISTER) ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
[HttpPost]
public async Task<IActionResult> Register(RegisterRequest request)
{
    // Node.js'e gönder ve cevabı bekle (errorMessage null ise başarıldır)
    string errorMessage = await _authService.RegisterAsync(request);

    if (errorMessage == null) // Hata yoksa (null döndüyse)
    {
        await _logService.LogAsync("Info", $"Yeni üye kaydoldu: {request.Username}");
        TempData["Success"] = "Kayıt başarılı! Şimdi giriş yapabilirsin.";
        return RedirectToAction("Login");
    }

    // HATA VARSA: Node.js'ten gelen mesajı ekrana bas
    ViewBag.Error = $"HATA: {errorMessage}"; 
    return View(request);
}
        // --- GİRİŞ YAP (LOGIN) ---
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            // 1. Node.js'e sor: Bu adam bizden mi?
            var response = await _authService.LoginAsync(request);

            if (response != null && !string.IsNullOrEmpty(response.Token))
            {
                // 2. GİRİŞ BAŞARILI!
                // Token'ı ve bilgileri Session'a (Çerez gibi) atıyoruz.
                HttpContext.Session.SetString("JWToken", response.Token);
                HttpContext.Session.SetString("Username", response.User.Username);
                HttpContext.Session.SetString("UserId", response.User.Id);

                await _logService.LogAsync("Info", "Kullanıcı giriş yaptı.", response.User.Id);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email veya şifre hatalı!";
            return View(request);
        }

        // --- ÇIKIŞ YAP (LOGOUT) ---
        public IActionResult Logout()
        {
            // Session'ı temizle
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}