using Suppliers.API.SATResponses.UuidValidation;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Suppliers.API.Services
{
    public class SatValidationService : ISatValidationService
    {
        private readonly HttpClient _httpClient;

        public SatValidationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ValidateSatAsync(string uuid, string endpoint)
        {
            // Append the uuid as a query parameter to the endpoint
            var endpointWithQuery = $"{endpoint}?uuid={Uri.EscapeDataString(uuid.ToLower())}";

            // Prepare the request payload
            //var payload = new { uuid };
            //var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            // Send the POST request
            //var response = await _httpClient.PostAsync(endpointWithQuery, content);

            // Send the POST request without a body (if the API expects no body)
            var response = await _httpClient.PostAsync(endpointWithQuery, null);

            // Ensure the response is successful
            response.EnsureSuccessStatusCode();

            // Parse the response (assuming the response is a list of objects)
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseList = JsonSerializer.Deserialize<List<SatResponse>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Check if the list is empty or the first object's "estatus" field is not "1"
            if (responseList == null || !responseList.Any() || responseList.First().Estatus != "1")
            {
                return false;
            }

            return true;
        }

    }
}
