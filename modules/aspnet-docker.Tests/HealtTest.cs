using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

namespace AspNetDocker.IntegrationTests
{
    public class HealthTest(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client = factory.CreateClient();

        [Fact]
        public async Task HealthCheck_Returns200Ok()
        {
            var response = await _client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HealthCheck_ReturnsHealthyStatus()
        {
            var response = await _client.GetAsync("/health");
            var content = await response.Content.ReadAsStringAsync();

            Assert.NotNull(content);
            Assert.Contains("ok", content);
        }

        [Fact]
        public async Task UnknowRoute_Returns404NotFound()
        {
            var response = await _client.GetAsync("/definitely-not-existing");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private sealed record HealthResponse(string Status);
    }
}
