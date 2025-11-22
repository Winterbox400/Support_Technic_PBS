using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Servicios")]
public partial class Servicio
{
    [Key]
    [Column("IdServicio")]
    public int IdServicio { get; set; }
    [Column("CodigoServicio")]
    [Required]
    [MaxLength(50)]
    public string CodigoServicio { get; set; } = null!;
    [Column("Nombre")]
    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = null!;
    [Column("Precio")]
    [Required]
    public decimal Precio { get; set; }
    [Column("Duracion")]
    [Required]
    public decimal Duracion { get; set; }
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
    public DateTime? FechaActualización { get; set; }

}
