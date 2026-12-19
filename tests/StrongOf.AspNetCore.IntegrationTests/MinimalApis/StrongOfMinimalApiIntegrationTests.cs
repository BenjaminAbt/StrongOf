// Copyright (c) BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Net;
using StrongOf.AspNetCore.IntegrationTests.TestApplication;
using Xunit;

namespace StrongOf.AspNetCore.IntegrationTests.MinimalApis;

public sealed class StrongOfMinimalApiIntegrationTests
{
    [Fact]
    public async Task ValidationSkipsPlainParametersAndReportsMultipleInvalidValues()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using TestHostContext context = await TestHostFactory.CreateAsync(token);
        Assert.Equal("Alice", await context.Client.GetStringAsync("/minimal/plain?name=Alice", token));
        using HttpResponseMessage response = await context.Client.GetAsync("/minimal/pair?from=x&subject=y&to=z", token);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(token);
        Assert.Contains("\"from\"", body, StringComparison.Ordinal);
        Assert.Contains("\"to\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("\"subject\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Get_Validate_WithValidEmail_ReturnsOk()
    {
        await using TestHostContext context = await TestHostFactory.CreateAsync(TestContext.Current.CancellationToken);
        HttpClient client = context.Client;

        HttpResponseMessage response = await client.GetAsync("/minimal/validate?email=user%40example.com", TestContext.Current.CancellationToken);

        response.EnsureSuccessStatusCode();
        string responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("user@example.com", responseBody);
    }

    [Fact]
    public async Task Get_Validate_WithInvalidEmail_ReturnsValidationProblemKeyedByParameter()
    {
        await using TestHostContext context = await TestHostFactory.CreateAsync(TestContext.Current.CancellationToken);
        HttpClient client = context.Client;

        HttpResponseMessage response = await client.GetAsync("/minimal/validate?email=not-an-email", TestContext.Current.CancellationToken);
        string responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"email\"", responseBody, StringComparison.Ordinal);
    }
}
