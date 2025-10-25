using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class DetallePresupuesto
{
    public int IdDetallePresupuesto { get; set; }

    public int IdPresupuesto { get; set; }

    public int? IdProducto { get; set; }

    public int? IdServicio { get; set; }

    public byte Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public virtual Presupuesto IdPresupuestoNavigation { get; set; } = null!;

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Servicio? IdServicioNavigation { get; set; }
}
