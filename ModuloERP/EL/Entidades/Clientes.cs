using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EL.Entidades;

[Table("Clientes")]
public partial class Clientes
{
    [Column("IdCliente")]
    [Key]
    public int IdCliente { get; set; }
    [Column("Nombre")]
    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = null!;
    [Column("Telefono")]
    [Required]
    [MaxLength(20)]
    public string Telefono { get; set; } = null!;
    [Column("Correo")]
    [Required]
    [MaxLength(150)]
    public string Correo { get; set; } = null!;
    [Column("Direccion")]
    [Required]
    [MaxLength(300)]
    public string? Direccion { get; set; }
    [Column("Activo")]
    [Required]
    public bool Activo { get; set; }
    [Column("IdUsuarioRegistra")]
    [Required]
    public int IdUsuarioRegistra { get; set; }
    [Column("FechaRegistro")]
    [Required]
    public DateTime FechaRegistro { get; set; }
    [Column("IdUsuarioActualiza")]
    public int? IdUsuarioActualiza { get; set; }
    [Column("FechaActualizacion")]
    public DateTime? FechaActualizacion { get; set; }
}
