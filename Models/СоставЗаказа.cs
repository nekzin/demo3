using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("СоставЗаказа")]
public partial class СоставЗаказа
{
    [Column("Номер заказа")]
    public int НомерЗаказа { get; set; }

    [Column("Артикул заказа")]
    [StringLength(255)]
    public string? АртикулЗаказа { get; set; }

    public int? Количество { get; set; }

    [ForeignKey("АртикулЗаказа")]
    public virtual Товары? АртикулЗаказаNavigation { get; set; }

    [ForeignKey("НомерЗаказа")]
    public virtual Заказ НомерЗаказаNavigation { get; set; } = null!;
}