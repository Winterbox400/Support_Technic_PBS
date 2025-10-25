using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string CodigoProducto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal PrecioCompra { get; set; }

    public decimal? PrecioVenta { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistro { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<DetallePresupuesto> DetallePresupuestos { get; set; } = new List<DetallePresupuesto>();
}
