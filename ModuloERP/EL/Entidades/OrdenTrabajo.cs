using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class OrdenTrabajo
{
    public int IdOrdenTrabajo { get; set; }

    public int NumeroConsecutivo { get; set; }

    public int? IdDispositivo { get; set; }

    public DateTime FechaRecibido { get; set; }

    public DateTime FechaOrdenTrabajo { get; set; }

    public bool RestaurarDispositivo { get; set; }

    public string? Observaciones { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistra { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Dispositivo? IdDispositivoNavigation { get; set; }

    public virtual ICollection<OrdenTrabajoFalla> OrdenTrabajoFallas { get; set; } = new List<OrdenTrabajoFalla>();

    public virtual ICollection<OrdenTrabajoSolucione> OrdenTrabajoSoluciones { get; set; } = new List<OrdenTrabajoSolucione>();

    public virtual ICollection<Presupuesto> Presupuestos { get; set; } = new List<Presupuesto>();
}
