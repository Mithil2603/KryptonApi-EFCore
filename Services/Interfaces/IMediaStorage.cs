namespace KryptonApi_EFCore.Services.Interfaces;

public interface IMediaStorage
{
    /// <summary>Saves a file and returns the public URL clients should use to fetch it.</summary>
    Task<string> SaveAsync(Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Best-effort delete; does nothing if the storage no longer has the file (or never owned it).</summary>
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
