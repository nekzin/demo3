using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("РолиПользователей")]
public partial class РолиПользователей
{
    [Key]
    [Column("ID роли")]
    public int IdРоли { get; set; }

    [StringLength(255)]
    public string? Название { get; set; }

    [InverseProperty("РольСотрудникаNavigation")]
    public virtual ICollection<Пользователи> Пользователиs { get; set; } = new List<Пользователи>();
}
