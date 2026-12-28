// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace StrongOf.SourceGenerators;

/// <summary>Detects accidental use of the object comparison overload across strong types.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StrongOfComparisonAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor s_incompatible = new(
        "STRONG007", "Incompatible strong types in comparison",
        "Cannot compare strong types '{0}' and '{1}'", "StrongOf", DiagnosticSeverity.Error, isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [s_incompatible];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(static start =>
        {
            INamedTypeSymbol? strong = start.Compilation.GetTypeByMetadataName("StrongOf.StrongOf`2");
            if (strong is not null)
            {
                start.RegisterOperationAction(c => CheckComparison(c, strong), OperationKind.Binary);
            }
        });
    }

    private static void CheckComparison(OperationAnalysisContext context, INamedTypeSymbol strong)
    {
        IBinaryOperation operation = (IBinaryOperation)context.Operation;
        if (operation.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
            or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
            or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual)
            || operation.OperatorMethod is null
            || operation.OperatorMethod.Parameters[1].Type.SpecialType != SpecialType.System_Object
            || operation.RightOperand is not IConversionOperation { IsImplicit: true } conversion)
        {
            return;
        }

        // Compare the self arguments of StrongOf<TValue, TSelf>. A user-defined typed
        // operator, explicit object cast or primitive comparison remains intentional.
        ITypeSymbol? left = GetSelf(operation.OperatorMethod.ContainingType, strong);
        ITypeSymbol? right = GetSelf(conversion.Operand.Type, strong);
        if (left is not null && right is not null && !SymbolEqualityComparer.Default.Equals(left, right))
        {
            context.ReportDiagnostic(Diagnostic.Create(s_incompatible, operation.Syntax.GetLocation(), left, right));
        }
    }

    private static ITypeSymbol? GetSelf(ITypeSymbol? type, INamedTypeSymbol strong)
    {
        for (ITypeSymbol? current = type; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, strong))
            {
                return ((INamedTypeSymbol)current).TypeArguments[1];
            }
        }

        return null;
    }
}
