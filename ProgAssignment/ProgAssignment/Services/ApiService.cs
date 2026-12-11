using ProgAssignment.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ProgAssignment.Services
{
    // ApiService is the single point of communication between the MVC app and the Web API.
    // All data access goes through this class — the MVC controllers no longer talk to the database directly.
    //
    // JWT tokens are managed here automatically. Before any request is made,
    // EnsureAuthenticatedAsync checks whether a valid token exists.
    // If not, it logs in and caches the token for subsequent requests.

    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly JsonSerializerOptions _jsonOptions;

        private string? _cachedToken;
        private DateTime _tokenExpiry = DateTime.MinValue;

        public ApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
            };
        }

        private async Task EnsureAuthenticatedAsync()
        {
            if (_cachedToken != null && DateTime.UtcNow < _tokenExpiry)
                return;

            var loginPayload = new { Username = "admin", Password = "Admin@1234" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginPayload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("api/auth/login", content);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"API login failed: {response.StatusCode}");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);

            _cachedToken = result.GetProperty("token").GetString();
            _tokenExpiry = DateTime.UtcNow.AddHours(7);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _cachedToken);
        }

        // CONTRACTS

        public async Task<List<ContractModel>> GetContractsAsync(
            ContractStatus? status = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            await EnsureAuthenticatedAsync();

            var query = new List<string>();
            if (status.HasValue) query.Add($"status={status}");
            if (startDate.HasValue) query.Add($"startDate={startDate:yyyy-MM-dd}");
            if (endDate.HasValue) query.Add($"endDate={endDate:yyyy-MM-dd}");
            var qs = query.Count > 0 ? "?" + string.Join("&", query) : "";

            var response = await _httpClient.GetAsync($"api/contracts{qs}");
            if (!response.IsSuccessStatusCode) return new();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ContractModel>>(json, _jsonOptions) ?? new();
        }

        public async Task<ContractModel?> GetContractByIdAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.GetAsync($"api/contracts/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ContractModel>(json, _jsonOptions);
        }

        public async Task<ContractModel?> CreateContractAsync(ContractModel contract)
        {
            await EnsureAuthenticatedAsync();
            var content = new StringContent(
                JsonSerializer.Serialize(contract, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/contracts", content);
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ContractModel>(json, _jsonOptions);
        }

        public async Task<bool> UpdateContractAsync(ContractModel contract)
        {
            await EnsureAuthenticatedAsync();
            var payload = new { Status = contract.Status };
            var content = new StringContent(
                JsonSerializer.Serialize(payload, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PatchAsync($"api/contracts/{contract.ContractId}/status", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteContractAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.DeleteAsync($"api/contracts/{id}");
            return response.IsSuccessStatusCode;
        }

        // CLIENTS

        public async Task<List<ClientModel>> GetClientsAsync()
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.GetAsync("api/clients");
            if (!response.IsSuccessStatusCode) return new();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ClientModel>>(json, _jsonOptions) ?? new();
        }

        public async Task<ClientModel?> GetClientByIdAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.GetAsync($"api/clients/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClientModel>(json, _jsonOptions);
        }

        public async Task<ClientModel?> CreateClientAsync(ClientModel client)
        {
            await EnsureAuthenticatedAsync();
            var content = new StringContent(
                JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/clients", content);
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClientModel>(json, _jsonOptions);
        }

        public async Task<bool> UpdateClientAsync(ClientModel client)
        {
            await EnsureAuthenticatedAsync();
            var content = new StringContent(
                JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/clients/{client.ClientId}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.DeleteAsync($"api/clients/{id}");
            return response.IsSuccessStatusCode;
        }

        // SERVICE REQUESTS

        public async Task<List<ServiceRequestModel>> GetServiceRequestsAsync(int? contractId = null)
        {
            await EnsureAuthenticatedAsync();
            var url = contractId.HasValue
                ? $"api/servicerequests?contractId={contractId}"
                : "api/servicerequests";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return new();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ServiceRequestModel>>(json, _jsonOptions) ?? new();
        }

        public async Task<ServiceRequestModel?> GetServiceRequestByIdAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.GetAsync($"api/servicerequests/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ServiceRequestModel>(json, _jsonOptions);
        }

        public async Task<(bool success, string error, ServiceRequestModel? result)> CreateServiceRequestAsync(
            ServiceRequestModel request)
        {
            await EnsureAuthenticatedAsync();
            var content = new StringContent(
                JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/servicerequests", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorJson = await response.Content.ReadAsStringAsync();
                try
                {
                    var err = JsonSerializer.Deserialize<JsonElement>(errorJson);
                    var msg = err.GetProperty("message").GetString() ?? "Unknown error.";
                    return (false, msg, null);
                }
                catch
                {
                    return (false, "Failed to create service request.", null);
                }
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ServiceRequestModel>(json, _jsonOptions);
            return (true, string.Empty, result);
        }

        public async Task<bool> UpdateServiceRequestAsync(ServiceRequestModel request)
        {
            await EnsureAuthenticatedAsync();
            var content = new StringContent(
                JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/servicerequests/{request.ServiceRequestId}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteServiceRequestAsync(int id)
        {
            await EnsureAuthenticatedAsync();
            var response = await _httpClient.DeleteAsync($"api/servicerequests/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
