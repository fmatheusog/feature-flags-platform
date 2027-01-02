using System.Xml.Linq;

namespace FeatureFlags.Unit;

/// <summary>
/// Keeps the boundaries between the projects (docs/architecture.md).
///
/// The compiler refuses the use of a project that is not referenced. But adding the
/// reference takes one line, and then everything compiles. These tests make that line fail,
/// so that crossing a boundary is a decision, and not an accident.
/// </summary>
public sealed class ProjectBoundaryTests
{
    /// <summary>What each project may reference. A new project has to be added here.</summary>
    private static readonly Dictionary<string, string[]> Allowed = new(StringComparer.Ordinal)
    {
        ["Api"] = ["Data", "Evaluation"],
        ["Data"] = ["Evaluation"],
        ["Evaluation"] = [],
    };

    // A project that is not in the list also fails: its boundary has to be decided first.
    [Fact]
    public void Projects_reference_only_what_the_architecture_allows()
    {
        var projects = Directory.GetFiles(SourceFolder(), "*.csproj", SearchOption.AllDirectories);
        Assert.NotEmpty(projects);

        var forbidden =
            from project in projects
            let name = Path.GetFileNameWithoutExtension(project)
            from reference in XDocument.Load(project).Descendants("ProjectReference")
                // Visual Studio writes the path with the separator of Windows, and CI runs on Linux.
            let target = Path.GetFileNameWithoutExtension(((string)reference.Attribute("Include")!).Replace('\\', '/'))
            where !Allowed.GetValueOrDefault(name, []).Contains(target, StringComparer.Ordinal)
            select $"{name} -> {target}";

        Assert.Empty(forbidden);
        Assert.Empty(projects.Select(project => Path.GetFileNameWithoutExtension(project)).Except(Allowed.Keys));
    }

    // The evaluator decides what every user sees and has a twin in TypeScript (ADR 0006).
    // A package or a web framework would bring behavior, or I/O, that the twin does not have.
    [Fact]
    public void Evaluation_depends_on_nothing_but_the_runtime()
    {
        var project = XDocument.Load(Path.Combine(SourceFolder(), "Evaluation", "Evaluation.csproj"));

        Assert.Equal("Microsoft.NET.Sdk", (string?)project.Root!.Attribute("Sdk"));
        Assert.Empty(project.Descendants("PackageReference"));
        Assert.Empty(project.Descendants("FrameworkReference"));
        Assert.Empty(project.Descendants("Reference"));
    }

    /// <summary>Finds src from the folder of the compiled test, which changes with the build.</summary>
    private static string SourceFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "feature-flags-platform.slnx")))
            {
                return Path.Combine(folder.FullName, "src");
            }
        }

        throw new InvalidOperationException("The tests have to run from inside the repository.");
    }
}
