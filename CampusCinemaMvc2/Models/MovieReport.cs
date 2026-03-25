using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusCinemaMvc2.Models;

[Keyless]
public partial class MovieReport
{
    public int MovieId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public int? DurationMinutes { get; set; }

    [StringLength(255)]
    public string? ImageUrl { get; set; }

    [StringLength(100)]
    public string GenreName { get; set; } = null!;

    [StringLength(50)]
    public string HallName { get; set; } = null!;

    public int SeatCapacity { get; set; }
}
