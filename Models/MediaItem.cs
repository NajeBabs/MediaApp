using System.ComponentModel.DataAnnotations;

namespace MovieApi.Models;

public class MediaItem
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string Title { get; set; } = null!;
    
    public int ReleaseYear { get; set; }
    
    [Required(ErrorMessage = "Please enter a genre.")]
    public string Genre { get; set; } = null!;
    
    [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
    public int Rating { get; set; }
    
    [Required(ErrorMessage = "Please enter a status.")]
    [RegularExpression("^(Planned|Watching|Watched|Dropped)$", 
        ErrorMessage = "Status must be: Planned, Watching, Watched, or Dropped.")]
    public string Status { get; set; } = null!;
}