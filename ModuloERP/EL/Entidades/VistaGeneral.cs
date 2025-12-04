using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EL.Entidades
{
    [Table("VistaGeneral")]
    public partial class VistaGeneral
    {
        [Column("IdPresupuesto")]
        public int? IdPresupuesto { get; set; }
        [Column("ConsecutivoPresupuesto")]
        public int? ConsecutivoPresupuesto { get; set; }
        [Column("FechaPresupuesto")]
        public DateTime? FechaPresupuesto { get; set; }
        [Column("IdOrdenTrabajo")]
        public int? IdOrdenTrabajo { get; set; }
        [Column("ConsecutivoOrdenTrabajo")]
        public int? ConsecutivoOrdenTrabajo { get; set; }
        [Column("FechaRecibido")]
        public DateTime? FechaRecibido { get; set; }
        [Column("FechaOrdenTrabajo")]
        public DateTime? FechaOrdenTrabajo { get; set; }
        [Column("Actividad")]
        public bool? Actividad { get; set; }
        [Column("RestaurarDispositivo")]
        public bool? RestaurarDispositivo { get; set; }
        [Key]
        [Column("IdDispositivo")]
        public int? IdDispositivo { get; set; }
        [Column("Modelo")]
        [MaxLength(100)]
        public string? Modelo { get; set; }
        [Column("IdCliente")]
        public int? IdCliente { get; set; }
        [Column("Cliente")]
        [Required]
        [MaxLength(200)]
        public string? Cliente { get; set; } = null!;
        [Column("Telefono")]
        [Required]
        [MaxLength(20)]
        public string? Telefono { get; set; } = null!;
        [Column("Correo")]
        [Required]
        [MaxLength(150)]
        public string? Correo { get; set; } = null!;
        [Column("Marca")]
        [Required]
        [MaxLength(50)]
        public string? Marca { get; set; } = null!;
        [Column("Especificaciones")]
        [MaxLength(100)]
        public string? Especificaciones { get; set; }
        [Column("NumeroSerie")]
        [MaxLength(50)]
        public string? NumeroSerie { get; set; }
        [Column("Garantia")]
        [Required]
        public bool? Garantia { get; set; }
    }
}
