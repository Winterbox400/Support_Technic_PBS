using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Roles")]
public partial class Role
{
    [Column("IdRol")]
    [Key]
    public int IdRol { get; set; }
    [Column("Rol")]
    [Required]
    public string Rol { get; set; } = null!;
    [Required]
    public bool Activo { get; set; }

   
}
