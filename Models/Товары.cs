using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("Товары")]
public partial class Товары
{
    [Key]
    [StringLength(255)]
    public string Артикул { get; set; } = null!;

    [Column("Наименование товара")]
    public int? НаименованиеТовара { get; set; }

    [Column("Единица измерения")]
    [StringLength(255)]
    public string? ЕдиницаИзмерения { get; set; }

    public double? Цена { get; set; }

    public int? Поставщик { get; set; }

    public int? Производитель { get; set; }

    [Column("Категория товара")]
    [StringLength(255)]
    public string? КатегорияТовара { get; set; }

    [Column("Действующая скидка")]
    public double? ДействующаяСкидка { get; set; }

    [Column("Кол-во на складе")]
    public double? КолВоНаСкладе { get; set; }

    [Column("Описание товара")]
    [StringLength(255)]
    public string? ОписаниеТовара { get; set; }

    [StringLength(255)]
    public string? Фото { get; set; }

    [ForeignKey("НаименованиеТовара")]
    [InverseProperty("Товарыs")]
    public virtual ТипТовара? НаименованиеТовараNavigation { get; set; }

    [ForeignKey("Поставщик")]
    [InverseProperty("Товарыs")]
    public virtual Поставщик? ПоставщикNavigation { get; set; }

    [ForeignKey("Производитель")]
    [InverseProperty("Товарыs")]
    public virtual Производитель? ПроизводительNavigation { get; set; }
}
