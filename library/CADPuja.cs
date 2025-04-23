using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class CADPuja
    {
        public static ENPuja ObtenerPuja(int idPuja);
        public static List<ENPuja> ObtenerPujasPorSubasta(int idSubasta);
        public static List<ENPuja> ObtenerPujasPorUsuario(int idUsuario);

        public static void InsertarPuja(ENPuja puja);
        public static void ActualizarPuja(ENPuja puja);
        public static void EliminarPuja(int idPuja);
    }
}
