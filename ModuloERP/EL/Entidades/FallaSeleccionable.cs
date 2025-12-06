using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EL.Entidades
{
    public class FallaSeleccionable
    {
        public int IdFalla { get; set; }
        public string NombreProblema { get; set; } = null!;
        public bool EstaSeleccionada { get; set; }
    }
}
