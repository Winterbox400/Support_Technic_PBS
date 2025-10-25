using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NombreCorriente { get; set; } = null!;

    public string Username { get; set; } = null!;

    public byte[] UserPassword { get; set; } = null!;

    public int? IdRol { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistra { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Role? IdRolNavigation { get; set; }
}
