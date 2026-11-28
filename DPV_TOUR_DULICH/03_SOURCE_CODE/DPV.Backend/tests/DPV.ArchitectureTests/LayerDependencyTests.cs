using System.Reflection;
using System.Xml.Linq;

namespace DPV.ArchitectureTests;

/// <summary>
/// Infrastructure tests enforcing DPV Modular Monolith layer dependency boundaries
/// using .NET Reflection (assembly metadata) and csproj project/package graphs.
/// </summary>
public sealed class LayerDependencyTests
{
    private const string DomainAssemblyName = "DPV.Domain";
    private const string ApplicationAssemblyName = "DPV.Application";
    private const string InfrastructureAssemblyName = "DPV.Infrastructure";
    private const string ApiAssemblyName = "DPV_BACKEND";

    private static readonly string SolutionRoot = FindSolutionRoot();

    [Fact]
    public void Domain_Should_Not_Reference_Application_Infrastructure_Api_Or_MongoDb()
    {
        var assemblyRefs = GetAssemblyReferenceNames(DomainAssemblyName);
        var csprojRefs = GetCsprojProjectReferences("DPV.Domain/DPV.Domain.csproj");
        var packageRefs = GetCsprojPackageReferences("DPV.Domain/DPV.Domain.csproj");

        var allRefs = assemblyRefs.Concat(csprojRefs).ToList();

        Assert.DoesNotContain(ApplicationAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(InfrastructureAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(ApiAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(allRefs, r => r.StartsWith("MongoDB", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(packageRefs, p => p.StartsWith("MongoDB", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Api_Or_MongoDbDriver()
    {
        var assemblyRefs = GetAssemblyReferenceNames(ApplicationAssemblyName);
        var csprojRefs = GetCsprojProjectReferences("DPV.Application/DPV.Application.csproj");
        var packageRefs = GetCsprojPackageReferences("DPV.Application/DPV.Application.csproj");

        var allRefs = assemblyRefs.Concat(csprojRefs).ToList();

        Assert.Contains(DomainAssemblyName, csprojRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(InfrastructureAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(ApiAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(allRefs, r => r.StartsWith("MongoDB.Driver", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(packageRefs, p => p.StartsWith("MongoDB.Driver", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var assemblyRefs = GetAssemblyReferenceNames(InfrastructureAssemblyName);
        var csprojRefs = GetCsprojProjectReferences("DPV.Infrastructure/DPV.Infrastructure.csproj");

        var allRefs = assemblyRefs.Concat(csprojRefs).ToList();

        Assert.Contains(ApplicationAssemblyName, csprojRefs, StringComparer.OrdinalIgnoreCase);
        Assert.Contains(DomainAssemblyName, csprojRefs, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(ApiAssemblyName, allRefs, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void Api_Should_Reference_Application_And_Infrastructure()
    {
        var csprojRefs = GetCsprojProjectReferences("DPV_BACKEND/DPV_BACKEND.csproj");

        Assert.Contains(ApplicationAssemblyName, csprojRefs, StringComparer.OrdinalIgnoreCase);
        Assert.Contains(InfrastructureAssemblyName, csprojRefs, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void Backend_Project_Graph_Should_Have_No_Circular_Dependencies()
    {
        var projectMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [DomainAssemblyName] = "DPV.Domain/DPV.Domain.csproj",
            [ApplicationAssemblyName] = "DPV.Application/DPV.Application.csproj",
            [InfrastructureAssemblyName] = "DPV.Infrastructure/DPV.Infrastructure.csproj",
            [ApiAssemblyName] = "DPV_BACKEND/DPV_BACKEND.csproj"
        };

        var graph = projectMap.ToDictionary(
            kvp => kvp.Key,
            kvp => GetCsprojProjectReferences(kvp.Value),
            StringComparer.OrdinalIgnoreCase);

        var visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var node in graph.Keys)
        {
            Assert.False(HasCycle(node, graph, visiting, visited), $"Circular dependency detected at '{node}'.");
        }
    }

    private static List<string> GetAssemblyReferenceNames(string assemblyName)
    {
        var assembly = Assembly.Load(new AssemblyName(assemblyName));
        return assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .ToList();
    }

    private static List<string> GetCsprojProjectReferences(string relativePath)
    {
        var doc = XDocument.Load(Path.Combine(SolutionRoot, relativePath));
        return doc.Descendants("ProjectReference")
            .Select(e => e.Attribute("Include")?.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => Path.GetFileNameWithoutExtension(v!))
            .ToList();
    }

    private static List<string> GetCsprojPackageReferences(string relativePath)
    {
        var doc = XDocument.Load(Path.Combine(SolutionRoot, relativePath));
        return doc.Descendants("PackageReference")
            .Select(e => e.Attribute("Include")?.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!)
            .ToList();
    }

    private static bool HasCycle(
        string node,
        Dictionary<string, List<string>> graph,
        HashSet<string> visiting,
        HashSet<string> visited)
    {
        if (visited.Contains(node)) return false;
        if (!visiting.Add(node)) return true;

        if (graph.TryGetValue(node, out var neighbors))
        {
            foreach (var neighbor in neighbors)
            {
                if (HasCycle(neighbor, graph, visiting, visited)) return true;
            }
        }

        visiting.Remove(node);
        visited.Add(node);
        return false;
    }

    private static string FindSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "DPV_BACKEND.slnx")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate DPV_BACKEND.slnx from test execution directory.");
    }
}
