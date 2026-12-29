using System.Security.Cryptography;
using System.Text;

namespace FFStore;

public sealed record TrailerFiles(
    string VideoUrl,
    string PosterUrl);

public sealed class TrailerService(
    TrailerRunner runner,
    IWebHostEnvironment env)
{
    private readonly SemaphoreSlim _renderLock = new(1, 1);

    public async Task<TrailerFiles> GetOrCreateAsync(
        long trailerSeed,
        int movieIndex,
        string title,
        string genre,
        string locale,
        IReadOnlyList<string> actors,
        CancellationToken ct = default)
    {
        var identity = string.Join('\n',
            "pipeline-v1",
            trailerSeed,
            movieIndex,
            title,
            genre,
            locale,
            string.Join("\u001f", actors));

        var key = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(identity))
        ).ToLowerInvariant();

        var webRoot = env.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(env.ContentRootPath, "wwwroot");

        var directory = Path.Combine(webRoot, "generated", "trailers");

        Directory.CreateDirectory(directory);

        var mp4Path = Path.Combine(directory, $"{key}.mp4");
        var posterPath = Path.Combine(directory, $"{key}.jpg");

        var videoUrl = $"/generated/trailers/{key}.mp4";
        var posterUrl = $"/generated/trailers/{key}.jpg";

        if (File.Exists(mp4Path) && File.Exists(posterPath))
            return new TrailerFiles(videoUrl, posterUrl);

        await _renderLock.WaitAsync(ct);

        try
        {
            if (!File.Exists(mp4Path) || !File.Exists(posterPath))
            {
                if (File.Exists(mp4Path))
                    File.Delete(mp4Path);

                if (File.Exists(posterPath))
                    File.Delete(posterPath);

                await runner.BuildAsync(
                    trailerSeed,
                    title,
                    genre,
                    locale,
                    actors,
                    mp4Path,
                    posterPath,
                    ct: ct);
            }

            if (!File.Exists(mp4Path) || !File.Exists(posterPath))
                throw new InvalidOperationException(
                    "Trailer generation completed without producing the expected files.");
        }
        finally
        {
            _renderLock.Release();
        }

        return new TrailerFiles(videoUrl, posterUrl);
    }
}