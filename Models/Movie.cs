using System.ComponentModel.DataAnnotations;

namespace Mission07.Models;

/// <summary>
/// A movie in Joel Hilton's film collection.
/// </summary>
public class Movie
{
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200)]
    public required string Title { get; set; }

    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 2100, ErrorMessage = "Year must be 1888 or later (first movie year).")]
    public int Year { get; set; }

    [MaxLength(200)]
    public string? Director { get; set; }

    [MaxLength(5)]
    public string? Rating { get; set; }

    /// <summary>
    /// Whether the version in the collection is edited (e.g., for content).
    /// </summary>
    public bool Edited { get; set; }

    /// <summary>
    /// Whether the movie has been copied to Plex.
    /// </summary>
    public bool CopiedToPlex { get; set; }

    [MaxLength(100)]
    public string? LentTo { get; set; }

    [MaxLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }
}
