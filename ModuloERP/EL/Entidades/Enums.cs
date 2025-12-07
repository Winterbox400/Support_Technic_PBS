using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EL.Entidades
{
    public class Enums
    {
        public enum eIcon
        {
            success,
            warning,
            error,
            info
        }
        public enum eAlign
        {
            center,
            left,
            right,
            justify
        }
        public enum eParametros
        {
            None,
            BoqueoCuenta,
            TiempoEspera,
            HorasHabilesLaboral,
            VariablesEntorno
        }
        public enum eFormularios
        {
            
        }
        public enum ePermiso
        {
            none,
            Agregar,
            Actualizar,
            Anular
        }
    }
}
