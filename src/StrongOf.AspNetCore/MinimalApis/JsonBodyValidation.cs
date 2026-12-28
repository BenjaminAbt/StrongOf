// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace StrongOf.AspNetCore.MinimalApis;

/// <summary>
/// Uses the HTTP serializer's contract so ignored members, service parameters and framework
/// objects are never scanned. A plan is shared by requests to the same endpoint.
/// </summary>
internal sealed class JsonBodyValidation
{
    private readonly List<Member> _members = [];
    private JsonBodyValidation? _element;
    private JsonBodyValidation? _key;
    private bool _recursive;

    public static JsonBodyValidation? Create(Type type, IServiceProvider services)
    {
        JsonSerializerOptions options = services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
        return Build(type, options, new Dictionary<Type, JsonBodyValidation>());
    }

    private static JsonBodyValidation? Build(Type type, JsonSerializerOptions options, Dictionary<Type, JsonBodyValidation> ancestors)
    {
        bool validatable = typeof(IValidatable).IsAssignableFrom(type);
        if (typeof(IStrongOf).IsAssignableFrom(type))
        {
            return validatable ? new JsonBodyValidation() : null;
        }

        if (ancestors.TryGetValue(type, out JsonBodyValidation? existing))
        {
            existing._recursive = true;
            return existing;
        }

        JsonTypeInfo contract = options.GetTypeInfo(type);
        JsonBodyValidation plan = new();
        ancestors.Add(type, plan);
        // Streaming request bodies cannot be enumerated synchronously before the handler.
        if (contract.ElementType is Type element && typeof(IEnumerable).IsAssignableFrom(type))
        {
            plan._element = Build(element, options, ancestors);
            if (contract.KeyType is Type key)
            {
                plan._key = Build(key, options, ancestors);
            }
        }

        foreach (JsonPropertyInfo property in contract.Properties)
        {
            if (property.Get is not null && Build(property.PropertyType, options, ancestors) is { } child)
            {
                plan._members.Add(new Member("." + property.Name, property.Get, child));
            }
        }

        ancestors.Remove(type);
        return validatable || plan._members.Count > 0 || plan._element is not null || plan._key is not null ? plan : null;
    }

    public void Validate(object? value, string prefix, ref Dictionary<string, string[]>? errors,
        HashSet<object>? ancestors = null, string suffix = "", int index = -1)
    {
        if (value is null)
        {
            return;
        }

        // Valid leaves are the common case. Build their full path only for an error.
        if (value is IStrongOf)
        {
            IValidatable leaf = (IValidatable)value;
            if (!leaf.IsValidFormat())
            {
                StrongOfValidationFilter.AddError(leaf, FormatPath(prefix, suffix, index), ref errors);
            }
            return;
        }

        if (_recursive)
        {
            ancestors ??= new HashSet<object>(ReferenceEqualityComparer.Instance);
            if (!ancestors.Add(value))
            {
                return;
            }
        }

        string path = FormatPath(prefix, suffix, index);
        if (value is IValidatable validatable && !validatable.IsValidFormat())
        {
            StrongOfValidationFilter.AddError(validatable, path, ref errors);
        }

        foreach (Member member in _members)
        {
            member.Plan.Validate(member.Get(value), path, ref errors, ancestors, member.Suffix);
        }

        int position = 0;
        if (value is IDictionary dictionary)
        {
            foreach (DictionaryEntry item in dictionary)
            {
                _key?.Validate(item.Key, path, ref errors, ancestors, ".key", position);
                _element?.Validate(item.Value, path, ref errors, ancestors, index: position);
                position++;
            }
        }
        else if (_element is not null)
        {
            foreach (object? item in (IEnumerable)value)
            {
                _element.Validate(item, path, ref errors, ancestors, index: position++);
            }
        }

        if (_recursive)
        {
            ancestors!.Remove(value);
        }
    }

    private static string FormatPath(string prefix, string suffix, int index)
        => index < 0 ? prefix + suffix : $"{prefix}[{index}]{suffix}";

    private sealed record Member(string Suffix, Func<object, object?> Get, JsonBodyValidation Plan);
}
