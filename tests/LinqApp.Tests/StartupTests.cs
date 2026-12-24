using System.Diagnostics;
using Xunit;

namespace LinqApp.Tests;

/// <summary>
/// Runs the real program against a database that is not there, which is every machine but the one this
/// was written on. What matters is that it says so and exits non-zero, instead of dying with a stack
/// trace nobody can act on - and that the program can be pointed at another server at all.
/// </summary>
public sealed class StartupTests
{
    private const string Unreachable =
        "Server=127.0.0.1,1;Database=BikeStores537;User Id=none;Password=none;TrustServerCertificate=True;Connect Timeout=2;";

    private static (int ExitCode, string Output) Run()
    {
        var assembly = Path.Combine(AppContext.BaseDirectory, "LinqApp.dll");
        Assert.True(File.Exists(assembly), $"the app was not copied to {assembly}");

        var start = new ProcessStartInfo("dotnet", $"\"{assembly}\"")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardErrorEncoding = System.Text.Encoding.UTF8,
        };
        // 127.0.0.1:1 refuses immediately, so the test does not wait on a real network timeout.
        start.Environment["LINQAPP_CONNECTION"] = Unreachable;

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        Assert.True(process.WaitForExit(60_000), "the program did not finish within 60 seconds");
        return (process.ExitCode, output);
    }

    /// <summary>Protects the failure path: no database means one readable sentence and a non-zero exit.</summary>
    [Fact]
    public void An_unreachable_database_is_a_sentence_and_a_non_zero_exit()
    {
        var (exit, output) = Run();

        Assert.NotEqual(0, exit);
        Assert.Contains("The database could not be read", output);
        Assert.Contains("LINQAPP_CONNECTION", output);
    }

    /// <summary>Protects the person reading the output: no stack trace is printed at them.</summary>
    [Fact]
    public void An_unreachable_database_does_not_print_a_stack_trace()
    {
        var (_, output) = Run();

        Assert.DoesNotContain("Unhandled exception", output);
        Assert.DoesNotContain("   at ", output);
    }
}
