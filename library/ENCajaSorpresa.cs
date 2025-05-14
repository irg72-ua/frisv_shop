using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCajaSorpresa
    {

        private int _id;
        private string _nombre;
        private decimal _precio;
        private string _imagenUrl; // Nuevo campo

        public string ImagenUrl
        {
            get { return _imagenUrl; }
            set { _imagenUrl = value; }
        }

        
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public decimal Precio
        {
            get { return _precio; }
            set { _precio = value; }
        }

        public ENCajaSorpresa() { }

        public ENCajaSorpresa(int id, string nombre, decimal precio, string imagenUrl)
        {
            _id = id;
            _nombre = nombre;
            _precio = precio;
            _imagenUrl = imagenUrl;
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
        public static bool ActualizarCaja(ENCajaSorpresa caja)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.ActualizarCaja(caja);
        }
    }
}
