using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("OrdenTrabajos")]
public partial class OrdenTrabajo
{
    [Key]
    [Column("IdOrdenTrabajo")]
    public int IdOrdenTrabajo { get; set; }
    [Column("NumeroConsecutivo")]
    [Required]
    public int NumeroConsecutivo { get; set; }
    [Column("IdDispositivo")]
    public int? IdDispositivo { get; set; }
    [Column("IdUsuario")]

    public int? IdUsuario { get; set; }
    [Column("FechaRecibido")]
    [Required]
    public DateTime FechaRecibido { get; set; }
    [Column("FechaOrdenTrabajo")]
    [Required]
    public DateTime FechaOrdenTrabajo { get; set; }
    [Column("RestaurarDispositivo")]
    [Required]
    public bool RestaurarDispositivo { get; set; }
    [Column("Observaciones")]
    [MaxLength(5000)]
    public string? Observaciones { get; set; }
    [Column("Actividad")]
    public bool? Actividad { get; set; }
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
