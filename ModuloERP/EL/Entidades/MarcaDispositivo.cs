using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades;

[Table("MarcaDispositivos")]
public partial class MarcaDispositivo
{
    [Key]
    [Column("IdMarcaDispositivo")]
    public int IdMarcaDispositivo { get; set; }
    [Column("Nombre")]
    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = null!;
    [Required]
    public bool Activo { get; set; }

}
