using KryptonApi_EFCore.DTOs.Exercises;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;

namespace KryptonApi_EFCore.Services;

/// <summary>
/// Pure demo-selection logic: given an exercise's media rows, decide what the client
/// should show. Kept free of the DbContext so it can be unit tested directly.
/// </summary>
public static class ExerciseDemoBuilder
{
    public static ExerciseDemoResponse Build(IReadOnlyCollection<ExerciseMediaDataModel> media)
    {
        var video = PickPrimaryVideo(media);

        if (video is not null)
        {
            var credit = BuildCredit(video);

            return new ExerciseDemoResponse
            {
                Kind = "video",
                Video = new ExerciseDemoVideoResponse
                {
                    Url = video.Url,
                    PosterUrl = video.PosterUrl,
                    Angle = video.Angle,
                    Credit = credit,
                    CreditUrl = video.SourceUrl,
                },
                Images = [],
                Credit = credit,
                CreditUrl = video.SourceUrl,
            };
        }

        var images = media
            .Where(m => m.Type == MediaTypeEnum.Image)
            .OrderBy(m => m.SortOrder)
            .ToList();

        var firstImage = images.FirstOrDefault();

        return new ExerciseDemoResponse
        {
            Kind = "images",
            Video = null,
            Images = images.Select(m => m.Url).ToList(),
            Credit = firstImage is null ? null : $"Images via {firstImage.SourceName}",
            CreditUrl = firstImage?.SourceUrl,
        };
    }

    public static bool HasVideo(IReadOnlyCollection<ExerciseMediaDataModel> media)
    {
        return media.Any(m => m.Type == MediaTypeEnum.Video);
    }

    public static string? BuildThumbnail(IReadOnlyCollection<ExerciseMediaDataModel> media)
    {
        var video = PickPrimaryVideo(media);
        if (video?.PosterUrl is not null)
        {
            return video.PosterUrl;
        }

        return media
            .Where(m => m.Type == MediaTypeEnum.Image)
            .OrderBy(m => m.SortOrder)
            .Select(m => m.Url)
            .FirstOrDefault();
    }

    private static ExerciseMediaDataModel? PickPrimaryVideo(IReadOnlyCollection<ExerciseMediaDataModel> media)
    {
        return media
            .Where(m => m.Type == MediaTypeEnum.Video)
            .OrderByDescending(m => m.IsPrimary)
            .ThenBy(m => m.SortOrder)
            .FirstOrDefault();
    }

    private static string BuildCredit(ExerciseMediaDataModel video)
    {
        return $"Video by {video.Creator ?? video.SourceName} on {video.SourceName}";
    }
}
