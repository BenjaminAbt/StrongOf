// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using StrongOf.SourceGeneration;
using Xunit;

namespace StrongOf.UnitTests.Generated;

public sealed class StrongOfSourceGeneratorDiagnosticsTests
{
    [Theory]
    [InlineData("StrongGuid")]
    [InlineData("Strong<System.Guid>")]
    [InlineData("Strong(typeof(System.Guid))")]
    public void GenericClass_ReportsStrong005(string marker)
    {
        string source = $$"""
                          using StrongOf.SourceGeneration;
                          namespace Demo;
                          [{{marker}}]
                          public partial class UserId<T>;
                          """;

        ImmutableArray<Diagnostic> diagnostics = RunGenerator(source);

        Diagnostic diagnostic = Assert.Single(diagnostics.Where(static d => string.Equals(d.Id, "STRONG005", StringComparison.Ordinal)));
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void MultiplePrimitiveMarkers_ReportStrong004ExactlyOnce()
    {
        const string source = """
                              using StrongOf.SourceGeneration;

                              namespace Demo;

                              [StrongGuid]
                              [StrongString]
                              public partial class UserId;
                              """;

        ImmutableArray<Diagnostic> diagnostics = RunGenerator(source);

        Diagnostic diagnostic = Assert.Single(diagnostics.Where(static d => string.Equals(d.Id, "STRONG004", StringComparison.Ordinal)));
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void GenericAndTypeofMarkers_ReportStrong004ExactlyOnce()
    {
        const string source = """
                              using System;
                              using StrongOf.SourceGeneration;

                              namespace Demo;

                              [Strong<Guid>]
                              [Strong(typeof(Guid))]
                              public partial class UserId;
                              """;

        ImmutableArray<Diagnostic> diagnostics = RunGenerator(source);

        Diagnostic diagnostic = Assert.Single(diagnostics.Where(static d => string.Equals(d.Id, "STRONG004", StringComparison.Ordinal)));
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void SingleMarker_DoesNotReportStrong004()
    {
        const string source = """
                              using StrongOf.SourceGeneration;

                              namespace Demo;

                              [StrongGuid]
                              public partial class UserId;
                              """;

        ImmutableArray<Diagnostic> diagnostics = RunGenerator(source);

        Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "STRONG004", StringComparison.Ordinal));
        Assert.DoesNotContain(diagnostics, static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("bool")]
    [InlineData("char")]
    [InlineData("decimal")]
    [InlineData("double")]
    [InlineData("int")]
    [InlineData("long")]
    [InlineData("string")]
    [InlineData("System.Guid")]
    [InlineData("System.DateTime")]
    [InlineData("System.DateTimeOffset")]
    [InlineData("System.TimeSpan")]
    public void BothMarkerFormsGenerateConstructibleTypes(string primitive)
    {
        string source = $$"""
            using StrongOf.SourceGeneration;
            [Strong<{{primitive}}>]
            public partial class GenericValue;
            [Strong(typeof({{primitive}}))]
            public partial class TypeofValue;
            public static class Consumer
            {
                public static (GenericValue, TypeofValue) Wrap({{primitive}} value) =>
                    (new GenericValue(value), new TypeofValue(value));
            }
            """;
        Assert.DoesNotContain(RunGenerator(source), static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public async Task ComparisonAnalyzerRejectsOnlyIncompatibleStrongOperands()
    {
        const string source = """
            using StrongOf;
            using StrongOf.SourceGeneration;
            using System;
            [StrongGuid] public partial class EntityId;
            [StrongGuid] public partial class TenantId;
            public sealed class HandWritten(int value) : StrongInt32<HandWritten>(value), IStrongOf<int, HandWritten>
            {
                public static HandWritten Create(int value) => new(value);
                public static bool operator ==(HandWritten a, object b) => false;
                public static bool operator !=(HandWritten a, object b) => true;
            }
            public sealed class Other
            {
                public static bool operator ==(Other a, object b) => false;
                public static bool operator !=(Other a, object b) => true;
            }
            public class Comparison
            {
                public static void Check(EntityId a, TenantId b, HandWritten c, object o, Guid guid, int n)
                {
                    _ = a == b;
                    _ = b != a;
                    _ = a < b;
                    _ = a > b;
                    _ = c <= b;
                    _ = b >= c;
                    _ = a == new EntityId(guid);
                    _ = c == new HandWritten(1);
                    _ = a == guid;
                    _ = a == null;
                    _ = a == o;
                    _ = a == (object)b;
                    _ = a == "unrelated";
                    _ = new Other() == a;
                    _ = o == a;
                    _ = n + 1;
                    _ = n == 1;
                }
            }
            """;
        CancellationToken token = TestContext.Current.CancellationToken;
        GeneratorDriver driver = CSharpGeneratorDriver.Create([CreateSourceGenerator()], parseOptions: CreateParseOptions());
        _ = driver.RunGeneratorsAndUpdateCompilation(CreateCompilation(source), out Compilation output, out _, token);
        Assert.DoesNotContain(output.GetDiagnostics(token), static d => d.Severity == DiagnosticSeverity.Error);
        DiagnosticAnalyzer analyzer = new global::StrongOf.SourceGenerators.StrongOfComparisonAnalyzer();
        ImmutableArray<Diagnostic> diagnostics = await output.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync(token);
        Assert.Equal(["a == b", "b != a", "a < b", "a > b", "c <= b", "b >= c"],
            diagnostics.OrderBy(static d => d.Location.SourceSpan.Start).Select(d => source.Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length)), StringComparer.Ordinal);
        Assert.All(diagnostics, static d =>
        {
            Assert.Equal("STRONG007", d.Id);
            Assert.Equal(DiagnosticSeverity.Error, d.Severity);
        });

        CSharpCompilation unrelated = CSharpCompilation.Create("Unrelated");
        Assert.Empty(await unrelated.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync(token));
    }

    private static ImmutableArray<Diagnostic> RunGenerator(string source)
    {
        CSharpCompilation compilation = CreateCompilation(source);
        ISourceGenerator sourceGenerator = CreateSourceGenerator();
        CSharpParseOptions parseOptions = CreateParseOptions();
        CSharpGeneratorDriver generatorDriver = CSharpGeneratorDriver.Create(
            generators: [sourceGenerator],
            parseOptions: parseOptions);

        GeneratorDriver _ = generatorDriver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out Compilation outputCompilation,
            out ImmutableArray<Diagnostic> generatorDiagnostics,
            cancellationToken: TestContext.Current.CancellationToken);

        return generatorDiagnostics.AddRange(outputCompilation.GetDiagnostics(TestContext.Current.CancellationToken));
    }

    private static ISourceGenerator CreateSourceGenerator()
    {
        return new global::StrongOf.SourceGenerators.StrongOfGenerator().AsSourceGenerator();
    }

    private static CSharpCompilation CreateCompilation(string source)
    {
        CSharpParseOptions parseOptions = CreateParseOptions();
        SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            parseOptions,
            cancellationToken: TestContext.Current.CancellationToken);
        CSharpCompilationOptions compilationOptions = new(OutputKind.DynamicallyLinkedLibrary);

        return CSharpCompilation.Create(
            assemblyName: "StrongOf.SourceGenerators.DiagnosticTests",
            syntaxTrees: [syntaxTree],
            references: CreateMetadataReferences(),
            options: compilationOptions);
    }

    private static CSharpParseOptions CreateParseOptions()
        => CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);

