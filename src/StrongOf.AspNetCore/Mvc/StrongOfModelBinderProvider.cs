// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace StrongOf.AspNetCore.Mvc;

/// <summary>
/// An <see cref="IModelBinderProvider"/> that automatically resolves the correct
/// <see cref="StrongOfBinder"/> for any registered strong type, eliminating the need
/// for manual per-type binder registration.
/// </summary>
/// <remarks>
/// <para>
/// Register this provider in your ASP.NET Core application:
/// <code>
/// builder.Services.AddControllers(options =>
/// {
///     options.ModelBinderProviders.Insert(0, new StrongOfModelBinderProvider(new Dictionary&lt;Type, Type&gt;
///     {
///         { typeof(UserId), typeof(StrongGuidBinder&lt;UserId&gt;) },
///         { typeof(Email), typeof(StrongStringBinder&lt;Email&gt;) },
///     }));
/// });
/// </code>
/// </para>
/// </remarks>
public sealed class StrongOfModelBinderProvider : IModelBinderProvider
{
    private static readonly IReadOnlyDictionary<Type, Type> s_binderDefinitions = new Dictionary<Type, Type>
    {
        { typeof(StrongBoolean<>), typeof(StrongBooleanBinder<>) },
        { typeof(StrongChar<>), typeof(StrongCharBinder<>) },
        { typeof(StrongDateTime<>), typeof(StrongDateTimeBinder<>) },
        { typeof(StrongDateTimeOffset<>), typeof(StrongDateTimeOffsetBinder<>) },
        { typeof(StrongDecimal<>), typeof(StrongDecimalBinder<>) },
        { typeof(StrongDouble<>), typeof(StrongDoubleBinder<>) },
        { typeof(StrongGuid<>), typeof(StrongGuidBinder<>) },
        { typeof(StrongInt32<>), typeof(StrongInt32Binder<>) },
        { typeof(StrongInt64<>), typeof(StrongInt64Binder<>) },
        { typeof(StrongString<>), typeof(StrongStringBinder<>) },
        { typeof(StrongTimeSpan<>), typeof(StrongTimeSpanBinder<>) },
    };

    private readonly FrozenDictionary<Type, Type> _binderMap;

    /// <summary>
    /// Initializes a new instance of the <see cref="StrongOfModelBinderProvider"/> class with explicit binder mappings.
    /// </summary>
    /// <param name="binderMap">A dictionary mapping strong types to their corresponding binder types.</param>
    public StrongOfModelBinderProvider(Dictionary<Type, Type> binderMap)
    {
        ArgumentNullException.ThrowIfNull(binderMap);
        // Snapshot the map: later changes by the caller cannot race with request threads, and lookups are faster.
        _binderMap = binderMap.ToFrozenDictionary();
    }

    /// <inheritdoc />
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (_binderMap.TryGetValue(context.Metadata.ModelType, out Type? binderType))
        {
            // BinderTypeModelBinder defers instance creation to DI, so custom constructor
            // dependencies on binders remain fully supported.
            return new BinderTypeModelBinder(binderType);
        }

