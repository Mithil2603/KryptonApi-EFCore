using System.Net;
using KryptonApi_EFCore.Common;
using KryptonApi_EFCore.Common.Exceptions;
using KryptonApi_EFCore.Data;
using KryptonApi_EFCore.DTOs.Admin;
using KryptonApi_EFCore.DTOs.Common;
using KryptonApi_EFCore.Models;
using KryptonApi_EFCore.Models.Enums;
using KryptonApi_EFCore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KryptonApi_EFCore.Services;

public class ExerciseMediaService : IExerciseMediaService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMediaStorage _mediaStorage;
    private readonly MediaSettings _mediaSettings;

    public ExerciseMediaService(ApplicationDbContext dbContext, IMediaStorage mediaStorage, IOptions<MediaSettings> mediaSettings)
    {
        _dbContext = dbContext;
        _mediaStorage = mediaStorage;
        _mediaSettings = mediaSettings.Value;
    }

    public async Task<List<ExerciseMediaResponse>> GetMediaForExerciseAsync(int exerciseId)
    {
        await EnsureExerciseExists(exerciseId);

        var media = await _dbContext.ExerciseMedia
            .Where(m => m.ExerciseId == exerciseId)
            .OrderBy(m => m.Type)
            .ThenBy(m => m.SortOrder)
            .ToListAsync();

        return media.Select(ToResponse).ToList();
    }

    public async Task<ExerciseMediaResponse> UploadVideoAsync(int exerciseId, UploadExerciseMediaRequest request)
    {
        await EnsureExerciseExists(exerciseId);

        ExerciseMediaUploadValidator.ValidateMetadata(request.SourceName, request.License);
        ExerciseMediaUploadValidator.ValidateFile(
            request.File.Length,
            request.File.ContentType,
            _mediaSettings.MaxVideoBytes,
            _mediaSettings.AllowedVideoContentTypes);

        using var stream = request.File.OpenReadStream();
        var url = await _mediaStorage.SaveAsync(stream, request.File.ContentType);

        var media = new ExerciseMediaDataModel
        {
            ExerciseId = exerciseId,
            Type = MediaTypeEnum.Video,
            Url = url,
            SourceName = request.SourceName,
            SourceUrl = request.SourceUrl,
            License = request.License,
            Creator = request.Creator,
            Angle = request.Angle,
            IsPrimary = request.IsPrimary,
            SortOrder = await NextSortOrder(exerciseId),
            CreatedAt = DateTime.UtcNow,
        };

        if (request.IsPrimary)
        {
            await ClearExistingPrimaryVideo(exerciseId);
        }

        _dbContext.ExerciseMedia.Add(media);
        await _dbContext.SaveChangesAsync();

        return ToResponse(media);
    }

    public async Task<ExerciseMediaResponse> LinkVideoAsync(int exerciseId, LinkExerciseMediaRequest request)
    {
        await EnsureExerciseExists(exerciseId);

        ExerciseMediaUploadValidator.ValidateMetadata(request.SourceName, request.License);
        ExerciseMediaUploadValidator.ValidateLinkUrl(request.Url);

        var media = new ExerciseMediaDataModel
        {
            ExerciseId = exerciseId,
            Type = MediaTypeEnum.Video,
            Url = request.Url,
            PosterUrl = request.PosterUrl,
            DurationSeconds = request.DurationSeconds,
            SourceName = request.SourceName,
            SourceUrl = request.SourceUrl,
            License = request.License,
            Creator = request.Creator,
            Angle = request.Angle,
            IsPrimary = request.IsPrimary,
            SortOrder = await NextSortOrder(exerciseId),
            CreatedAt = DateTime.UtcNow,
        };

        if (request.IsPrimary)
        {
            await ClearExistingPrimaryVideo(exerciseId);
        }

        _dbContext.ExerciseMedia.Add(media);
        await _dbContext.SaveChangesAsync();

        return ToResponse(media);
    }

    public async Task SetPrimaryAsync(int mediaId)
    {
        var media = await _dbContext.ExerciseMedia.FirstOrDefaultAsync(m => m.Id == mediaId);

        if (media is null)
        {
            throw new AppException("Media doesn't exist!", HttpStatusCode.NotFound);
        }

        await ClearExistingPrimaryVideo(media.ExerciseId);
        media.IsPrimary = true;

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int mediaId)
    {
        var media = await _dbContext.ExerciseMedia.FirstOrDefaultAsync(m => m.Id == mediaId);

        if (media is null)
        {
            throw new AppException("Media doesn't exist!", HttpStatusCode.NotFound);
        }

        _dbContext.ExerciseMedia.Remove(media);
        await _dbContext.SaveChangesAsync();

        await _mediaStorage.DeleteAsync(media.Url);
    }

    public async Task<PagedResponse<MissingVideoExerciseResponse>> GetMissingVideoExercisesAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _dbContext.Exercises
            .Where(e => e.IsActive)
            .Where(e => !_dbContext.ExerciseMedia.Any(m => m.ExerciseId == e.Id && m.Type == MediaTypeEnum.Video))
            .OrderBy(e => e.Name);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new MissingVideoExerciseResponse
            {
                Id = e.Id,
                Name = e.Name,
                Category = e.Category,
                Equipment = e.Equipment,
            })
            .ToListAsync();

        return new PagedResponse<MissingVideoExerciseResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    private async Task EnsureExerciseExists(int exerciseId)
    {
        var exists = await _dbContext.Exercises.AnyAsync(e => e.Id == exerciseId);

        if (!exists)
        {
            throw new AppException("Exercise doesn't exist!", HttpStatusCode.NotFound);
        }
    }

    private async Task ClearExistingPrimaryVideo(int exerciseId)
    {
        var existingPrimaries = await _dbContext.ExerciseMedia
            .Where(m => m.ExerciseId == exerciseId && m.Type == MediaTypeEnum.Video && m.IsPrimary)
            .ToListAsync();

        foreach (var existing in existingPrimaries)
        {
            existing.IsPrimary = false;
        }
    }

    private async Task<int> NextSortOrder(int exerciseId)
    {
        var maxSortOrder = await _dbContext.ExerciseMedia
            .Where(m => m.ExerciseId == exerciseId)
            .Select(m => (int?)m.SortOrder)
            .MaxAsync();

        return (maxSortOrder ?? -1) + 1;
    }

    private static ExerciseMediaResponse ToResponse(ExerciseMediaDataModel media) => new()
    {
        Id = media.Id,
        ExerciseId = media.ExerciseId,
        Type = media.Type,
        Url = media.Url,
        PosterUrl = media.PosterUrl,
        SortOrder = media.SortOrder,
        DurationSeconds = media.DurationSeconds,
        Angle = media.Angle,
        SourceName = media.SourceName,
        SourceUrl = media.SourceUrl,
        License = media.License,
        Creator = media.Creator,
        IsPrimary = media.IsPrimary,
    };
}
