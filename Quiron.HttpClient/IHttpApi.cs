namespace Quiron.HttpClient
{
    public interface IHttpApi
    {
        void EnsureHttpClientReset();
        Task<T?> GetObjectAsync<T>(string endPoint, string scheme, string token);
        Task<T?> GetObjectAsync<T>(string endPoint, string token);

        Task<T?> PostObjectAsync<T>(string endPoint, object obj, string? scheme, string? token);
        Task<T?> PostObjectAsync<T>(string endPoint, object obj, string? token);

        Task<T?> PutObjectAsync<T>(string endPoint, object obj, string scheme, string token);
        Task<T?> PutObjectAsync<T>(string endPoint, object obj, string token);

        Task<T?> PatchObjectAsync<T>(string endPoint, object? obj, string scheme, string token);
        Task<T?> PatchObjectAsync<T>(string endPoint, object? obj, string token);

        Task<T?> DelObjectAsync<T>(string endPoint, object? obj, string scheme, string token);
        Task<T?> DelObjectAsync<T>(string endPoint, object? obj, string token);
    }
}