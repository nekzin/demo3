using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace demo3.Models;

[Table("Пользователи")]
public partial class Пользователи
{
    [Key]
    [Column("ID сотрудника")]
    public int IdСотрудника { get; set; }

    [Column("Роль сотрудника")]
    public int? РольСотрудника { get; set; }

    [Column("ФИО")]
    [StringLength(255)]
    public string? Фио { get; set; }

    [StringLength(255)]
    public string? Логин { get; set; }

    [StringLength(255)]
    public string? Пароль { get; set; }

    [ForeignKey("РольСотрудника")]
    [InverseProperty("Пользователиs")]
    public virtual РолиПользователей? РольСотрудникаNavigation { get; set; }
}
