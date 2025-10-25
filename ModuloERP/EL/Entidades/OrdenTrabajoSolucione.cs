using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class OrdenTrabajoSolucione
{
    public int IdOrdenTrabajoSolucion { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int? IdSolucion { get; set; }

    public virtual OrdenTrabajo? IdOrdenTrabajoNavigation { get; set; }

    public virtual Solucione? IdSolucionNavigation { get; set; }
}
