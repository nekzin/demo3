using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("Заказ")]
public partial class Заказ
{
    [Key]
    [Column("Номер заказа")]
    public int НомерЗаказа { get; set; }

    [Column("Дата заказа", TypeName = "datetime")]
    public DateTime? ДатаЗаказа { get; set; }

    [Column("Дата доставки", TypeName = "datetime")]
    public DateTime? ДатаДоставки { get; set; }

    [Column("Адрес пункта выдачи")]
    public int? АдресПунктаВыдачи { get; set; }

    [Column("ФИО авторизированного клиента")]
    [StringLength(255)]
    public string? ФиоАвторизированногоКлиента { get; set; }

    [Column("Код для получения")]
    public double? КодДляПолучения { get; set; }

    [Column("Статус заказа")]
    [StringLength(255)]
    public string? СтатусЗаказа { get; set; }

    [ForeignKey("АдресПунктаВыдачи")]
    [InverseProperty("Заказs")]
    public virtual ПунктыВыдачи? АдресПунктаВыдачиNavigation { get; set; }
}