    private static ImmutableArray<MetadataReference> CreateMetadataReferences()
    {
        object? trustedPlatformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES");
        Assert.NotNull(trustedPlatformAssemblies);

        string platformAssemblyPaths = (string)trustedPlatformAssemblies;
        string[] splitPaths = platformAssemblyPaths.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        HashSet<string> referencePaths = new(StringComparer.OrdinalIgnoreCase);
        foreach (string path in splitPaths)
        {
            referencePaths.Add(path);
        }

        referencePaths.Add(typeof(IStrongOf).Assembly.Location);
        referencePaths.Add(typeof(StrongAttribute<>).Assembly.Location);

        ImmutableArray<MetadataReference>.Builder references = ImmutableArray.CreateBuilder<MetadataReference>(referencePaths.Count);
        foreach (string referencePath in referencePaths)
        {
            references.Add(MetadataReference.CreateFromFile(referencePath));
        }

        return references.ToImmutable();
    }

    [Theory]
    [InlineData("[StrongGuid] public class Id;", "STRONG001")]
    [InlineData("public class Parent { [StrongGuid] public partial class Id; }", "STRONG002")]
    [InlineData("[Strong<short>] public partial class Id;", "STRONG003")]
    [InlineData("[Strong<int[]>] public partial class Id;", "STRONG003")]
    [InlineData("[Strong<System.Nullable<int>>] public partial class Id;", "STRONG003")]
    [InlineData("public class Outer { public class Guid; } [Strong<Outer.Guid>] public partial class Id;", "STRONG003")]
    [InlineData("public class Guid; [Strong<Guid>] public partial class Id;", "STRONG003")]
    [InlineData("namespace Other.System { public class Guid; } [Strong<Other.System.Guid>] public partial class Id;", "STRONG003")]
    [InlineData("[Strong(typeof(short))] public partial class Id;", "STRONG003")]
    [InlineData("[StrongGuid] public partial record Id;", "STRONG006")]
    [InlineData("[StrongGuid] public static partial class Id;", "STRONG006")]
    [InlineData("[StrongGuid] public abstract partial class Id;", "STRONG006")]
    [InlineData("[StrongGuid] file partial class Id;", "STRONG006")]
    public void InvalidDeclarationReportsSpecificDiagnostic(string declaration, string expectedId)
    {
        ImmutableArray<Diagnostic> diagnostics = RunGenerator("using StrongOf.SourceGeneration; " + declaration);
        Assert.Contains(diagnostics, d => string.Equals(d.Id, expectedId, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("[Strong<Gud>] public partial class Id;")]
    [InlineData("[Strong(typeof(Gud))] public partial class Id;")]
    public void UnresolvedTargetTypeReportsOnlyCompilerError(string declaration)
    {
        ImmutableArray<Diagnostic> diagnostics = RunGenerator("using StrongOf.SourceGeneration; " + declaration);

        Assert.Contains(diagnostics, static d => string.Equals(d.Id, "CS0246", StringComparison.Ordinal));
        Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "STRONG003", StringComparison.Ordinal));
    }

