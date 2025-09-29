using MovieApi.Models;

namespace MovieApi.Services;

public interface IMovieService
{
    Task<IEnumerable<MediaItem?>> GetMediaItemsAsync();
    Task<MediaItem> GetMediaItemByIdAsync(int id);
    Task<MediaItem> AddMediaItemAsync(MediaItem Media);
    Task<MediaItem> UpdateMediaItemAsync(MediaItem Media);
    Task<bool> DeleteMediaItemAsync(int id);
}