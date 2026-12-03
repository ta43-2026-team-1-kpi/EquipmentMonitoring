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

            var root = document.RootElement;
            var responses = root.GetProperty("paths").GetProperty("/api/Equipment/{id}")
                .GetProperty("get").GetProperty("responses");

            var okSchema = responses.GetProperty("200").GetProperty("content")
                .GetProperty("application/json").GetProperty("schema");
            Assert.Equal("EquipmentDto", ResolveName(okSchema));

            Assert.Equal("ValidationProblemDetails", ResolveName(GetProblemSchema(responses, "400")));
            var validation = root.GetProperty("components").GetProperty("schemas")
                .GetProperty("ValidationProblemDetails");
            Assert.True(validation.GetProperty("properties").TryGetProperty("errors", out _),
                "ValidationProblemDetails has no 'errors' property");

            Assert.Equal("ProblemDetails", ResolveName(GetProblemSchema(responses, "404")));
        }

        private static JsonElement GetProblemSchema(JsonElement responses, string statusCode)
        {
            var content = Assert.Single(responses.GetProperty(statusCode).GetProperty("content").EnumerateObject());
            Assert.Equal("application/problem+json", content.Name);
            Assert.True(content.Value.TryGetProperty("example", out _), $"{statusCode} has no example");
            Assert.True(content.Value.TryGetProperty("schema", out var schema), $"{statusCode} has no schema");
            return schema;
        }

        private static string? ResolveName(JsonElement schema)
        {
            if (schema.TryGetProperty("$ref", out var reference))
            {
                return reference.GetString()!.Split('/').Last();
            }

            return schema.TryGetProperty("allOf", out var allOf) && allOf.GetArrayLength() == 1
                ? ResolveName(allOf[0])
                : null;
        }
    }
}
