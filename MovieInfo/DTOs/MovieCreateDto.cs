using System.ComponentModel.DataAnnotations;

namespace MovieInfo.DTOs;

public class MovieCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Genre { get; set; } = string.Empty;

    [Range(1888, 3000)]
    public int Year { get; set; }
}
