namespace Primify.Generator.Tests.Generator;

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Primify.Attributes;

/// <summary>
/// Runs <see cref="Primify.Generators.PrimifyGenerator"/> over an in-memory consumer compilation and
/// returns everything the assertions need: the post-generator diagnostics and the emitted sources.
/// Each call owns its compilation, so tests never share state.
/// </summary>
internal static class GeneratorHarness
{
    private static readonly ImmutableArray<MetadataReference> PlatformReferences = CreatePlatformReferences();

    public static GeneratorOutput Generate(string code, params MetadataReference[] extraReferences)
    {
        var compilation = CSharpCompilation.Create(
            "primify_test",
            [CSharpSyntaxTree.ParseText(code)],
            PlatformReferences.AddRange(extraReferences),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var driver = CSharpGeneratorDriver.Create(new Primify.Generators.PrimifyGenerator().AsSourceGenerator());
        var runResult = driver
            .RunGeneratorsAndUpdateCompilation(compilation, out var generatedCompilation, out var generatorDiagnostics)
            .GetRunResult();

        return new GeneratorOutput(
            generatedCompilation.GetDiagnostics().AddRange(generatorDiagnostics),
            runResult.Results.IsEmpty ? [] : runResult.Results[0].GeneratedSources);
    }

    private static ImmutableArray<MetadataReference> CreatePlatformReferences()
    {
        var references = ImmutableArray.CreateBuilder<MetadataReference>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var platformAssemblies = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES");
        if (platformAssemblies is null)
        {
            return references.ToImmutable();
        }

        foreach (var path in platformAssemblies.Split(Path.PathSeparator))
        {
            var name = Path.GetFileNameWithoutExtension(path);

            // Model a consumer that references no serializer package by default, and keep this
            // project's own wrappers out of the compilation under test.
            if (name.StartsWith("LiteDB", StringComparison.Ordinal) ||
                name.StartsWith("Newtonsoft", StringComparison.Ordinal) ||
                name.StartsWith("Primify.Tests", StringComparison.Ordinal) ||
                !seen.Add(path))
            {
                continue;
            }

            references.Add(MetadataReference.CreateFromFile(path));
        }

        var primifyPath = typeof(PrimifyAttribute<>).Assembly.Location;
        if (seen.Add(primifyPath))
        {
            references.Add(MetadataReference.CreateFromFile(primifyPath));
        }

        return references.ToImmutable();
    }
}

internal sealed record GeneratorOutput(
    ImmutableArray<Diagnostic> Diagnostics,
    ImmutableArray<GeneratedSourceResult> Sources)
{
    public string GeneratedText => string.Join("\n", Sources.Select(static source => source.SourceText.ToString()));

    public bool HasErrors => Diagnostics.Any(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

    public bool HasDiagnostic(string id) => Diagnostics.Any(diagnostic => diagnostic.Id == id);

    public string? DiagnosticMessage(string id) =>
        Diagnostics.FirstOrDefault(diagnostic => diagnostic.Id == id)?.GetMessage();
}
