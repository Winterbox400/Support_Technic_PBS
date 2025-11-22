using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("OrdenTrabajoFallas")]
public partial class OrdenTrabajoFalla
{
    [Key]
    [Column("IdOrdenTrabajoFalla")]
    public int IdOrdenTrabajoFalla { get; set; }
    [Column("IdOrdenTrabajo")]
    public int? IdOrdenTrabajo { get; set; }
    [Column("IdFalla")]
    public int? IdFalla { get; set; }


}
