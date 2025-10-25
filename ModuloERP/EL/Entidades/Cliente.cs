using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Direccion { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistra { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<Dispositivo> Dispositivos { get; set; } = new List<Dispositivo>();
}
