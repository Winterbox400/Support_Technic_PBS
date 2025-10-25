using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Falla
{
    public int IdFalla { get; set; }

    public string NombreProblema { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<OrdenTrabajoFalla> OrdenTrabajoFallas { get; set; } = new List<OrdenTrabajoFalla>();
}
