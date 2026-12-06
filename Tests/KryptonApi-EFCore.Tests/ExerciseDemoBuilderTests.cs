using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;
using KryptonApi_EFCore.Services;

namespace KryptonApi_EFCore.Tests;

public class ExerciseDemoBuilderTests
{
    private static ExerciseMediaDataModel Video(bool isPrimary, int sortOrder, string? posterUrl = null, string creator = "Jane Doe", string sourceName = "Pexels") => new()
    {
        Id = sortOrder,
        ExerciseId = 1,
        Type = MediaTypeEnum.Video,
        Url = $"/media/video-{sortOrder}.mp4",
        PosterUrl = posterUrl,
        SortOrder = sortOrder,
        IsPrimary = isPrimary,
        SourceName = sourceName,
        License = "Pexels License",
        Creator = creator,
    };

    private static ExerciseMediaDataModel Image(int sortOrder, string sourceName = "free-exercise-db") => new()
    {
        Id = 100 + sortOrder,
        ExerciseId = 1,
        Type = MediaTypeEnum.Image,
        Url = $"/images/image-{sortOrder}.jpg",
        SortOrder = sortOrder,
        SourceName = sourceName,
        License = "Unlicense (public domain)",
    };

    [Fact]
    public void Build_WithNoMedia_ReturnsEmptyImagesKind()
    {
        var demo = ExerciseDemoBuilder.Build([]);

        Assert.Equal("images", demo.Kind);
        Assert.Null(demo.Video);
        Assert.Empty(demo.Images);
        Assert.Null(demo.Credit);
    }

    [Fact]
    public void Build_WithOnlyImages_ReturnsImagesInSortOrder()
    {
        var media = new[] { Image(1), Image(0), Image(2) };

        var demo = ExerciseDemoBuilder.Build(media);

        Assert.Equal("images", demo.Kind);
        Assert.Null(demo.Video);
        Assert.Equal(["/images/image-0.jpg", "/images/image-1.jpg", "/images/image-2.jpg"], demo.Images);
        Assert.Equal("Images via free-exercise-db", demo.Credit);
    }

    [Fact]
    public void Build_WithVideoAndImages_PrefersVideo()
    {
        var media = new[] { Image(0), Video(isPrimary: true, sortOrder: 0) };

        var demo = ExerciseDemoBuilder.Build(media);

        Assert.Equal("video", demo.Kind);
        Assert.NotNull(demo.Video);
        Assert.Equal("/media/video-0.mp4", demo.Video!.Url);
        Assert.Empty(demo.Images);
    }

    [Fact]
    public void Build_WithMultipleVideos_PrefersThePrimaryOne()
    {
        var media = new[]
        {
            Video(isPrimary: false, sortOrder: 0),
            Video(isPrimary: true, sortOrder: 1),
        };

        var demo = ExerciseDemoBuilder.Build(media);

        Assert.Equal("/media/video-1.mp4", demo.Video!.Url);
    }

    [Fact]
    public void Build_WithNoPrimaryVideo_FallsBackToLowestSortOrder()
    {
        var media = new[]
        {
            Video(isPrimary: false, sortOrder: 2),
            Video(isPrimary: false, sortOrder: 1),
        };

        var demo = ExerciseDemoBuilder.Build(media);

        Assert.Equal("/media/video-1.mp4", demo.Video!.Url);
    }

    [Fact]
    public void Build_VideoCredit_PrefersCreatorOverSourceName()
    {
        var media = new[] { Video(isPrimary: true, sortOrder: 0, creator: "Jane Doe", sourceName: "Pexels") };

        var demo = ExerciseDemoBuilder.Build(media);

        Assert.Equal("Video by Jane Doe on Pexels", demo.Credit);
        Assert.Equal(demo.Credit, demo.Video!.Credit);
    }

    [Fact]
    public void HasVideo_ReturnsTrueOnlyWhenAVideoIsPresent()
    {
        Assert.False(ExerciseDemoBuilder.HasVideo([Image(0)]));
        Assert.True(ExerciseDemoBuilder.HasVideo([Image(0), Video(isPrimary: false, sortOrder: 0)]));
    }

    [Fact]
    public void BuildThumbnail_PrefersPrimaryVideoPoster_ThenFirstImage()
    {
        var withPoster = ExerciseDemoBuilder.BuildThumbnail([Video(isPrimary: true, sortOrder: 0, posterUrl: "/media/poster.jpg"), Image(0)]);
        Assert.Equal("/media/poster.jpg", withPoster);

        var withoutPoster = ExerciseDemoBuilder.BuildThumbnail([Video(isPrimary: true, sortOrder: 0), Image(1), Image(0)]);
        Assert.Equal("/images/image-0.jpg", withoutPoster);
    }
}
