using Ecommerce.API.Models;
using System.Text.Json;
using System.Text;

namespace Ecommerce.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _nodeApiUrl = "http://localhost:4000/api";

        // JSON AYARLARI: Harfleri küçült (Username -> username)
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // <--- İŞTE SİHİRLİ DEĞNEK BU!
            PropertyNameCaseInsensitive = true
        };

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // --- GİRİŞ YAP ---
        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                // Ayarları buraya ekledik (_jsonOptions)
                var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_nodeApiUrl}/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<AuthResponse>(responseString, _jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Login Hatası: " + ex.Message);
            }
            return null;
        }

        // --- KAYIT OL ---
        public async Task<string> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Ayarları buraya da ekledik (_jsonOptions)
                var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_nodeApiUrl}/register", content);

                if (response.IsSuccessStatusCode)
                {
                    return null; // Başarılı
                }

                // HATA VARSA OKU
                var errorJson = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(errorJson))
                {
                    string mainMessage = "Bilinmeyen hata";
                    string detailError = "";

                    if (doc.RootElement.TryGetProperty("message", out var msgElement))
                        mainMessage = msgElement.GetString();

                    if (doc.RootElement.TryGetProperty("error", out var errElement))
                        detailError = errElement.GetString();

                    return !string.IsNullOrEmpty(detailError) ? $"{mainMessage} -> {detailError}" : mainMessage;
                }
            }
            catch (Exception ex)
            {
                return $"Sistem Hatası: {ex.Message}";
            }
        }
    }
}