using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class CADUsuarioPublico
    {
        public List<ENCamiseta> ObtenerCamisetas()
        {
            CADCamiseta cad = new CADCamiseta();
            return cad.ReadAll(); 
        }

        public List<ENCamiseta> BuscarCamisetasPorNombre(string nombre)
        {
            CADCamiseta cad = new CADCamiseta();
            List<ENCamiseta> todas = cad.ReadAll();
            return todas.Where(c => c.Nombre.ToLower().Contains(nombre.ToLower())).ToList();
        }

        public ENCamiseta ObtenerCamisetaPorId(int id)
        {
            CADCamiseta cad = new CADCamiseta();
            ENCamiseta camiseta = new ENCamiseta { Id = id };
            return cad.Read(camiseta) ? camiseta : null; 
        }

        
        public List<ENCajaSorpresa> ObtenerCajas()
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.ObtenerCajas("precio");
        }

        public ENCajaSorpresa ObtenerCajaPorId(int id)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.ObtenerCajas("").FirstOrDefault(c => c.Id == id);
        }
    }
}
