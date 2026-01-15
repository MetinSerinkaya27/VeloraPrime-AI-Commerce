namespace Ecommerce.API.Services
{
    public interface IAIService
    {
        Task<float[]> GetEmbeddingAsync(string text);
        Task<float[]> GetImageEmbeddingAsync(Stream imageStream, string fileName);
    }
}