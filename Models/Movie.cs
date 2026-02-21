using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mission06_Durfee.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required(ErrorMessage = "Edited is required.")]
    public bool? Edited { get; set; }

    public string? LentTo { get; set; }

    [Required(ErrorMessage = "Copied To Plex is required.")]
    public bool? CopiedToPlex { get; set; }

    public string? Notes { get; set; }

    public virtual Category? Category { get; set; }
}
