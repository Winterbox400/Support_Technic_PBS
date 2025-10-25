using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class OrdenTrabajoFalla
{
    public int IdOrdenTrabajoFalla { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int? IdFalla { get; set; }

    public virtual Falla? IdFallaNavigation { get; set; }

    public virtual OrdenTrabajo? IdOrdenTrabajoNavigation { get; set; }
}
