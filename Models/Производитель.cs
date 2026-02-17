using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("Производитель")]
public partial class Производитель
{
    [Key]
    [Column("ID производителя")]
    public int IdПроизводителя { get; set; }

    [StringLength(255)]
    public string? Имя { get; set; }

    [InverseProperty("ПроизводительNavigation")]
    public virtual ICollection<Товары> Товарыs { get; set; } = new List<Товары>();
}
