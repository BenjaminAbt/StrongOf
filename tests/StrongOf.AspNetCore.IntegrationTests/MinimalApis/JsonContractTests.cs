// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StrongOf.AspNetCore.IntegrationTests.TestApplication;
using Xunit;

namespace StrongOf.AspNetCore.IntegrationTests.MinimalApis;

public sealed class JsonContractTests
{
    [Theory]
    [InlineData("/minimal/rate")]
    [InlineData("/mvc/rate")]
    public async Task HttpNumbersRejectAmbiguousGrouping(string route)
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using TestHostContext context = await TestHostFactory.CreateAsync(token);
        using HttpResponseMessage bad = await context.Client.GetAsync(route + "?rate=1,5", token);
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        Assert.Equal("1.5", await context.Client.GetStringAsync(route + "?rate=1.5", token));
    }

    [Theory]
    [InlineData("/minimal/body", "body")]
    [InlineData("/minimal/direct", "TestRequest")]
    public async Task InvalidBodyReportsNestedJsonPaths(string route, string prefix)
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using TestHostContext context = await TestHostFactory.CreateAsync(token);
        using HttpResponseMessage bad = await context.Client.PostAsJsonAsync(route, new
        {
            port = 70000,
            rate = -1,
            child = new { contacts = new[] { "ok@example.com", null, "bad" } },
            servers = new { one = "65536" },
            labels = new Dictionary<int, string> { [-1] = "invalid" }
        }, token);
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        JsonElement errors = (await bad.Content.ReadFromJsonAsync<JsonElement>(token)).GetProperty("errors");
        Assert.Equal(5, errors.EnumerateObject().Count());
        foreach (string key in new[] { ".port", ".rate", ".child.contacts[2]", ".servers[0]", ".labels[0].key" })
        {
            Assert.True(errors.TryGetProperty(prefix + key, out _), errors.ToString());
        }

        using HttpResponseMessage valid = await context.Client.PostAsJsonAsync(route,
            new { port = 443, rate = "12.5", contacts = new[] { "ok@example.com" } }, token);
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
        Assert.Equal("\"443\"", await valid.Content.ReadAsStringAsync(token));
    }

    [Fact]
    public async Task BodyBindingRejectsAmbiguousNumbersAndHandlesArrayRoots()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using TestHostContext context = await TestHostFactory.CreateAsync(token);
        using HttpResponseMessage bad = await context.Client.PostAsJsonAsync("/minimal/body", new { port = 80, rate = "1,5" }, token);
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        using HttpResponseMessage batch = await context.Client.PostAsJsonAsync("/minimal/batch", new[] { 80, 70000 }, token);
        Assert.Equal(HttpStatusCode.BadRequest, batch.StatusCode);
        Assert.Contains("ports[1]", await batch.Content.ReadAsStringAsync(token), StringComparison.Ordinal);
        using HttpResponseMessage stream = await context.Client.PostAsJsonAsync("/minimal/stream", new[] { 80, 443 }, token);
        Assert.Equal("2", await stream.Content.ReadAsStringAsync(token));
        using HttpResponseMessage plain = await context.Client.PostAsJsonAsync("/minimal/plain", new[] { "ok" }, token);
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
    }

    [Fact]
    public async Task OpenApiDescribesActualJsonNumberStrings()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using TestHostContext context = await TestHostFactory.CreateAsync(token);
        JsonElement response = await context.Client.GetFromJsonAsync<JsonElement>("/minimal/response", token);
        JsonElement document = await context.Client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", token);
        JsonElement schemas = document.GetProperty("components").GetProperty("schemas");
        JsonElement properties = schemas.GetProperty(nameof(TestResponse)).GetProperty("properties");
        foreach (string key in new[] { "port", "rate", "sequence" })
        {
            JsonElement schema = properties.GetProperty(key);
            if (schema.TryGetProperty("$ref", out JsonElement reference))
            {
                schema = schemas.GetProperty(reference.GetString()!.Split('/')[^1]);
            }

            Assert.Equal(JsonValueKind.String, response.GetProperty(key).ValueKind);
            Assert.Equal("string", schema.GetProperty("type").GetString());
            Assert.False(schema.TryGetProperty("format", out _));
        }
    }
}
