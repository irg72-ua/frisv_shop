using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCajaSorpresa
    {
        
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public ENCajaSorpresa() { }

        public ENCajaSorpresa(int id, string nombre, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }
        public static List<ENCajaSorpresa> ObtenerCajasFiltradas(string filtro)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.ObtenerCajas(filtro);
        }
        public static bool InsertarCaja(ENCajaSorpresa caja)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.InsertarCaja(caja); 
        }
        public static bool EliminarCaja(int id)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.EliminarCaja(id); 
        }
    }
}
