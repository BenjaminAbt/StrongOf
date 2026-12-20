// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace StrongOf.SourceGenerators;

/// <summary>
/// Incremental source generator that turns
/// <code>
/// [StrongGuid] public partial class UserId;
/// </code>
/// into a fully-implemented strong type without any Expression-based fallback,
/// making the resulting type fully Native AOT and trim safe.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class StrongOfGenerator : IIncrementalGenerator
{
    private const string AttributeNamespace = "StrongOf.SourceGeneration";
    private const string GenericStrongAttributeName = "StrongAttribute`1";
    private const string TypeofStrongAttributeName = "StrongAttribute";
    private const string GeneratedFileSuffix = ".g.cs";
    private const string GeneratorName = "StrongOf.SourceGenerators";

    /// <summary>
    /// Version written into <c>[GeneratedCode]</c>; fixed per generator build, so output stays deterministic.
    /// </summary>
    private static readonly string s_generatorVersion =
        typeof(StrongOfGenerator).Assembly.GetName().Version!.ToString();

    /// <summary>
    /// Namespace display with keyword escaping (<c>@event.Ids</c>) and without the <c>global::</c> prefix.
    /// </summary>
    private static readonly SymbolDisplayFormat s_namespaceFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted);

    /// <summary>
    /// Namespace display without keyword escaping, because <c>@</c> is not a valid hint name character.
    /// </summary>
    private static readonly SymbolDisplayFormat s_hintNamespaceFormat = new(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces);

    /// <summary>
    /// Mapping table: marker attribute -> (base class name, fully-qualified primitive type).
    /// </summary>
    private static readonly (string AttributeName, string BaseTypeName, string PrimitiveType)[] s_kinds =
    [
        ("StrongBooleanAttribute",        "StrongBoolean",        "global::System.Boolean"),
        ("StrongCharAttribute",           "StrongChar",           "global::System.Char"),
        ("StrongDateTimeAttribute",       "StrongDateTime",       "global::System.DateTime"),
        ("StrongDateTimeOffsetAttribute", "StrongDateTimeOffset", "global::System.DateTimeOffset"),
        ("StrongDecimalAttribute",        "StrongDecimal",        "global::System.Decimal"),
        ("StrongDoubleAttribute",         "StrongDouble",         "global::System.Double"),
        ("StrongGuidAttribute",           "StrongGuid",           "global::System.Guid"),
        ("StrongInt32Attribute",          "StrongInt32",          "global::System.Int32"),
        ("StrongInt64Attribute",          "StrongInt64",          "global::System.Int64"),
        ("StrongStringAttribute",         "StrongString",         "global::System.String"),
        ("StrongTimeSpanAttribute",       "StrongTimeSpan",       "global::System.TimeSpan"),
    ];

    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Build one dedicated incremental pipeline per marker attribute. We copy tuple values
        // into locals to avoid closure-capture pitfalls across loop iterations.
        foreach ((string attributeName, string baseTypeName, string primitiveType) in s_kinds)
        {
            string baseType = baseTypeName;
            string primitive = primitiveType;

            Register(context, context.SyntaxProvider.ForAttributeWithMetadataName(
                AttributeNamespace + "." + attributeName,
                static (node, _) => IsCandidate(node),
                (ctx, ct) => ToTarget(ctx, baseType, primitive, ct)));
        }

        // Generic syntax: [Strong<TTarget>]
        Register(context, context.SyntaxProvider.ForAttributeWithMetadataName(
            AttributeNamespace + "." + GenericStrongAttributeName,
            static (node, _) => IsCandidate(node),
            static (ctx, ct) => ToGenericTarget(ctx, ct)));

        // Runtime-type syntax: [Strong(typeof(TTarget))]
        Register(context, context.SyntaxProvider.ForAttributeWithMetadataName(
            AttributeNamespace + "." + TypeofStrongAttributeName,
            static (node, _) => IsCandidate(node),
            static (ctx, ct) => ToTypeofTarget(ctx, ct)));
    }

    /// <summary>
    /// Records are accepted by the syntax filter so that they get a diagnostic instead of being ignored silently.
    /// </summary>
    private static bool IsCandidate(SyntaxNode node)
        => node is ClassDeclarationSyntax or RecordDeclarationSyntax;

    private static void Register(IncrementalGeneratorInitializationContext context, IncrementalValuesProvider<TargetType?> targets)
    {
        IncrementalValuesProvider<TargetType> validTargets = targets
            .Where(static t => t is not null)
            .Select(static (t, _) => t!.Value);

        context.RegisterSourceOutput(validTargets, static (spc, target) => Emit(spc, target));
    }

    /// <summary>
    /// Creates a generation target for primitive-specific marker attributes such as
    /// <c>[StrongGuid]</c> or <c>[StrongString]</c>.
    /// </summary>
    /// <param name="context">Current generator attribute context.</param>
    /// <param name="baseTypeName">StrongOf base type to inherit from.</param>
    /// <param name="primitiveType">Fully-qualified primitive CLR type name.</param>
    /// <param name="cancellationToken">Cancellation token for cooperative cancellation.</param>
    /// <returns>A generation or diagnostic target, or <see langword="null"/> when another pipeline handles the declaration.</returns>
    private static TargetType? ToTarget(
        GeneratorAttributeSyntaxContext context,
        string baseTypeName,
        string primitiveType,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (TryResolveMultipleMarkerTarget(context, out TargetType? multipleMarkerTarget))
        {
            return multipleMarkerTarget;
        }

        return CreateTarget(context, baseTypeName, primitiveType);
    }

    /// <summary>
    /// Creates a generation target for the generic marker syntax <c>[Strong&lt;TTarget&gt;]</c>.
    /// </summary>
    /// <param name="context">Current generator attribute context.</param>
    /// <param name="cancellationToken">Cancellation token for cooperative cancellation.</param>
    /// <returns>A generation or diagnostic target, or <see langword="null"/> when the declaration cannot be processed.</returns>
    private static TargetType? ToGenericTarget(
        GeneratorAttributeSyntaxContext context,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (TryResolveMultipleMarkerTarget(context, out TargetType? multipleMarkerTarget))
        {
            return multipleMarkerTarget;
        }

        // ForAttributeWithMetadataName matched StrongAttribute`1, so there is
        // at least one matching attribute and its class has one type argument.
        return CreateTarget(context, context.Attributes[0].AttributeClass!.TypeArguments[0]);
    }

    /// <summary>
    /// Creates a generation target for runtime-type marker syntax <c>[Strong(typeof(TTarget))]</c>.
    /// </summary>
    /// <param name="context">Current generator attribute context.</param>
    /// <param name="cancellationToken">Cancellation token for cooperative cancellation.</param>
    /// <returns>A generation or diagnostic target, or <see langword="null"/> when the declaration cannot be processed.</returns>
    private static TargetType? ToTypeofTarget(
        GeneratorAttributeSyntaxContext context,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (TryResolveMultipleMarkerTarget(context, out TargetType? multipleMarkerTarget))
        {
            return multipleMarkerTarget;
        }

        AttributeData attribute = context.Attributes[0];
        if (attribute.ConstructorArguments.Length != 1 || attribute.ConstructorArguments[0].Value is not ITypeSymbol targetType)
        {
            return null;
        }

        return CreateTarget(context, targetType);
    }

    /// <summary>
    /// Maps the target type of a <c>[Strong&lt;T&gt;]</c> / <c>[Strong(typeof(T))]</c> marker and creates the target.
    /// </summary>
    private static TargetType? CreateTarget(GeneratorAttributeSyntaxContext context, ITypeSymbol targetType)
    {
        // An unresolved type already produces a compiler error (CS0246); a second, misleading
        // "unsupported type" diagnostic would only add noise.
        if (targetType.TypeKind == TypeKind.Error)
        {
            return null;
        }

        if (!TryMapTargetType(targetType, out string baseTypeName, out string primitiveType))
        {
            return CreateDiagnosticTarget(
                context,
                DiagnosticKind.UnsupportedTargetType,
                targetType.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat));
        }

        return CreateTarget(context, baseTypeName, primitiveType);
    }

    /// <summary>
    /// Validates the annotated declaration and creates either a generation target or a diagnostic target.
    /// </summary>
    private static TargetType CreateTarget(GeneratorAttributeSyntaxContext context, string baseTypeName, string primitiveType)
    {
        INamedTypeSymbol typeSymbol = (INamedTypeSymbol)context.TargetSymbol;
        TypeDeclarationSyntax declaration = (TypeDeclarationSyntax)context.TargetNode;

        DiagnosticKind diagnostic = GetDeclarationDiagnostic(typeSymbol, declaration);
        if (diagnostic != DiagnosticKind.None)
        {
            return CreateDiagnosticTarget(context, diagnostic, typeSymbol.Name);
        }

        // Valid targets carry no location: edits elsewhere in the file then leave the model
        // unchanged, so the cached output is reused instead of being regenerated.
        return new TargetType(
            Identifier: declaration.Identifier.Text,
            Namespace: typeSymbol.ContainingNamespace.IsGlobalNamespace
                ? null
                : typeSymbol.ContainingNamespace.ToDisplayString(s_namespaceFormat),
            HintName: GetHintName(typeSymbol),
            BaseTypeName: baseTypeName,
            PrimitiveType: primitiveType,
            Diagnostic: null);
    }

    /// <summary>
    /// Returns the first declaration problem, in the order the diagnostics have always been reported.
    /// </summary>
    private static DiagnosticKind GetDeclarationDiagnostic(INamedTypeSymbol typeSymbol, TypeDeclarationSyntax declaration)
    {
        if (typeSymbol.ContainingType is not null)
        {
            return DiagnosticKind.Nested;
        }

        if (typeSymbol.Arity != 0)
        {
            return DiagnosticKind.Generic;
        }

        // The generated part is a class with a primary constructor and a Create factory calling it,
        // which cannot extend records, static, abstract or file-local classes.
        if (typeSymbol.IsRecord || typeSymbol.IsStatic || typeSymbol.IsAbstract || typeSymbol.IsFileLocal)
        {
            return DiagnosticKind.UnsupportedClassKind;
        }

        // SyntaxTokenList.Any(SyntaxKind) scans the modifiers without allocating.
        if (!declaration.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return DiagnosticKind.MustBePartial;
        }

        return DiagnosticKind.None;
    }

    private static TargetType CreateDiagnosticTarget(GeneratorAttributeSyntaxContext context, DiagnosticKind kind, string argument)
    {
        TypeDeclarationSyntax declaration = (TypeDeclarationSyntax)context.TargetNode;
        return new TargetType(
            Identifier: string.Empty,
            Namespace: null,
            HintName: string.Empty,
            BaseTypeName: string.Empty,
            PrimitiveType: string.Empty,
            Diagnostic: new DiagnosticInfo(kind, argument, LocationInfo.From(declaration.Identifier)));
    }

    /// <summary>
    /// Builds a unique hint name. Roslyn compares hint names case-insensitively while C# names are
    /// case-sensitive, so a hash of the exact name keeps types like <c>UserId</c> and <c>USERID</c> apart.
    /// </summary>
    private static string GetHintName(INamedTypeSymbol typeSymbol)
    {
        string fullName = typeSymbol.ContainingNamespace.IsGlobalNamespace
            ? typeSymbol.MetadataName
            : typeSymbol.ContainingNamespace.ToDisplayString(s_hintNamespaceFormat) + "." + typeSymbol.MetadataName;

        // FNV-1a: stable across processes and platforms, unlike string.GetHashCode().
        uint hash = 2166136261;
        foreach (char c in fullName)
        {
            hash = unchecked((hash ^ c) * 16777619);
        }

        return fullName + "." + hash.ToString("x8", CultureInfo.InvariantCulture) + GeneratedFileSuffix;
    }

    /// <summary>
    /// Maps a target CLR type symbol to the corresponding StrongOf base type metadata.
    /// </summary>
    /// <param name="type">Type symbol declared by the marker attribute.</param>
    /// <param name="baseTypeName">Resolved StrongOf base type name.</param>
    /// <param name="primitiveType">Fully-qualified primitive CLR type name.</param>
    /// <returns><see langword="true"/> when mapping is supported; otherwise <see langword="false"/>.</returns>
    private static bool TryMapTargetType(ITypeSymbol type, out string baseTypeName, out string primitiveType)
    {
        // SpecialType checks are the cheapest branch for CLR primitives.
        (baseTypeName, primitiveType) = type.SpecialType switch
        {
            SpecialType.System_Boolean => ("StrongBoolean", "global::System.Boolean"),
            SpecialType.System_Char => ("StrongChar", "global::System.Char"),
            SpecialType.System_Decimal => ("StrongDecimal", "global::System.Decimal"),
            SpecialType.System_Double => ("StrongDouble", "global::System.Double"),
            SpecialType.System_Int32 => ("StrongInt32", "global::System.Int32"),
            SpecialType.System_Int64 => ("StrongInt64", "global::System.Int64"),
            SpecialType.System_String => ("StrongString", "global::System.String"),
            SpecialType.System_DateTime => ("StrongDateTime", "global::System.DateTime"),
            _ => (string.Empty, string.Empty),
        };

        if (baseTypeName.Length != 0)
        {
            return true;
        }

        // Guid/DateTimeOffset/TimeSpan have no SpecialType. Matching the symbol structurally avoids
        // allocating display strings on every transform.
        if (type is INamedTypeSymbol { Arity: 0, ContainingType: null } named
            && named.ContainingNamespace.Name == "System" && named.ContainingNamespace.ContainingNamespace.IsGlobalNamespace)
        {
            (baseTypeName, primitiveType) = named.Name switch
            {
                "Guid" => ("StrongGuid", "global::System.Guid"),
                "DateTimeOffset" => ("StrongDateTimeOffset", "global::System.DateTimeOffset"),
                "TimeSpan" => ("StrongTimeSpan", "global::System.TimeSpan"),
                _ => (string.Empty, string.Empty),
            };
        }

        return baseTypeName.Length != 0;
    }

    /// <summary>
    /// Resolves a diagnostic target that reports <c>STRONG004</c> when a class has multiple Strong markers.
    /// </summary>
    /// <param name="context">Current generator attribute context.</param>
    /// <param name="diagnosticTarget">Resulting diagnostic target, or <see langword="null"/> when another pipeline reports it.</param>
    /// <returns><see langword="true"/> when processing should stop for the current pipeline.</returns>
    private static bool TryResolveMultipleMarkerTarget(
        GeneratorAttributeSyntaxContext context,
        out TargetType? diagnosticTarget)
    {
        diagnosticTarget = null;

        INamedTypeSymbol typeSymbol = (INamedTypeSymbol)context.TargetSymbol;
        if (!HasMultipleStrongMarkers(typeSymbol, out string canonicalMarkerName))
        {
            return false;
        }

        string currentMarkerName = context.Attributes[0].AttributeClass!.MetadataName;
        if (string.CompareOrdinal(currentMarkerName, canonicalMarkerName) != 0)
        {
            // Another marker pipeline reports STRONG004 for this type.
            return true;
        }

        diagnosticTarget = CreateDiagnosticTarget(context, DiagnosticKind.MultipleMarkers, typeSymbol.Name);
        return true;
    }

    /// <summary>
    /// Checks whether a class declaration uses more than one Strong marker attribute.
    /// </summary>
    /// <param name="typeSymbol">Class symbol to inspect.</param>
    /// <param name="canonicalMarkerName">
    /// Lexicographically smallest marker name used as deterministic diagnostic owner.
    /// </param>
    /// <returns><see langword="true"/> when multiple Strong markers were found.</returns>
    private static bool HasMultipleStrongMarkers(INamedTypeSymbol typeSymbol, out string canonicalMarkerName)
    {
        canonicalMarkerName = string.Empty;
        ImmutableArray<AttributeData> attributes = typeSymbol.GetAttributes();
        if (attributes.Length < 2)
        {
            return false;
        }

        int markerCount = 0;

        foreach (AttributeData attribute in attributes)
        {
            // These are C# source attributes. Unresolved names are represented by error symbols.
            if (!TryGetStrongMarkerMetadataName(attribute.AttributeClass!, out string markerName))
            {
                continue;
            }

            markerCount++;
            // Pick one canonical reporter to avoid duplicate STRONG004 diagnostics from
            // concurrently running pipelines.
            if (canonicalMarkerName.Length == 0 || string.CompareOrdinal(markerName, canonicalMarkerName) < 0)
            {
                canonicalMarkerName = markerName;
            }
        }

        return markerCount > 1;
    }

    /// <summary>
    /// Tries to normalize any Strong marker attribute to its metadata name.
    /// </summary>
    /// <param name="attributeClass">Attribute symbol to inspect.</param>
    /// <param name="markerName">Resolved metadata name when successful.</param>
    /// <returns><see langword="true"/> when the attribute belongs to StrongOf markers.</returns>
    private static bool TryGetStrongMarkerMetadataName(INamedTypeSymbol attributeClass, out string markerName)
    {
        markerName = string.Empty;

        // Structural namespace check (StrongOf.SourceGeneration) without allocating a display string.
        INamespaceSymbol ns = attributeClass.ContainingNamespace;
        if (attributeClass.ContainingType is not null || ns.Name != "SourceGeneration"
            || ns.ContainingNamespace.Name != "StrongOf" || !ns.ContainingNamespace.ContainingNamespace.IsGlobalNamespace)
        {
            return false;
        }

        string metadataName = attributeClass.MetadataName;
        if (metadataName == GenericStrongAttributeName || metadataName == TypeofStrongAttributeName)
        {
            markerName = metadataName;
            return true;
        }

        foreach ((string attributeName, _, _) in s_kinds)
        {
            if (metadataName == attributeName)
            {
                markerName = metadataName;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Emits generated source for a validated target or reports diagnostics for invalid declarations.
    /// </summary>
    /// <param name="spc">Source production context used for diagnostics and output.</param>
    /// <param name="target">Resolved generation target.</param>
    private static void Emit(SourceProductionContext spc, TargetType target)
    {
        // Invalid declarations never produce partial output that could hide the real user-facing error.
        if (target.Diagnostic is DiagnosticInfo diagnostic)
        {
            spc.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.Get(diagnostic.Kind),
                diagnostic.Location.ToLocation(),
                diagnostic.Argument));
            return;
        }

        // '\n' instead of AppendLine keeps the output byte-identical across operating systems.
        StringBuilder sb = new(capacity: 1024);

        sb.Append("// <auto-generated/>\n");
        sb.Append("// Generated by StrongOf.SourceGenerators - do not edit by hand.\n");
        sb.Append("#nullable enable\n");
        sb.Append("#pragma warning disable CS1591\n\n");

        if (target.Namespace is not null)
        {
            sb.Append("namespace ").Append(target.Namespace).Append(";\n\n");
        }

        sb.Append("partial class ").Append(target.Identifier)
          .Append('(').Append(target.PrimitiveType).Append(" value)\n")
          .Append("    : global::StrongOf.").Append(target.BaseTypeName)
          .Append('<').Append(target.Identifier).Append(">(value), global::StrongOf.IStrongOf<")
          .Append(target.PrimitiveType).Append(", ").Append(target.Identifier).Append(">\n");

        sb.Append("{\n");
        sb.Append("    /// <summary>Creates a new <see cref=\"").Append(target.Identifier).Append("\" /> instance. Generated by StrongOf.SourceGenerators - AOT and trim safe.</summary>\n");
        sb.Append("    [global::System.CodeDom.Compiler.GeneratedCode(\"").Append(GeneratorName).Append("\", \"").Append(s_generatorVersion).Append("\")]\n");
        sb.Append("    [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]\n");
        sb.Append("    public static ").Append(target.Identifier)
          .Append(" Create(").Append(target.PrimitiveType).Append(" value) => new(value);\n");
        sb.Append("}\n");

        spc.AddSource(target.HintName, SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    /// <summary>
    /// Immutable, equatable intermediate representation of a class candidate discovered by the syntax provider.
    /// </summary>
    /// <remarks>
    /// Holds no symbols, syntax nodes or <see cref="Location"/> instances, so incremental caching works and
    /// old syntax trees are not kept alive. Either the generation fields or <see cref="Diagnostic"/> are set.
    /// </remarks>
    /// <param name="Identifier">Type identifier as written in source, including a leading <c>@</c> for keywords.</param>
    /// <param name="Namespace">Escaped containing namespace, or <see langword="null"/> for the global namespace.</param>
    /// <param name="HintName">Unique generated file name.</param>
    /// <param name="BaseTypeName">StrongOf base type to inherit from.</param>
    /// <param name="PrimitiveType">Fully-qualified primitive CLR type name.</param>
    /// <param name="Diagnostic">Diagnostic to report instead of generating source.</param>
    private readonly record struct TargetType(
        string Identifier,
        string? Namespace,
        string HintName,
        string BaseTypeName,
        string PrimitiveType,
        DiagnosticInfo? Diagnostic);

    /// <summary>
    /// Equatable description of a diagnostic to report.
    /// </summary>
    private readonly record struct DiagnosticInfo(DiagnosticKind Kind, string Argument, LocationInfo Location);

    /// <summary>
    /// Equatable replacement for <see cref="Location"/>, which compares by syntax tree identity.
    /// </summary>
    private readonly record struct LocationInfo(string FilePath, TextSpan Span, LinePositionSpan LineSpan)
    {
        public static LocationInfo From(SyntaxToken identifier)
        {
            SyntaxTree tree = identifier.SyntaxTree!;
            return new(tree.FilePath, identifier.Span, tree.GetLineSpan(identifier.Span).Span);
        }

        public Location ToLocation()
            => Location.Create(FilePath, Span, LineSpan);
    }

    private enum DiagnosticKind
    {
        None,
        MustBePartial,
        Nested,
        UnsupportedTargetType,
        MultipleMarkers,
        Generic,
        UnsupportedClassKind,
    }

    /// <summary>
    /// Centralized diagnostic descriptors emitted by the StrongOf source generator.
    /// </summary>
    private static class Diagnostics
    {
        public static readonly DiagnosticDescriptor MustBePartial = new(
            id: "STRONG001",
            title: "StrongOf marker requires partial class",
            messageFormat: "'{0}' must be declared 'partial' for the StrongOf source generator to extend it",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor NestedNotSupported = new(
            id: "STRONG002",
            title: "StrongOf marker not supported on nested types",
            messageFormat: "'{0}' is a nested type; the StrongOf source generator only supports top-level (non-nested) classes",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor UnsupportedStrongTargetType = new(
            id: "STRONG003",
            title: "Unsupported Strong target type",
            messageFormat: "Type '{0}' is not supported by [Strong<TTarget>] or [Strong(typeof(TTarget))]. Use one of: bool, char, DateTime, DateTimeOffset, decimal, double, Guid, int, long, string, TimeSpan.",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor MultipleStrongMarkersNotAllowed = new(
            id: "STRONG004",
            title: "Multiple Strong markers are not allowed",
            messageFormat: "'{0}' has multiple Strong markers. Apply exactly one marker attribute per class declaration.",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor GenericTypesNotSupported = new(
            id: "STRONG005",
            title: "StrongOf marker not supported on generic types",
            messageFormat: "'{0}' declares type parameters. StrongOf source generation requires a non-generic class.",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor UnsupportedClassKind = new(
            id: "STRONG006",
            title: "StrongOf marker requires a regular class",
            messageFormat: "'{0}' must be a non-static, non-abstract, non-file-local class; records are not supported by the StrongOf source generator",
            category: "StrongOf",
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static DiagnosticDescriptor Get(DiagnosticKind kind) => kind switch
        {
            DiagnosticKind.MustBePartial => MustBePartial,
            DiagnosticKind.Nested => NestedNotSupported,
            DiagnosticKind.UnsupportedTargetType => UnsupportedStrongTargetType,
            DiagnosticKind.MultipleMarkers => MultipleStrongMarkersNotAllowed,
            DiagnosticKind.Generic => GenericTypesNotSupported,
            _ => UnsupportedClassKind,
        };
    }
}
