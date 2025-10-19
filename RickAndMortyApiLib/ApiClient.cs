using System.Net.Http;
using System.Text.Json;

namespace RickAndMortyApiLib
{
    public class ApiClient
    {
        public static readonly HttpClient HttpClient = new();

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private const string BaseUrl = "https://rickandmortyapi.com/api";

        public static async Task<string> GetStringAsync(string endpoint)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, BaseUrl + endpoint);
            request.Headers.UserAgent.ParseAdd("RickAndMortyWpfSample");
            var response = await HttpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<T> GetAsync<T>(string endpoint)
        {
            string json = await GetStringAsync(endpoint);
            return JsonSerializer.Deserialize<T>(json, _jsonOptions)!;
        }
    }
}
