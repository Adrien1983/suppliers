using System.Net;

namespace Suppliers.API.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly CookieContainer _cookieContainer;
        public ApiClient(string baseUri)
        {
            _cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler { CookieContainer = _cookieContainer, UseCookies = true };
            _httpClient = new HttpClient(handler) { BaseAddress = new Uri(baseUri) };
        }

        public async Task<bool> LoginAsync(string name, string password, string endpoint)
        {
            var loginData = new { name, password };
            var response = await _httpClient.PostAsJsonAsync(endpoint, loginData);
            response.EnsureSuccessStatusCode(); 
            
            // Store cookies if login is successful
            return response.IsSuccessStatusCode;
        }

        public async Task<T> GetAsync<T>(string endpoint) 
        { 
            var response = await _httpClient.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<T>(responseContent, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }

        public async Task<TResponse> PutAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            var response = await _httpClient.PutAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<TResponse>(responseContent, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }

        public async Task PostAsync<T>(string endpoint, T data) 
        { 
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode(); 
        }
    }
}
