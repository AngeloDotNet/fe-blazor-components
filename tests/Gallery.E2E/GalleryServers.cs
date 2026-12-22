using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Gallery.E2E;
using Xunit;

[assembly: AssemblyFixture(typeof(GalleryServers))]

namespace Gallery.E2E;

/// <summary>
/// Avvia su richiesta un'istanza della galleria per ogni modalità di rendering e la chiude al termine dei test.
/// </summary>
public sealed partial class GalleryServers : IAsyncDisposable
{
    private static readonly TimeSpan StartTimeout = TimeSpan.FromMinutes(2);

    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _urls = new();
    private readonly ConcurrentBag<Process> _processes = [];

    /// <summary>Restituisce l'indirizzo della galleria nella modalità richiesta, avviandola se serve.</summary>
    /// <param name="renderMode"><c>Server</c>, <c>WebAssembly</c> o <c>Auto</c>.</param>
    /// <returns>L'indirizzo di base.</returns>
    public Task<string> GetUrlAsync(string renderMode) =>
        _urls.GetOrAdd(renderMode, mode => new Lazy<Task<string>>(() => StartAsync(mode))).Value;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        foreach (Process process in _processes)
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            process.Dispose();
        }
    }

    private async Task<string> StartAsync(string renderMode)
    {
        string project = Path.Combine(FindRepositoryRoot(), "samples", "Gallery");
        string configuration = typeof(GalleryServers).Assembly
            .GetCustomAttribute<AssemblyConfigurationAttribute>()!.Configuration;

        ProcessStartInfo start = new("dotnet")
        {
            WorkingDirectory = project,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        foreach (string argument in new[] { "run", "--no-build", "--no-launch-profile", "-c", configuration })
        {
            start.ArgumentList.Add(argument);
        }

        // Development serve i file statici senza pubblicare l'app; la porta 0 evita conflitti
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        start.Environment["ASPNETCORE_URLS"] = "http://127.0.0.1:0";
        start.Environment["Gallery__RenderMode"] = renderMode;

        TaskCompletionSource<string> listening = new(TaskCreationOptions.RunContinuationsAsynchronously);
        StringBuilder output = new();
        Process process = new() { StartInfo = start, EnableRaisingEvents = true };

        void Collect(object sender, DataReceivedEventArgs line)
        {
            if (line.Data is null)
            {
                return;
            }

            lock (output)
            {
                output.AppendLine(line.Data);
            }

            Match match = ListeningPattern().Match(line.Data);

            if (match.Success)
            {
                listening.TrySetResult(match.Groups[1].Value);
            }
        }

        process.OutputDataReceived += Collect;
        process.ErrorDataReceived += Collect;
        process.Exited += (_, _) =>
        {
            lock (output)
            {
                listening.TrySetException(new InvalidOperationException($"La galleria è terminata:\n{output}"));
            }
        };

        process.Start();
        _processes.Add(process);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return await listening.Task.WaitAsync(StartTimeout);
    }

    private static string FindRepositoryRoot()
    {
        for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "AngeloDotNet.Blazor.Ui.slnx")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException("Cartella della soluzione non trovata.");
    }

    [GeneratedRegex(@"Now listening on:\s*(http://\S+)", RegexOptions.None, matchTimeoutMilliseconds: 100)]
    private static partial Regex ListeningPattern();
}
