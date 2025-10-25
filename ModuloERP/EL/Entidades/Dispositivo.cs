using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Dispositivo
{
    public int IdDispositivo { get; set; }

    public int? IdCliente { get; set; }

    public string? Modelo { get; set; }

    public int? IdMarcaDispositivo { get; set; }

    public string? Especificaciones { get; set; }

    public string? NumeroSerie { get; set; }

    public DateOnly Garantia { get; set; }

    public string? Observacion { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistro { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual MarcaDispositivo? IdMarcaDispositivoNavigation { get; set; }

    public virtual ICollection<OrdenTrabajo> OrdenTrabajos { get; set; } = new List<OrdenTrabajo>();
}
