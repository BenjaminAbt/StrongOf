// Copyright (c) BEN ABT (https://benjamin-abt.com) - all rights reserved

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using StrongOf.AspNetCore.MinimalApis;
using StrongOf.AspNetCore.Mvc;
using StrongOf.AspNetCore.OpenApi;
using StrongOf.Domains.Finance;
using StrongOf.Domains.Networking;
using StrongOf.Json;
using Xunit;

namespace StrongOf.AspNetCore.IntegrationTests.TestApplication;

public static class TestHostFactory
{
    public static async Task<TestHostContext> CreateAsync(CancellationToken cancellationToken)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();

        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new StrongGuidJsonConverter<TestUserId>());
            options.SerializerOptions.Converters.Add(new StrongInt32JsonConverter<Port>());
            options.SerializerOptions.Converters.Add(new StrongDecimalJsonConverter<Percentage>());
            options.SerializerOptions.Converters.Add(new StrongStringJsonConverter<EmailAddress>());
        });
        builder.Services.AddOpenApi(options => options.AddSchemaTransformer<StrongOfSchemaTransformer>());
        builder.Services.AddControllers(options =>
        {
            options.AddStrongOfModelBinderProvider(typeof(TestUserId), typeof(TestEmailAddress), typeof(TestDuration), typeof(Percentage));
        });

        WebApplication app = builder.Build();

        app.MapControllers();
        app.MapOpenApi();
        app.MapGet("/minimal/rate", (Percentage rate) => TypedResults.Ok(rate.Value)).WithStrongOfValidation();
        app.MapGet("/minimal/response", () => new TestResponse(new Port(443), new Percentage(12.5m), new TestSequence(123), new TestUserId(Guid.Empty)));
        app.MapPost("/minimal/body", (TestRequest body, HttpContext http) => TypedResults.Ok(body.Port))
            .WithStrongOfValidation();
        app.MapPost("/minimal/direct", (TestRequest body) => TypedResults.Ok(body.Port))
            .AddEndpointFilter<StrongOfValidationFilter>();
        app.MapPost("/minimal/stream", async (IAsyncEnumerable<Port> ports) =>
        {
            int count = 0;
            await foreach (Port _ in ports.ConfigureAwait(false))
            {
                count++;
            }
            return count;
        }).WithStrongOfValidation();
        app.MapPost("/minimal/batch", (Port[] ports) => TypedResults.Ok(ports.Length)).WithStrongOfValidation();
        app.MapPost("/minimal/plain", (string[] names) => TypedResults.Ok(names.Length)).WithStrongOfValidation();
        app.MapGet("/minimal/validate", (TestEmailAddress email) => Results.Text(email.Value)).WithStrongOfValidation();
        app.MapGet("/minimal/plain", (string name) => Results.Text(name)).WithStrongOfValidation();
        app.MapGet("/minimal/pair", (TestEmailAddress from, string subject, TestEmailAddress to) => Results.Text(subject))
            .WithStrongOfValidation();

        await app.StartAsync(cancellationToken).ConfigureAwait(false);

        HttpClient client = app.GetTestClient();
        return new TestHostContext(app, client);
    }
}

public sealed class TestHostContext(WebApplication app, HttpClient client) : IAsyncDisposable
{
    public HttpClient Client { get; } = client;

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await app.StopAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        await app.DisposeAsync().ConfigureAwait(false);
    }
}
