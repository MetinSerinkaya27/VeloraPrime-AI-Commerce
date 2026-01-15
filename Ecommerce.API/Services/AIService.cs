using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;

namespace Ecommerce.API.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;

        public AIService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://127.0.0.1:8000/");
        }

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            // Python 'text' isminde küçük harfli bir anahtar bekliyor
            var response = await _httpClient.PostAsJsonAsync("vectorize", new { text = text });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<VectorResponse>();
                return result?.Vector ?? Array.Empty<float>();
            }
            return Array.Empty<float>();
        }

        public async Task<float[]> GetImageEmbeddingAsync(Stream imageStream, string fileName)
        {
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(imageStream);
            content.Add(streamContent, "file", fileName); // Python 'file' bekliyor

            var response = await _httpClient.PostAsync("vectorize-image", content);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<VectorResponse>();
                return result?.Vector ?? Array.Empty<float>();
            }
            return Array.Empty<float>();
        }
        public double CalculateSimilarity(float[] vectorA, float[] vectorB)
{
    if (vectorA.Length != vectorB.Length) return 0;

    double dotProduct = 0;
    double magnitudeA = 0;
    double magnitudeB = 0;

    for (int i = 0; i < vectorA.Length; i++)
    {
        dotProduct += vectorA[i] * vectorB[i];
        magnitudeA += Math.Pow(vectorA[i], 2);
        magnitudeB += Math.Pow(vectorB[i], 2);
    }

    magnitudeA = Math.Sqrt(magnitudeA);
    magnitudeB = Math.Sqrt(magnitudeB);

    if (magnitudeA == 0 || magnitudeB == 0) return 0;

    return dotProduct / (magnitudeA * magnitudeB);
}
    }

    public class VectorResponse
    {
        [JsonPropertyName("vector")]
        public float[] Vector { get; set; }
    }
}