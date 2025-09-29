using MovieApi.Models;
using MovieApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Services;

public class MovieService : IMovieService
{
    private readonly MovieDbContext _context;

    public MovieService(MovieDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MediaItem?>> GetMediaItemsAsync()
    {
        return await _context.MediaItems
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    public async Task<MediaItem?> GetMediaItemByIdAsync(int id)
    {
        if (!IsValidId(id))
            return null;
            
        return await _context.MediaItems
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<MediaItem> AddMediaItemAsync(MediaItem media)
    {
        // Validate the media item
        var validationResult = ValidateMediaItem(media);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid media item: {string.Join(", ", validationResult.Errors)}");
        }

        // Check for duplicate titles
        if (await IsDuplicateTitleAsync(media.Title))
        {
            throw new InvalidOperationException($"A media item with title '{media.Title}' already exists.");
        }

        // Add to database
        _context.MediaItems.Add(media);
        await _context.SaveChangesAsync();
        
        return media;
    }

    public async Task<MediaItem> UpdateMediaItemAsync(MediaItem media)
    {
        // Validate the media item
        var validationResult = ValidateMediaItem(media);
        if (!validationResult.IsValid)
        {
            throw new ArgumentException($"Invalid media item: {string.Join(", ", validationResult.Errors)}");
        }

        // Check if item exists
        var existingItem = await _context.MediaItems
            .FirstOrDefaultAsync(m => m.Id == media.Id);
        
        if (existingItem == null)
        {
            throw new KeyNotFoundException($"Media item with ID {media.Id} not found.");
        }

        // Check for duplicate title (excluding current item)
        if (await IsDuplicateTitleAsync(media.Title, media.Id))
        {
            throw new InvalidOperationException($"Another media item with title '{media.Title}' already exists.");
        }

        // Update properties
        existingItem.Title = media.Title;
        existingItem.ReleaseYear = media.ReleaseYear;
        existingItem.Genre = media.Genre;
        existingItem.Rating = media.Rating;
        existingItem.Status = media.Status;

        await _context.SaveChangesAsync();
        return existingItem;
    }

    public async Task<bool> DeleteMediaItemAsync(int id)
    {
        if (!IsValidId(id))
            return false;

        var item = await _context.MediaItems
            .FirstOrDefaultAsync(m => m.Id == id);
        
        if (item == null)
            return false;

        _context.MediaItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }



    // Helper Methods

    /// <summary>
    /// Validates a media item according to business rules
    /// </summary>
    private ValidationResult ValidateMediaItem(MediaItem media)
    {
        var errors = new List<string>();

        // Basic null checks
        if (media == null)
        {
            errors.Add("Media item cannot be null");
            return new ValidationResult { IsValid = false, Errors = errors };
        }

        // Title validation
        if (string.IsNullOrWhiteSpace(media.Title))
            errors.Add("Title is required");
        else if (media.Title.Length > 200)
            errors.Add("Title cannot exceed 200 characters");
        else if (media.Title.Length < 1)
            errors.Add("Title must be at least 1 character");

        // Release year validation
        var currentYear = DateTime.Now.Year;
        if (media.ReleaseYear < 1888)
            errors.Add("Release year cannot be before 1888");
        else if (media.ReleaseYear > currentYear + 5)
            errors.Add($"Release year cannot be more than 5 years in the future ({currentYear + 5})");

        // Genre validation
        if (string.IsNullOrWhiteSpace(media.Genre))
            errors.Add("Genre is required");
        else if (media.Genre.Length > 50)
            errors.Add("Genre cannot exceed 50 characters");
        else if (media.Genre.Length < 3)
            errors.Add("Genre must be at least 3 characters");

        // Rating validation
        if (media.Rating < 1 || media.Rating > 10)
            errors.Add("Rating must be between 1 and 10");

        // Status validation
        var validStatuses = new[] { "Planned", "Watching", "Watched", "Dropped" };
        if (string.IsNullOrWhiteSpace(media.Status))
            errors.Add("Status is required");
        else if (!validStatuses.Contains(media.Status))
            errors.Add($"Status must be one of: {string.Join(", ", validStatuses)}");

        return new ValidationResult
        {
            IsValid = errors.Count == 0,
            Errors = errors
        };
    }

    /// <summary>
    /// Checks if an ID is valid
    /// </summary>
    private bool IsValidId(int id)
    {
        return id > 0;
    }

    /// <summary>
    /// Checks if a title already exists in the database
    /// </summary>
    private async Task<bool> IsDuplicateTitleAsync(string title, int? excludeId = null)
    {
        return await _context.MediaItems
            .AnyAsync(m => m.Title.ToLower() == title.ToLower() && m.Id != excludeId);
    }

    /// <summary>
    /// Gets media items by status from database
    /// </summary>
    public async Task<IEnumerable<MediaItem>> GetMediaItemsByStatusAsync(string status)
    {
        var validStatuses = new[] { "Planned", "Watching", "Watched", "Dropped" };
        if (!validStatuses.Contains(status))
            throw new ArgumentException($"Invalid status. Must be one of: {string.Join(", ", validStatuses)}");

        return await _context.MediaItems
            .Where(m => m.Status.ToLower() == status.ToLower())
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    /// <summary>
    /// Gets media items by genre from database
    /// </summary>
    public async Task<IEnumerable<MediaItem>> GetMediaItemsByGenreAsync(string genre)
    {
        if (string.IsNullOrWhiteSpace(genre))
            throw new ArgumentException("Genre cannot be null or empty");

        return await _context.MediaItems
            .Where(m => m.Genre.ToLower() == genre.ToLower())
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    /// <summary>
    /// Gets media items within a rating range from database
    /// </summary>
    public async Task<IEnumerable<MediaItem>> GetMediaItemsByRatingRangeAsync(int minRating, int maxRating)
    {
        if (minRating < 1 || maxRating > 10 || minRating > maxRating)
            throw new ArgumentException("Invalid rating range. Min: 1, Max: 10, and minRating <= maxRating");

        return await _context.MediaItems
            .Where(m => m.Rating >= minRating && m.Rating <= maxRating)
            .OrderBy(m => m.Title)
            .ToListAsync();
    }
}

/// <summary>
/// Helper class for validation results
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}