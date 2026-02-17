using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("ТипТовара")]
public partial class ТипТовара
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(255)]
    public string? Наименование { get; set; }

    [InverseProperty("НаименованиеТовараNavigation")]
    public virtual ICollection<Товары> Товарыs { get; set; } = new List<Товары>();
}
