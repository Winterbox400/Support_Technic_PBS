using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("OrdenTrabajoSoluciones")]
public partial class OrdenTrabajoSolucione
{
    [Key]
    [Column("IdOrdenTrabajoSolucion")]
    public int IdOrdenTrabajoSolucion { get; set; }
    [Column("IdOrdenTrabajo")]
    public int? IdOrdenTrabajo { get; set; }
    [Column("IdSolucion")]
    public int? IdSolucion { get; set; }

    
}
