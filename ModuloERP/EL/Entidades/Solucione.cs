using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Soluciones")]
public partial class Solucione
{
    [Key]
    [Column("IdSolucion")]
    public int IdSolucion { get; set; }
    [Column("NombreSoluciones")]
    [MaxLength(250)]
    [Required]
    public string NombreSolucion { get; set; } = null!;
    [Column("Activo")]
    [Required]
    public bool Activo { get; set; }

}
