using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Role
{
    public int IdRol { get; set; }

    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
