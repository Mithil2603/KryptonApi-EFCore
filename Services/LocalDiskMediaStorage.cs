using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace KryptonApi_EFCore.Services;

public class LocalDiskMediaStorage : IMediaStorage
{
    private const string MediaUrlPrefix = "/media/";

    private static readonly Dictionary<string, string> ExtensionsByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["video/mp4"] = ".mp4",
        ["video/webm"] = ".webm",
    };

    private readonly IWebHostEnvironment _environment;

    public LocalDiskMediaStorage(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveAsync(Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = ExtensionsByContentType.GetValueOrDefault(contentType, ".bin");

        var relativeFolder = Path.Combine("media", DateTime.UtcNow.ToString("yyyy"), DateTime.UtcNow.ToString("MM"));
        var absoluteFolder = Path.Combine(_environment.WebRootPath, relativeFolder);
        Directory.CreateDirectory(absoluteFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var absolutePath = Path.Combine(absoluteFolder, fileName);

        await using (var fileStream = File.Create(absolutePath))
        {
            await content.CopyToAsync(fileStream, cancellationToken);
        }

        var relativeUrl = Path.Combine(relativeFolder, fileName).Replace(Path.DirectorySeparatorChar, '/');
        return $"/{relativeUrl}";
    }

    public Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        if (!url.StartsWith(MediaUrlPrefix, StringComparison.OrdinalIgnoreCase))
        {
            // Not a locally-hosted file (e.g. a linked external video) - nothing for us to delete.
            return Task.CompletedTask;
        }

        var relativePath = url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var absolutePath = Path.Combine(_environment.WebRootPath, relativePath);

        if (File.Exists(absolutePath))
        {
            File.Delete(absolutePath);
        }

        return Task.CompletedTask;
    }
}
