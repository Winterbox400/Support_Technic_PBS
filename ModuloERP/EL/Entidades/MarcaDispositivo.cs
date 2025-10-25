using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class MarcaDispositivo
{
    public int IdMarcaDispositivo { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Dispositivo> Dispositivos { get; set; } = new List<Dispositivo>();
}
