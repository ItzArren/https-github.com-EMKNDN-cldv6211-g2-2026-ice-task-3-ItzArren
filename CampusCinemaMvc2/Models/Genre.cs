using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusCinemaMvc2.Models;

[Index("GenreName", Name = "UQ__Genres__BBE1C339DF764F97", IsUnique = true)]
public partial class Genre
{
    [Key]
    public int GenreId { get; set; }

    [StringLength(100)]
    public string GenreName { get; set; } = null!;

    [InverseProperty("Genre")]
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
