using System.Net;
using KryptonApi_EFCore.Common.Exceptions;

namespace KryptonApi_EFCore.Services;

/// <summary>
/// Validation rules for attaching video media to an exercise, shared by the upload and
/// link endpoints. Kept free of ASP.NET/EF types so it can be unit tested directly.
/// </summary>
public static class ExerciseMediaUploadValidator
{
    public static void ValidateMetadata(string sourceName, string license)
    {
        if (string.IsNullOrWhiteSpace(sourceName) || string.IsNullOrWhiteSpace(license))
        {
            throw new AppException("Source and license are required for video media.", HttpStatusCode.BadRequest);
        }
    }

    public static void ValidateFile(
        long fileLength,
        string contentType,
        long maxBytes,
        IReadOnlyCollection<string> allowedContentTypes)
    {
        if (fileLength <= 0 || fileLength > maxBytes)
        {
            throw new AppException(
                $"Video must be larger than 0 bytes and no more than {maxBytes / (1024 * 1024)} MB.",
                HttpStatusCode.BadRequest);
        }

        if (!allowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
        {
            throw new AppException($"Unsupported video content type '{contentType}'.", HttpStatusCode.BadRequest);
        }
    }

    public static void ValidateLinkUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed) ||
            (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            throw new AppException("Url must be an absolute http(s) URL.", HttpStatusCode.BadRequest);
        }
    }
}
