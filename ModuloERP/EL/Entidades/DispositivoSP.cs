using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace EL.Entidades
{
    public class DispositivoSP
    {
        [Key]
        public int IdDispositivo { get; set; }
        [MaxLength(100)]
        public string Modelo { get; set; }
    }
}
