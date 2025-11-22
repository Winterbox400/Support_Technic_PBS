using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Presupuestos")]
public partial class Presupuesto
{
    [Key]
    [Column("IdPresupuesto")]
    public int IdPresupuesto { get; set; }
    [Column("NumeroConsecutivo")]
    [Required]
    public int NumeroConsecutivo { get; set;}
    [Column("IdOrdenTrabajo")]
    public int? IdOrdenTrabajo { get; set; }
    [Column("FechaPresupuesto")]
    [Required]
    public DateTime FechaPresupuesto { get; set; }
    [Column("Observacion")]
    [MaxLength(1000)]
    public string? Observacion { get; set; }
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
