using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EL.Entidades;

[Table("DetallePresupuesto")]
public partial class DetallePresupuesto
{
    [Key]
    [Column("IdDetallePresupuesto")]
    public int IdDetallePresupuesto { get; set; }
    [Column("IdPresupuesto")]
    public int IdPresupuesto { get; set; }
    [Column("IdProducto")]
    public int? IdProducto { get; set; }
    [Column("IdServicio")]
    public int? IdServicio { get; set; }
    [Column("Cantidad")]
    [Required]
    public byte Cantidad { get; set; }
    [Column("PrecioUnitario")]
    public decimal? PrecioUnitario { get; set; }

   
}
