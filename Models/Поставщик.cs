using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("Поставщик")]
public partial class Поставщик
{
    [Key]
    [Column("ID поставщика")]
    public int IdПоставщика { get; set; }

    [StringLength(255)]
    public string? Имя { get; set; }

    [InverseProperty("ПоставщикNavigation")]
    public virtual ICollection<Товары> Товарыs { get; set; } = new List<Товары>();
}
public class AllSuppliersPlaceholder
{
    public override string ToString() => "Все поставщики";
}
