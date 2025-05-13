using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENUsuarioPublico
    {
        private int _id;

       
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

       
        public ENUsuarioPublico() { }

        
        public ENUsuarioPublico(int id)
        {
            _id = id;
        }

        public static List<ENCamiseta> ObtenerTodasLasCamisetas()
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCamisetas();
        }

        public static List<ENCamiseta> BuscarCamisetasPorNombre(string nombre)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.BuscarCamisetasPorNombre(nombre);
        }

        public static ENCamiseta ObtenerCamisetaPorId(int id)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCamisetaPorId(id);
        }

        // Métodos para visualizar cajas sorpresa
        public static List<ENCajaSorpresa> ObtenerTodasLasCajas()
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCajas();
        }

        public static ENCajaSorpresa ObtenerCajaPorId(int id)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCajaPorId(id);
        }
    }
}
