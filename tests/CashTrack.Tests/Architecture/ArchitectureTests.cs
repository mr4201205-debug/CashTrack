using System.Text.RegularExpressions;
using Xunit;

namespace CashTrack.Tests.Architecture;

// Scans all C# files in CashTrack.Api to verify that
// no request-handling code ever bypasses the multi-tenant query filter.


public class ArchitectureTests
{
    // Walks up from the test output folder until it finds the repository root.
    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null
               && !File.Exists(Path.Combine(dir.FullName, "CashTrack.slnx"))
               && !File.Exists(Path.Combine(dir.FullName, "CashTrack.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Could not find the repository root.");
    }

    [Fact]
    public void Request_handling_code_never_lifts_the_tenant_filter()
    {
        var apiFolder = Path.Combine(FindRepoRoot(), "src", "CashTrack.Api");
        var offenders = new List<string>();

        var files = Directory.EnumerateFiles(apiFolder, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"));

        foreach (var file in files)
        {
            // Ignore full-line comments, which explain the rule and mention the method by name.
            var code = string.Join("\n", File.ReadAllLines(file).Where(l => !l.TrimStart().StartsWith("//")));

            // A bare call lifts EVERY filter, including the tenant filter.
            if (Regex.IsMatch(code, @"IgnoreQueryFilters\(\s*\)"))
                offenders.Add($"{Path.GetFileName(file)}: bare IgnoreQueryFilters()");

            // A named call that lifts the Tenant filter.
            if (Regex.IsMatch(code, @"IgnoreQueryFilters\([^)]*Tenant"))
                offenders.Add($"{Path.GetFileName(file)}: lifts the Tenant filter");
        }

        Assert.True(offenders.Count == 0,
            "Only the background jobs in Infrastructure may lift the Tenant filter:\n" + string.Join("\n", offenders));
    }
}