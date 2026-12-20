// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using NSubstitute;
using StrongOf.AspNetCore.Mvc;
using Xunit;

namespace StrongOf.AspNetCore.UnitTests.Mvc;

public class StrongOfModelBinderProviderTests
{
    private class TestUserId(Guid value) : StrongGuid<TestUserId>(value), IStrongOf<Guid, TestUserId>
    {
        public static TestUserId Create(Guid value) => new(value);
    }

    private sealed class TestEmail(string value) : StrongString<TestEmail>(value), IStrongOf<string, TestEmail>
    {
        public static TestEmail Create(string value) => new(value);
    }

    private sealed class TestTimeout(TimeSpan value) : StrongTimeSpan<TestTimeout>(value), IStrongOf<TimeSpan, TestTimeout>
    {
        public static TestTimeout Create(TimeSpan value) => new(value);
    }

    [Fact]
    public void AddStrongOfModelBinderProvider_WithStrongTypes_RegistersProviderThatResolvesBinders()
    {
        // Arrange
        MvcOptions options = new();

        // Act
        options.AddStrongOfModelBinderProvider(typeof(TestUserId), typeof(TestUserId), typeof(TestEmail), typeof(TestTimeout));
        StrongOfModelBinderProvider provider = Assert.IsType<StrongOfModelBinderProvider>(options.ModelBinderProviders[0]);

        // Assert
        IModelBinder? guidBinder = provider.GetBinder(CreateContext(typeof(TestUserId)));
        IModelBinder? stringBinder = provider.GetBinder(CreateContext(typeof(TestEmail)));
        IModelBinder? timeSpanBinder = provider.GetBinder(CreateContext(typeof(TestTimeout)));

        Assert.IsType<BinderTypeModelBinder>(guidBinder);
        Assert.IsType<BinderTypeModelBinder>(stringBinder);
        Assert.IsType<BinderTypeModelBinder>(timeSpanBinder);
    }

    [Fact]
    public void AddStrongOfModelBinderProviderFromAssemblies_WithAssembly_RegistersDiscoveredStrongTypes()
    {
        // Arrange
        MvcOptions options = new();

        // Act
        options.AddStrongOfModelBinderProviderFromAssemblies(typeof(TestUserId).Assembly);
        StrongOfModelBinderProvider provider = Assert.IsType<StrongOfModelBinderProvider>(options.ModelBinderProviders[0]);

        // Assert
        IModelBinder? guidBinder = provider.GetBinder(CreateContext(typeof(TestUserId)));
        IModelBinder? stringBinder = provider.GetBinder(CreateContext(typeof(TestEmail)));

        Assert.IsType<BinderTypeModelBinder>(guidBinder);
        Assert.IsType<BinderTypeModelBinder>(stringBinder);
        Assert.Null(provider.GetBinder(CreateContext(typeof(string))));
    }

    [Fact]
    public void CreateBinderMap_WithUnsupportedType_ThrowsNotSupportedException()
    {
        // Arrange
        MvcOptions options = new();

        // Act
        NotSupportedException exception = Assert.Throws<NotSupportedException>(
            () => options.AddStrongOfModelBinderProvider(typeof(string)));

        // Assert
        Assert.Contains(typeof(string).ToString(), exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CreateBinderMapFromAssemblies_WithAssemblyWithoutStrongTypes_ThrowsArgumentException()
    {
        // Arrange
        MvcOptions options = new();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => options.AddStrongOfModelBinderProviderFromAssemblies(typeof(Assembly).Assembly));

        // Assert
        Assert.Contains("At least one supported StrongOf type", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OpenGenericTypeCannotBeRegistered()
    {
        MvcOptions options = new();
        Assert.Throws<ArgumentException>(() => options.AddStrongOfModelBinderProvider(Array.Empty<Type>()));
        Assert.Throws<NotSupportedException>(() => options.AddStrongOfModelBinderProvider(typeof(StrongGuid<>)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AbsentAndEmptyInputLeaveResultUnset(bool supplied)
    {
        IValueProvider values = Substitute.For<IValueProvider>();
        values.GetValue("email").Returns(supplied ? new ValueProviderResult("") : ValueProviderResult.None);
        DefaultModelBindingContext context = new() { ModelName = "email", ValueProvider = values, ModelState = new() };
        await new StrongStringBinder<TestEmail>().BindModelAsync(context);
        Assert.False(context.Result.IsModelSet);
        Assert.Equal(supplied, context.ModelState.ContainsKey("email"));
    }

    [Fact]
    public async Task InvalidInputAddsAnErrorAndPreservesTheAttemptedValue()
    {
        IValueProvider values = Substitute.For<IValueProvider>();
        values.GetValue("id").Returns(new ValueProviderResult("invalid-id"));
        DefaultModelBindingContext context = new()
        {
            ModelName = "id",
            ValueProvider = values,
            ModelState = new(),
            ModelMetadata = new EmptyModelMetadataProvider().GetMetadataForType(typeof(TestUserId)),
        };

        await new StrongGuidBinder<TestUserId>().BindModelAsync(context);

        Assert.False(context.Result.IsModelSet);
        Assert.False(context.ModelState.IsValid);
        ModelStateEntry? entry = context.ModelState["id"];
        Assert.NotNull(entry);
        Assert.Equal("invalid-id", entry.AttemptedValue);
        Assert.Contains("invalid-id", Assert.Single(entry.Errors).ErrorMessage, StringComparison.Ordinal);
    }

    private sealed class PartialAssembly : Assembly
    {
        public override Type[] GetTypes()
            => throw new ReflectionTypeLoadException([typeof(TestUserId), null], [new TypeLoadException()]);
    }

    private sealed class MismatchedId(Guid value) : TestUserId(value);

    [Fact]
    public void AssemblyScanKeepsLoadableTypesAndIgnoresDuplicateRegistrations()
    {
        PartialAssembly assembly = new();
        MvcOptions options = new();
        options.AddStrongOfModelBinderProviderFromAssemblies(assembly, assembly);
        StrongOfModelBinderProvider provider = Assert.IsType<StrongOfModelBinderProvider>(options.ModelBinderProviders[0]);
        Assert.IsType<BinderTypeModelBinder>(provider.GetBinder(CreateContext(typeof(TestUserId))));
        Assert.Throws<NotSupportedException>(() => options.AddStrongOfModelBinderProvider(typeof(MismatchedId)));
    }

    [Fact]
    public async Task NonEmptyInputSetsModelResult()
    {
        IValueProvider values = Substitute.For<IValueProvider>();
        values.GetValue("email").Returns(new ValueProviderResult("user@example.com"));
        DefaultModelBindingContext context = new() { ModelName = "email", ValueProvider = values, ModelState = new() };
        await new StrongStringBinder<TestEmail>().BindModelAsync(context);
        Assert.True(context.Result.IsModelSet);
        Assert.Equal(new TestEmail("user@example.com"), context.Result.Model);
    }

    private static ModelBinderProviderContext CreateContext(Type modelType)
    {
        EmptyModelMetadataProvider metadataProvider = new();
        ModelMetadata metadata = metadataProvider.GetMetadataForType(modelType);
        ModelBinderProviderContext context = Substitute.For<ModelBinderProviderContext>();
        context.Metadata.Returns(metadata);
        return context;
    }
}
