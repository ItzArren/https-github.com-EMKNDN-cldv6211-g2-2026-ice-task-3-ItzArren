using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusCinemaMvc2.Models;

public partial class Movie
{
    [Key]
    public int MovieId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public int? DurationMinutes { get; set; }

    [StringLength(255)]
    public string? ImageUrl { get; set; }

    public int GenreId { get; set; }

    public int HallId { get; set; }

    [ForeignKey("GenreId")]
    [InverseProperty("Movies")]
    public virtual Genre Genre { get; set; } = null!;

    [ForeignKey("HallId")]
    [InverseProperty("Movies")]
    public virtual Hall Hall { get; set; } = null!;
}
