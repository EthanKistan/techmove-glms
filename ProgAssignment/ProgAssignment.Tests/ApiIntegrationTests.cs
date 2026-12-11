using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProgAssignment.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ProgAssignment.Tests
{
    public class GlmsApiFactory : WebApplicationFactory<ApiMarker>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<AppDbContext>();
                services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
                services.RemoveAll(typeof(DbContextOptions));

                var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
                    .UseInMemoryDatabase("GlmsTestDb")
                    .Options;

                services.AddScoped<AppDbContext>(_ => new AppDbContext(dbOptions));
            });
        }
    }

    public class ApiIntegrationTests : IClassFixture<GlmsApiFactory>
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        public ApiIntegrationTests(GlmsApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<string> GetTokenAsync()
        {
            var payload = new { Username = "admin", Password = "Admin@1234" };
            var content = JsonContent(payload);
            var response = await _client.PostAsync("/api/auth/login", content);
            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonSerializer.Deserialize<JsonElement>(json);
            return doc.GetProperty("token").GetString()!;
        }

        private void AuthorizeClient(string token)
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        private static StringContent JsonContent(object obj) =>
            new(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");


        // AUTH TESTS

        [Fact]
        public async Task Login_ValidCredentials_Returns200WithToken()
        {
            var payload = new { Username = "admin", Password = "Admin@1234" };
            var response = await _client.PostAsync("/api/auth/login", JsonContent(payload));
            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonSerializer.Deserialize<JsonElement>(json);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(doc.TryGetProperty("token", out var token));
            Assert.False(string.IsNullOrEmpty(token.GetString()));
        }

        [Fact]
        public async Task Login_InvalidCredentials_Returns401()
        {
            var payload = new { Username = "wrong", Password = "wrong" };
            var response = await _client.PostAsync("/api/auth/login", JsonContent(payload));
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ProtectedEndpoint_WithoutToken_Returns401()
        {
            _client.DefaultRequestHeaders.Authorization = null;
            var response = await _client.GetAsync("/api/contracts");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }


        // CONTRACT TESTS

        [Fact]
        public async Task GetContracts_Returns200WithJsonArray()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/contracts");
            var json = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var doc = JsonSerializer.Deserialize<JsonElement>(json);
            Assert.Equal(JsonValueKind.Array, doc.ValueKind);
        }

        [Fact]
        public async Task CreateContract_ValidData_Returns201()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var client = new { Name = "Test Client", ContactDetails = "test@test.com", Region = "ZA" };
            var clientResponse = await _client.PostAsync("/api/clients", JsonContent(client));
            var clientJson = await clientResponse.Content.ReadAsStringAsync();
            var createdClient = JsonSerializer.Deserialize<JsonElement>(clientJson);
            var clientId = createdClient.GetProperty("clientId").GetInt32();

            var contract = new
            {
                ClientId = clientId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = "Active",
                ServiceLevel = "Standard",
                ContractType = "DomesticType",
                BaseCost = 0
            };

            var response = await _client.PostAsync("/api/contracts", JsonContent(contract));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetContractById_NonExistent_Returns404()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/contracts/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateThenReadContract_DataIntegrityCheck()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var clientPayload = new { Name = "Integrity Test Client", ContactDetails = "integrity@test.com", Region = "ZA" };
            var clientResp = await _client.PostAsync("/api/clients", JsonContent(clientPayload));
            var clientJson = await clientResp.Content.ReadAsStringAsync();
            var createdClient = JsonSerializer.Deserialize<JsonElement>(clientJson);
            var clientId = createdClient.GetProperty("clientId").GetInt32();

            var contractPayload = new
            {
                ClientId = clientId,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2026, 1, 1),
                Status = "Active",
                ServiceLevel = "Premium",
                ContractType = "InternationalType",
                BaseCost = 0
            };

            var createResp = await _client.PostAsync("/api/contracts", JsonContent(contractPayload));
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

            var createJson = await createResp.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<JsonElement>(createJson, _json);
            var contractId = created.GetProperty("contractId").GetInt32();

            var readResp = await _client.GetAsync($"/api/contracts/{contractId}");
            Assert.Equal(HttpStatusCode.OK, readResp.StatusCode);

            var readJson = await readResp.Content.ReadAsStringAsync();
            var fetched = JsonSerializer.Deserialize<JsonElement>(readJson, _json);

            Assert.Equal("Premium", fetched.GetProperty("serviceLevel").GetString());
            Assert.Equal(clientId, fetched.GetProperty("clientId").GetInt32());
        }

        [Fact]
        public async Task UpdateContractStatus_ValidPatch_Returns200()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var clientPayload = new { Name = "Status Test Client", ContactDetails = "status@test.com", Region = "ZA" };
            var clientResp = await _client.PostAsync("/api/clients", JsonContent(clientPayload));
            var clientJson = await clientResp.Content.ReadAsStringAsync();
            var clientId = JsonSerializer.Deserialize<JsonElement>(clientJson).GetProperty("clientId").GetInt32();

            var contract = new
            {
                ClientId = clientId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = "Draft",
                ServiceLevel = "Basic",
                ContractType = "ExpressType",
                BaseCost = 0
            };
            var createResp = await _client.PostAsync("/api/contracts", JsonContent(contract));
            var contractId = JsonSerializer.Deserialize<JsonElement>(
                await createResp.Content.ReadAsStringAsync()).GetProperty("contractId").GetInt32();

            var patch = new { Status = "Active" };
            var response = await _client.PatchAsync($"/api/contracts/{contractId}/status", JsonContent(patch));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }


        // BUSINESS RULE TESTS

        [Fact]
        public async Task CreateServiceRequest_OnExpiredContract_Returns400()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var clientPayload = new { Name = "Expired Test Client", ContactDetails = "exp@test.com", Region = "ZA" };
            var clientResp = await _client.PostAsync("/api/clients", JsonContent(clientPayload));
            var clientId = JsonSerializer.Deserialize<JsonElement>(
                await clientResp.Content.ReadAsStringAsync()).GetProperty("clientId").GetInt32();

            var expiredContract = new
            {
                ClientId = clientId,
                StartDate = new DateTime(2020, 1, 1),
                EndDate = new DateTime(2021, 1, 1),
                Status = "Expired",
                ServiceLevel = "Basic",
                ContractType = "DomesticType",
                BaseCost = 0
            };
            var contractResp = await _client.PostAsync("/api/contracts", JsonContent(expiredContract));
            var contractId = JsonSerializer.Deserialize<JsonElement>(
                await contractResp.Content.ReadAsStringAsync()).GetProperty("contractId").GetInt32();

            var serviceRequest = new
            {
                ContractId = contractId,
                Description = "Test request on expired contract",
                Cost = 500.00,
                Status = "Pending"
            };

            var response = await _client.PostAsync("/api/servicerequests", JsonContent(serviceRequest));
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var errorJson = await response.Content.ReadAsStringAsync();
            Assert.Contains("Expired", errorJson, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CreateServiceRequest_OnActiveContract_Returns201()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var clientPayload = new { Name = "Active Test Client", ContactDetails = "act@test.com", Region = "ZA" };
            var clientResp = await _client.PostAsync("/api/clients", JsonContent(clientPayload));
            var clientId = JsonSerializer.Deserialize<JsonElement>(
                await clientResp.Content.ReadAsStringAsync()).GetProperty("clientId").GetInt32();

            var activeContract = new
            {
                ClientId = clientId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = "Active",
                ServiceLevel = "Standard",
                ContractType = "DomesticType",
                BaseCost = 0
            };
            var contractResp = await _client.PostAsync("/api/contracts", JsonContent(activeContract));
            var contractId = JsonSerializer.Deserialize<JsonElement>(
                await contractResp.Content.ReadAsStringAsync()).GetProperty("contractId").GetInt32();

            var serviceRequest = new
            {
                ContractId = contractId,
                Description = "Valid service request",
                Cost = 1000.00,
                Status = "Pending"
            };

            var response = await _client.PostAsync("/api/servicerequests", JsonContent(serviceRequest));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }


        // CLIENT TESTS

        [Fact]
        public async Task GetClients_Returns200WithJsonArray()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/clients");
            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonSerializer.Deserialize<JsonElement>(json);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(JsonValueKind.Array, doc.ValueKind);
        }

        [Fact]
        public async Task DeleteClient_NonExistent_Returns404()
        {
            var token = await GetTokenAsync();
            AuthorizeClient(token);

            var response = await _client.DeleteAsync("/api/clients/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
