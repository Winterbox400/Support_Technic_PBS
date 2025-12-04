using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Usuarios")]
public class Usuario
{
    [Key]
    [Column("IdUsuario")]
    public int IdUsuario { get; set; }
    [Column("NombreCorriente")]
    [MaxLength(75)]
    public string NombreCorriente { get; set; } = null!;
    [Column("Username")]
    [Required]
    [MaxLength(25)]
    public string Username { get; set; } = null!;
    [Column("UserPassword")]
    [Required]
    public byte[] UserPassword { get; set; } = null!;
    [Column("Bloqueado")]
    [Required]
    public bool Bloqueado { get; set; }
    [Column("Intentos")]
    [Required]
    public byte Intentos { get; set; }
    [Column("IdRol")]
    public int? IdRol { get; set; }
    [Column("Activo")]
    [Required]
    public bool Activo { get; set; }
    [Column("IdUsuarioRegistro")]
    [Required]
    public int IdUsuarioRegistra { get; set; }
    [Column("FechaRegistro")]
    [Required]
    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

}
