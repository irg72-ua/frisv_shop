using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class CADValidacion
    {
        public static ENValidacion ObtenerValidacionPorUsuario(int idUsuario);
        public static ENValidacion ObtenerValidacionPorCodigo(string codigoValidacion);

        public static void InsertarValidacion(ENValidacion validacion);
        public static void ActualizarValidacion(ENValidacion validacion);
        public static void EliminarValidacion(int idValidacion);
    }
}
