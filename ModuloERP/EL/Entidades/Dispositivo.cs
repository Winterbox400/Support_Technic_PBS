using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security;

namespace EL.Entidades;

[Table("Dispositivos")]
public partial class Dispositivo
{
    [Key]
    [Column("IdDispositivo")]
    public int IdDispositivo { get; set; }
    [Column("IdCliente")]
    public int? IdCliente { get; set; }
    [Column("Modelo")]
    [MaxLength(100)]
    public string? Modelo { get; set; }
    [Column("IdMarcaDispositivo")]
    public int? IdMarcaDispositivo { get; set; }
    [Column("Especificaciones")]
    [MaxLength(100)]
    public string? Especificaciones { get; set; }
    [Column("NumeroSerie")]
    [MaxLength(50)]
    public string? NumeroSerie { get; set; }
    [Column("Garantia")]
    [Required]
    public DateOnly Garantia { get; set; }
    [Column("Observacion")]
    [MaxLength(1000)]
    public string? Observacion { get; set; }
    [Column("Activo")]
    [Required]
    public bool Activo { get; set; }
    [Column("IdUsuarioRegistro")]
    [Required]
    public int IdUsuarioRegistro { get; set; }
    [Column("FechaRegistro")]
    [Required]
    public DateTime FechaRegistro { get; set; }
    [Column("IdUsuarioActualiza")]
    public int? IdUsuarioActualiza { get; set; }
    [Column("FechaActualizacion")]
    public DateTime? FechaActualizacion { get; set; }

}
