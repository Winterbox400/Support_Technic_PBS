using System;
using System.Collections.Generic;

namespace EL.Entidades;

public partial class Servicio
{
    public int IdServicio { get; set; }

    public string CodigoServicio { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public decimal Duracion { get; set; }

    public bool Activo { get; set; }

    public int IdUsuarioRegistro { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int? IdUsuarioActualiza { get; set; }

    public DateTime? FechaActualización { get; set; }

    public virtual ICollection<DetallePresupuesto> DetallePresupuestos { get; set; } = new List<DetallePresupuesto>();
}
