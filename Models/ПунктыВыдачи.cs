using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("ПунктыВыдачи")]
public partial class ПунктыВыдачи
{
    [Key]
    [Column("ID пункта выдачи")]
    public int IdПунктаВыдачи { get; set; }

    [StringLength(255)]
    public string? Адрес { get; set; }

    [InverseProperty("АдресПунктаВыдачиNavigation")]
    public virtual ICollection<Заказ> Заказs { get; set; } = new List<Заказ>();
}