        return null;
    }

    /// <summary>
    /// Builds a concrete model-binder map for explicitly provided StrongOf types.
    /// </summary>
    /// <param name="strongTypes">Concrete StrongOf types to register.</param>
    /// <returns>A dictionary mapping model type to closed generic binder type.</returns>
    /// <exception cref="ArgumentException">Thrown when no supported StrongOf type is provided.</exception>
    /// <exception cref="NotSupportedException">Thrown when at least one type has no matching binder.</exception>
    [RequiresDynamicCode("Automatic binder registration constructs generic types at runtime. Use explicit binder mappings instead.")]
    internal static Dictionary<Type, Type> CreateBinderMap(IEnumerable<Type> strongTypes)
    {
        ArgumentNullException.ThrowIfNull(strongTypes);

        Dictionary<Type, Type> binderMap = [];

        foreach (Type strongType in strongTypes)
        {
            if (binderMap.ContainsKey(strongType))
            {
                continue;
            }

            // We validate binder support up-front so startup fails fast and predictably
            // instead of producing runtime binding failures for individual requests.
            if (!TryResolveBinderType(strongType, out Type? binderType))
            {
                throw new NotSupportedException($"No StrongOf ASP.NET Core binder is available for type '{strongType}'.");
            }

            binderMap.Add(strongType, binderType);
        }

        if (binderMap.Count == 0)
        {
            throw new ArgumentException("At least one supported StrongOf type must be provided.", nameof(strongTypes));
        }

        return binderMap;
    }

    /// <summary>
    /// Scans assemblies for concrete StrongOf types and builds a binder map for all discovered matches.
    /// </summary>
    /// <param name="assemblies">Assemblies to scan.</param>
    /// <returns>A dictionary mapping discovered model types to closed generic binder types.</returns>
    [RequiresUnreferencedCode("Assembly scanning can lose model types when trimming. Use explicit binder registrations. ASP.NET Core MVC does not support NativeAOT.")]
    [RequiresDynamicCode("Automatic binder registration constructs generic types at runtime. Use explicit binder mappings instead.")]
    internal static Dictionary<Type, Type> CreateBinderMapFromAssemblies(IEnumerable<Assembly> assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);

        Dictionary<Type, Type> binderMap = [];

        foreach (Assembly assembly in assemblies)
        {
            foreach (Type type in GetLoadableTypes(assembly))
            {
                // Keep the closed binder so we only walk the hierarchy and call MakeGenericType once.
                if (type.IsClass && !binderMap.ContainsKey(type) && TryResolveBinderType(type, out Type? binder))
                {
                    binderMap.Add(type, binder);
                }
            }
        }

        if (binderMap.Count == 0)
        {
            throw new ArgumentException("At least one supported StrongOf type must be provided.", nameof(assemblies));
        }

        return binderMap;
    }

    /// <summary>
    /// Returns the types of <paramref name="assembly"/> that could be loaded. A missing optional dependency
    /// must not prevent registration of the strong types that are available.
    /// </summary>
    /// <param name="assembly">The assembly to scan.</param>
    /// <returns>The loadable types.</returns>
    [RequiresUnreferencedCode("Assembly scanning can lose model types when trimming. Use explicit binder registrations. ASP.NET Core MVC does not support NativeAOT.")]
    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.OfType<Type>();
        }
    }

    /// <summary>
    /// Attempts to resolve the concrete binder type for a StrongOf model type.
    /// </summary>
    /// <param name="strongType">Concrete StrongOf model type.</param>
    /// <param name="binderType">Resolved closed binder type when successful.</param>
    /// <returns><see langword="true"/> when a supported binder was found.</returns>
    [RequiresDynamicCode("Automatic binder registration constructs generic types at runtime. Use explicit binder mappings instead.")]
    internal static bool TryResolveBinderType(Type strongType, [NotNullWhen(true)] out Type? binderType)
    {
        ArgumentNullException.ThrowIfNull(strongType);

        if (strongType.IsAbstract || strongType.ContainsGenericParameters)
        {
            binderType = null;
            return false;
        }

        Type? currentType = strongType;

        while (currentType is not null)
        {
            // StrongOf model types usually inherit from intermediate generic base classes
            // (for example StrongGuid<TStrong>). Walking the base chain lets us discover
            // the matching binder even when the concrete type does not expose generics itself.
            if (currentType.IsGenericType && s_binderDefinitions.TryGetValue(currentType.GetGenericTypeDefinition(), out Type? binderDefinition))
            {
                // A type deriving from another strong type (class AdminId : UserId) closes the base over
                // the parent type; such a binder would create the wrong type, and MakeGenericType would
                // throw for the violated constraint, so the type is not supported.
                if (currentType.GetGenericArguments()[0] != strongType)
                {
                    binderType = null;
                    return false;
                }

                binderType = binderDefinition.MakeGenericType(strongType);
                return true;
            }

            currentType = currentType.BaseType;
        }

        binderType = null;
        return false;
    }
}

/// <summary>
/// Extension methods for configuring <see cref="StrongOfModelBinderProvider"/> in ASP.NET Core MVC.
/// </summary>
public static class StrongOfMvcOptionsExtensions
{
    /// <summary>
    /// Adds a <see cref="StrongOfModelBinderProvider"/> to the MVC options with the specified binder mappings.
    /// </summary>
    /// <param name="options">The MVC options.</param>
    /// <param name="binderMap">A dictionary mapping strong types to their corresponding binder types.</param>
    /// <returns>The MVC options for further chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddControllers(options =>
    /// {
    ///     options.AddStrongOfModelBinderProvider(new Dictionary&lt;Type, Type&gt;
    ///     {
    ///         { typeof(UserId), typeof(StrongGuidBinder&lt;UserId&gt;) },
    ///         { typeof(Email), typeof(StrongStringBinder&lt;Email&gt;) },
    ///     });
    /// });
    /// </code>
    /// </example>
    public static MvcOptions AddStrongOfModelBinderProvider(this MvcOptions options, Dictionary<Type, Type> binderMap)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(binderMap);

        options.ModelBinderProviders.Insert(0, new StrongOfModelBinderProvider(binderMap));
        return options;
    }

    /// <summary>
    /// Adds a <see cref="StrongOfModelBinderProvider"/> to the MVC options and automatically
    /// resolves the required binder types for the provided StrongOf model types.
    /// </summary>
    /// <param name="options">The MVC options.</param>
    /// <param name="strongTypes">The concrete StrongOf model types to register.</param>
    /// <returns>The MVC options for further chaining.</returns>
    [RequiresDynamicCode("Automatic binder registration constructs generic types at runtime. Use explicit binder mappings instead.")]
    public static MvcOptions AddStrongOfModelBinderProvider(this MvcOptions options, params Type[] strongTypes)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(strongTypes);

        return options.AddStrongOfModelBinderProvider(StrongOfModelBinderProvider.CreateBinderMap(strongTypes));
    }

    /// <summary>
    /// Adds a <see cref="StrongOfModelBinderProvider"/> to the MVC options and automatically
    /// resolves binders for all supported StrongOf model types discovered in the provided assemblies.
    /// </summary>
    /// <param name="options">The MVC options.</param>
    /// <param name="assemblies">Assemblies to scan for concrete StrongOf types.</param>
    /// <returns>The MVC options for further chaining.</returns>
    [RequiresUnreferencedCode("Assembly scanning can lose model types when trimming. Use explicit binder registrations. ASP.NET Core MVC does not support NativeAOT.")]
    [RequiresDynamicCode("Automatic binder registration constructs generic types at runtime. Use explicit binder mappings instead.")]
    public static MvcOptions AddStrongOfModelBinderProviderFromAssemblies(this MvcOptions options, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(assemblies);

        return options.AddStrongOfModelBinderProvider(StrongOfModelBinderProvider.CreateBinderMapFromAssemblies(assemblies));
    }
}
