using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EL.Entidades
{
    [Table("vOrdenTrabajo")]
    public class vOrdenTrabajo
    {
        [Key]
        public int IdOrdenTrabajo { get; set; }
        public int? NumeroConsecutivo { get; set; }
        public int? IdCliente { get; set; }
        [MaxLength(200)]
        public string? NombreCliente { get; set; }
        [MaxLength(20)]
        public string? TelefonoCliente { get; set; }
        [MaxLength(150)]
        public string? Correo { get; set; }
        [MaxLength (300)]
        public string? Direccion { get; set; }
        public int? IdMarcaDispositivo { get; set; }
        [MaxLength(50)]
        public string? Nombre { get; set; }
        public int? IdDispositivo { get; set; }
        [MaxLength(100)]
        public string? Modelo { get; set; }
        [MaxLength(100)]
        public string? Especificaciones { get; set; }
        [MaxLength(50)]
        public string? NumeroSerie { get; set; }
        public bool Garantia { get; set; }
        public int? IdUsuario { get; set; }
        [MaxLength(75)]
        public string? NombreCorriente { get; set; }
        [MaxLength(20)]
        public string? Telefono { get; set; }
        public DateTime FechaRecibido { get; set; }
        public DateTime? FechaOrdenTrabajo { get; set; }
        public bool RestaurarDispositivo { get; set; }
        [MaxLength(5000)]
        public string? Observaciones { get; set; }
        public int? IdFalla { get; set; }
        [MaxLength(250)]
        public string? NombreProblema { get; set; }
        public int? IdSolucion { get; set; }
        [MaxLength(250)]
        public string? NombreSolucion { get; set; }
        public bool Activo { get; set; }
        public int? IdUsuarioRegistra { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public int? IdUsuarioActualiza { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
