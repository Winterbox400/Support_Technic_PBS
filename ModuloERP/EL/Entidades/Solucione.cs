using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Solucione
{
    public int IdSolucion { get; set; }

    public string NombreSolucion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<OrdenTrabajoSolucione> OrdenTrabajoSoluciones { get; set; } = new List<OrdenTrabajoSolucione>();
}
