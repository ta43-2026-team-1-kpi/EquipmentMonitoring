using System.Text.Json;

namespace EquipmentMonitoring.Tests.API
{
    public class EquipmentByIdOpenApiTests
    {
        [Fact]
        public async Task EquipmentGetById_ShouldDocumentTypedProblemResponses()
        {
            await using var factory = await MonitoringApiFactory.CreateAsync();
            using var client = factory.CreateClient();
            using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

            var responses = document.RootElement.GetProperty("paths").GetProperty("/api/Equipment/{id}")
                .GetProperty("get").GetProperty("responses");

            Assert.True(responses.GetProperty("200").GetProperty("content").TryGetProperty("application/json", out _));

            foreach (var statusCode in new[] { "400", "404" })
            {
                var content = Assert.Single(responses.GetProperty(statusCode).GetProperty("content").EnumerateObject());
                Assert.Equal("application/problem+json", content.Name);
                Assert.True(content.Value.TryGetProperty("schema", out var schema), $"{statusCode} has no schema");
                Assert.NotEqual(JsonValueKind.Null, schema.ValueKind);
                Assert.True(content.Value.TryGetProperty("example", out _), $"{statusCode} has no example");
            }
        }
    }
}
