// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Reflection.Emit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using StrongOf.AspNetCore.MinimalApis;
using Xunit;

namespace StrongOf.AspNetCore.UnitTests.MinimalApis;

public class StrongOfValidationFilterTests
{
    private sealed class ValidEmail(string value) : StrongString<ValidEmail>(value), IStrongOf<string, ValidEmail>, IValidatable
    {
        public static ValidEmail Create(string value) => new(value);

        public bool IsValidFormat() => Value.Contains('@');
    }

    private sealed class InvalidEmail(string value) : StrongString<InvalidEmail>(value), IStrongOf<string, InvalidEmail>, IValidatable
    {
        public static InvalidEmail Create(string value) => new(value);

        public bool IsValidFormat() => false;
    }

    private sealed class Request : IValidatable
    {
        public bool Accept { get; set; }
        public bool IsValidFormat() => Accept;
        public InvalidEmail? Email { get; set; }
        public Request[] Children { get; set; } = [];
    }

    [Fact]
    public async Task DirectFilterStopsAtReferenceCyclesAndSkipsUnrelatedParameters()
    {
        StrongOfValidationFilter filter = new();
        using ServiceProvider services = new ServiceCollection().AddOptions().BuildServiceProvider();
        DefaultHttpContext http = new() { RequestServices = services };
        Request body = new() { Accept = true, Email = new InvalidEmail("invalid") };
        body.Children = [body];
        EndpointFilterInvocationContext context = EndpointFilterInvocationContext.Create(http, "other", body);
        static ValueTask<object?> Next(EndpointFilterInvocationContext _) => ValueTask.FromResult<object?>("passed");

        http.SetEndpoint(new Endpoint(null, EndpointMetadataCollection.Empty, "no body"));
        Assert.Equal("passed", await filter.InvokeAsync(context, Next));

        IAcceptsMetadata accepts = Substitute.For<IAcceptsMetadata>();
        accepts.RequestType.Returns(typeof(string));
        http.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(accepts), "plain body"));
        Assert.Equal("passed", await filter.InvokeAsync(context, Next));

        accepts.RequestType.Returns(typeof(Request));
        body.Accept = false;
        ValidationProblem problem = Assert.IsType<ValidationProblem>(await filter.InvokeAsync(context, Next));
        Assert.Contains("Request", problem.ProblemDetails.Errors.Keys, StringComparer.Ordinal);
        Assert.Contains("Request.email", problem.ProblemDetails.Errors.Keys, StringComparer.Ordinal);
        body.Accept = true;
        body.Email = null;
        Assert.Equal("passed", await filter.InvokeAsync(context, Next));
    }

    [Theory]
    [InlineData(null, nameof(InvalidEmail))]
    [InlineData("email", "email")]
    public async Task FactoryUsesParameterNameWithTypeNameFallback(string? name, string expectedKey)
    {
        RouteEndpointBuilder endpoint = new(null, RoutePatternFactory.Parse("/"), 0);
        IEndpointConventionBuilder convention = Substitute.For<IEndpointConventionBuilder>();
        convention.When(c => c.Add(Arg.Any<Action<EndpointBuilder>>()))
            .Do(call => call.Arg<Action<EndpointBuilder>>()(endpoint));
        new RouteHandlerBuilder([convention]).WithStrongOfValidation();

        DynamicMethod method = new("Validate", typeof(void), [typeof(InvalidEmail)]);
        method.DefineParameter(1, System.Reflection.ParameterAttributes.None, name);
        EndpointFilterFactoryContext factory = new()
        {
            MethodInfo = method,
            ApplicationServices = Substitute.For<IServiceProvider>(),
        };
        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();
        EndpointFilterDelegate filter = Assert.Single(endpoint.FilterFactories)(factory, next);
        EndpointFilterInvocationContext context = EndpointFilterInvocationContext.Create(new DefaultHttpContext(), new InvalidEmail("invalid"));
        ValidationProblem problem = Assert.IsType<ValidationProblem>(await filter(context));
        Assert.Equal(expectedKey, Assert.Single(problem.ProblemDetails.Errors).Key);
    }

    [Fact]
    public async Task InvokeAsync_WithValidArgument_CallsNext()
    {
        // Arrange
        StrongOfValidationFilter filter = new();
        ValidEmail validEmail = new("user@example.com");

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?> { validEmail });

        object? expectedResult = Results.Ok();
        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();
        next.Invoke(context).Returns(new ValueTask<object?>(expectedResult));

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.Same(expectedResult, result);
        await next.Received(1).Invoke(context);
    }

    [Fact]
    public async Task InvokeAsync_WithInvalidArgument_ReturnsBadRequest()
    {
        // Arrange
        StrongOfValidationFilter filter = new();
        InvalidEmail invalidEmail = new("not-an-email");

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?> { invalidEmail });

        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.IsAssignableFrom<IResult>(result);
        await next.DidNotReceive().Invoke(Arg.Any<EndpointFilterInvocationContext>());
    }

    [Fact]
    public async Task InvokeAsync_WithNonValidatableArgument_CallsNext()
    {
        // Arrange
        StrongOfValidationFilter filter = new();
        string nonValidatable = "just a string";

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?> { nonValidatable });

        object? expectedResult = Results.Ok();
        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();
        next.Invoke(context).Returns(new ValueTask<object?>(expectedResult));

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.Same(expectedResult, result);
        await next.Received(1).Invoke(context);
    }

    [Fact]
    public async Task InvokeAsync_WithNullArgument_CallsNext()
    {
        // Arrange
        StrongOfValidationFilter filter = new();

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?> { null });

        object? expectedResult = Results.Ok();
        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();
        next.Invoke(context).Returns(new ValueTask<object?>(expectedResult));

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.Same(expectedResult, result);
        await next.Received(1).Invoke(context);
    }

    [Fact]
    public async Task InvokeAsync_WithMixedArguments_ReturnsBadRequestOnFirstInvalid()
    {
        // Arrange
        StrongOfValidationFilter filter = new();
        ValidEmail validEmail = new("user@example.com");
        InvalidEmail invalidEmail = new("bad");

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?> { validEmail, invalidEmail });

        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.IsAssignableFrom<IResult>(result);
        await next.DidNotReceive().Invoke(Arg.Any<EndpointFilterInvocationContext>());
    }

    [Fact]
    public async Task InvokeAsync_WithEmptyArguments_CallsNext()
    {
        // Arrange
        StrongOfValidationFilter filter = new();

        EndpointFilterInvocationContext context = Substitute.For<EndpointFilterInvocationContext>();
        context.Arguments.Returns(new List<object?>());

        object? expectedResult = Results.Ok();
        EndpointFilterDelegate next = Substitute.For<EndpointFilterDelegate>();
        next.Invoke(context).Returns(new ValueTask<object?>(expectedResult));

        // Act
        object? result = await filter.InvokeAsync(context, next);

        // Assert
        Assert.Same(expectedResult, result);
        await next.Received(1).Invoke(context);
    }
}
