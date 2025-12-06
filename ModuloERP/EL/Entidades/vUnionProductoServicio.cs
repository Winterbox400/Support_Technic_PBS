using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EL.Entidades
{
    [Table("vUnionProductoServicio")]
    public partial class vUnionProductoServicio
    {
        [Key]
        [Column("Id")]
        public int IdProducto { get; set; }
        [Column("Codigo")]
        [Required]
        public string codigo { get; set; }
        [Column("Nombre")]
        [Required]
        public string Nombre { get; set; }
        [Column("Precio")]
        [Required]
        public decimal Precio { get; set; }
        [Column("Duracion")]
        public decimal? duracion { get;set; }
        [Column("Tipo")]
        public string Tipo { get; set; }
    }
}
