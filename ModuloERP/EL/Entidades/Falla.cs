using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("Fallas")]
public partial class Falla
{
    [Key]
    [Column("IdFalla")]
    public int IdFalla { get; set; }
    [Column("NombreProblema")]
    [Required]
    [MaxLength(250)]
    public string NombreProblema { get; set; } = null!;
    [Column("Activo")]
    [Required]
    public bool Activo { get; set; }

    
}
