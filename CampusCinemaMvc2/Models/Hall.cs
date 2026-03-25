using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusCinemaMvc2.Models;

[Index("HallName", Name = "UQ__Halls__C56C29DE64D41557", IsUnique = true)]
public partial class Hall
{
    [Key]
    public int HallId { get; set; }

    [StringLength(50)]
    public string HallName { get; set; } = null!;

    public int SeatCapacity { get; set; }

    [InverseProperty("Hall")]
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
