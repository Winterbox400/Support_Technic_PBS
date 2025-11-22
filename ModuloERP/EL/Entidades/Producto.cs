using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Productos")]
public partial class Producto
{
    [Key]
    [Column("IdProducto")]
    public int IdProducto { get; set; }
    [Column("CodigoProducto")]
    [Required]
    [MaxLength(50)]
    public string CodigoProducto { get; set; } = null!;
    [Column("Nombre")]
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = null!;
    [Column("PrecioCompra")]
    [Required]
    public decimal PrecioCompra { get; set; }
    [Column("PrecioVenta")]
    public decimal? PrecioVenta { get; set; }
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
