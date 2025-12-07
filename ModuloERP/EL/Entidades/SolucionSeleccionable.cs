using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EL.Entidades
{
    public class SolucionSeleccionable
    {
            public int IdSolucion { get; set; }
            public string NombreSolucion { get; set; } = null!;
            public bool EstaSeleccionada { get; set; }
    }
}
