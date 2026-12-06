using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Services;

namespace KryptonApi_EFCore.Tests;

public class ExerciseMediaUploadValidatorTests
{
    private static readonly string[] AllowedContentTypes = ["video/mp4", "video/webm"];
    private const long MaxBytes = 15 * 1024 * 1024;

    [Theory]
    [InlineData("", "Pexels License")]
    [InlineData("Pexels", "")]
    [InlineData(" ", " ")]
    public void ValidateMetadata_WithMissingSourceOrLicense_Throws(string sourceName, string license)
    {
        Assert.Throws<AppException>(() => ExerciseMediaUploadValidator.ValidateMetadata(sourceName, license));
    }

    [Fact]
    public void ValidateMetadata_WithBothFields_DoesNotThrow()
    {
        ExerciseMediaUploadValidator.ValidateMetadata("Pexels", "Pexels License");
    }

    [Fact]
    public void ValidateFile_WithZeroLength_Throws()
    {
        Assert.Throws<AppException>(() =>
            ExerciseMediaUploadValidator.ValidateFile(0, "video/mp4", MaxBytes, AllowedContentTypes));
    }

    [Fact]
    public void ValidateFile_OverTheSizeLimit_Throws()
    {
        Assert.Throws<AppException>(() =>
            ExerciseMediaUploadValidator.ValidateFile(MaxBytes + 1, "video/mp4", MaxBytes, AllowedContentTypes));
    }

    [Fact]
    public void ValidateFile_AtExactlyTheSizeLimit_DoesNotThrow()
    {
        ExerciseMediaUploadValidator.ValidateFile(MaxBytes, "video/mp4", MaxBytes, AllowedContentTypes);
    }

    [Fact]
    public void ValidateFile_WithDisallowedContentType_Throws()
    {
        Assert.Throws<AppException>(() =>
            ExerciseMediaUploadValidator.ValidateFile(1024, "image/gif", MaxBytes, AllowedContentTypes));
    }

    [Theory]
    [InlineData("video/mp4")]
    [InlineData("video/webm")]
    [InlineData("VIDEO/MP4")]
    public void ValidateFile_WithAllowedContentType_DoesNotThrow(string contentType)
    {
        ExerciseMediaUploadValidator.ValidateFile(1024, contentType, MaxBytes, AllowedContentTypes);
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://example.com/video.mp4")]
    [InlineData("")]
    public void ValidateLinkUrl_WithInvalidUrl_Throws(string url)
    {
        Assert.Throws<AppException>(() => ExerciseMediaUploadValidator.ValidateLinkUrl(url));
    }

    [Theory]
    [InlineData("https://example.com/video.mp4")]
    [InlineData("http://example.com/video.webm")]
    public void ValidateLinkUrl_WithValidHttpUrl_DoesNotThrow(string url)
    {
        ExerciseMediaUploadValidator.ValidateLinkUrl(url);
    }
}