    [Fact]
    public void KeywordIdentifiersAreEscapedInGeneratedSource()
    {
        string source = """
            using StrongOf.SourceGeneration;
            namespace @event.Ids;
            [StrongGuid]
            public partial class @class;
            public static class Consumer
            {
                public static @class Wrap(System.Guid value) => @class.Create(value);
            }
            """;

        Assert.DoesNotContain(RunGenerator(source), static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void TypeNamesDifferingOnlyInCaseGenerateSeparateFiles()
    {
        string source = """
            using StrongOf.SourceGeneration;
            namespace Demo;
            [StrongGuid]
            public partial class UserId;
            [StrongInt32]
            public partial class USERID;
            public static class Consumer
            {
                public static (UserId, USERID) Wrap(System.Guid id, int number) => (UserId.Create(id), USERID.Create(number));
            }
            """;

        Assert.DoesNotContain(RunGenerator(source), static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void SimilarAttributeNamesDoNotConflictWithMarkers()
    {
        const string source = """
            using StrongOf.SourceGeneration;
            namespace StrongOf.SourceGeneration
            {
                public class Outer { public class StrongInt32Attribute : System.Attribute; }
            }
            namespace Other.SourceGeneration { public class StrongInt32Attribute : System.Attribute; }
            namespace Other.StrongOf.SourceGeneration { public class StrongInt32Attribute : System.Attribute; }
            [Outer.StrongInt32, Other.SourceGeneration.StrongInt32, Other.StrongOf.SourceGeneration.StrongInt32, StrongGuid]
            public partial class Id;
            """;

        Assert.DoesNotContain(RunGenerator(source), static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void MissingAttributeDoesNotPreventValidMarkerGeneration()
    {
        const string source = """
            using StrongOf.SourceGeneration;
            [Missing, StrongGuid] public partial class Id;
            public static class Consumer { public static Id New() => Id.Create(System.Guid.Empty); }
            """;

        ImmutableArray<Diagnostic> diagnostics = RunGenerator(source);
        Assert.Contains(diagnostics, static d => string.Equals(d.Id, "CS0246", StringComparison.Ordinal));
        Assert.DoesNotContain(diagnostics, static d => d.Id is "STRONG004" or "CS0117" or "CS8785");
    }

    [Fact]
    public void UnrelatedAttributesDoNotCountAsStrongMarkers()
    {
        const string source = """
            using StrongOf.SourceGeneration;
            namespace StrongOf.SourceGeneration { public class ExtraAttribute : System.Attribute; }
            [System.Serializable, Extra, StrongGuid] public partial class Id;
            """;
        Assert.DoesNotContain(RunGenerator(source), static d => d.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("[Strong] public partial class Id;")]
    [InlineData("[Strong(null)] public partial class Id;")]
    [InlineData("[Strong(\"bad\")] public partial class Id;")]
    public void IncompleteTypeofAttributeDoesNotCrashGenerator(string declaration)
    {
        ImmutableArray<Diagnostic> diagnostics = RunGenerator("using StrongOf.SourceGeneration; " + declaration);
        Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "CS8785", StringComparison.Ordinal));
        Assert.DoesNotContain(diagnostics, static d => d.Id.StartsWith("STRONG", StringComparison.Ordinal));
    }

    [Fact]
    public void RuntimeMarkerExposesPrimitiveType()
    {
        Assert.Equal(typeof(int), new StrongAttribute(typeof(int)).TargetType);
    }
}
