using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Presupuesto
{
    public int IdPresupuesto { get; set; }

    public int NumeroConsecutivo { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public DateTime FechaPresupuesto { get; set; }

    public string? Observacion { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistra { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<DetallePresupuesto> DetallePresupuestos { get; set; } = new List<DetallePresupuesto>();

    public virtual OrdenTrabajo? IdOrdenTrabajoNavigation { get; set; }
}
