namespace FFStore;

using System.Diagnostics;
using System.Globalization;

public sealed class TrailerRunner(IHostEnvironment env)
{
    public async Task BuildAsync(
        long seed,
        string title,
        string genre,
        string locale,
        IReadOnlyList<string> actors,
        string outMp4,
        string outPoster,
        string? audioPath = null,
        string? fontPath = null,
        CancellationToken ct = default)
    {
        var root = env.ContentRootPath;
        var exePath = Path.Combine(root, "build_trailer");
        var manifestPath = Path.Combine(root, "assets", "videos", "manifest.json");

        Directory.CreateDirectory(Path.GetDirectoryName(outMp4)!);
        Directory.CreateDirectory(Path.GetDirectoryName(outPoster)!);

        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        psi.ArgumentList.Add("--manifest");
        psi.ArgumentList.Add(manifestPath);
        psi.ArgumentList.Add("--out");
        psi.ArgumentList.Add(outMp4);
        psi.ArgumentList.Add("--poster");
        psi.ArgumentList.Add(outPoster);
        psi.ArgumentList.Add("--seed");
        psi.ArgumentList.Add(seed.ToString(CultureInfo.InvariantCulture));
        psi.ArgumentList.Add("--title");
        psi.ArgumentList.Add(title);
        psi.ArgumentList.Add("--genre");
        psi.ArgumentList.Add(genre);
        psi.ArgumentList.Add("--locale");
        psi.ArgumentList.Add(locale);
        psi.ArgumentList.Add("--actors");
        psi.ArgumentList.Add(string.Join(", ", actors));

        if (!string.IsNullOrWhiteSpace(fontPath))
        {
            psi.ArgumentList.Add("--font");
            psi.ArgumentList.Add(fontPath);
        }

        if (!string.IsNullOrWhiteSpace(audioPath) && File.Exists(audioPath))
        {
            psi.ArgumentList.Add("--audio");
            psi.ArgumentList.Add(audioPath);
        }

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to launch build_trailer.exe");

        var stderrTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);
        var stderr = await stderrTask;

        if (proc.ExitCode != 0)
            throw new InvalidOperationException($"build_trailer.exe is down ({proc.ExitCode}): {stderr}");
        if (!File.Exists(outMp4) || !File.Exists(outPoster))
            throw new InvalidOperationException("Trailer generator did not produce the expected files.");
    }
}
