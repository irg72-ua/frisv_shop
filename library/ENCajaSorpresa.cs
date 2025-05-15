// Uso las librerías necesarias para trabajar con listas y tareas asincrónicas si hiciera falta
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    // Esta es la clase entidad de Caja Sorpresa. Representa una caja en memoria.
    public class ENCajaSorpresa
    {
        // Atributos privados (campos) de la clase
        private int _id;
        private string _nombre;
        private decimal _precio;
        private string _imagenUrl; // Nuevo campo agregado para guardar la ruta de imagen

        // Propiedad pública para acceder al campo de imagen
        public string ImagenUrl
        {
            get { return _imagenUrl; }
            set { _imagenUrl = value; }
        }

        // Propiedad pública para el ID
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        // Propiedad pública para el nombre
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        // Propiedad pública para el precio
        public decimal Precio
        {
            get { return _precio; }
            set { _precio = value; }
        }

        // Constructor vacío necesario para cuando no quiero inicializar aún
        public ENCajaSorpresa() { }

        // Constructor con parámetros para crear una caja con valores iniciales
        public ENCajaSorpresa(int id, string nombre, decimal precio, string imagenUrl)
        {
            _id = id;
            _nombre = nombre;
            _precio = precio;
            _imagenUrl = imagenUrl;
        }

        // Método estático que me permite obtener una lista de cajas aplicando un filtro
        public static List<ENCajaSorpresa> ObtenerCajasFiltradas(string filtro)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa(); // Creo un objeto de acceso a datos
            return cad.ObtenerCajas(filtro); // Llamo al método de la clase CAD y devuelvo el resultado
        }

        // Método estático para insertar una caja
        public static bool InsertarCaja(ENCajaSorpresa caja)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.InsertarCaja(caja); // Llamo al método que inserta en la base de datos
        }

        // Método estático para eliminar una caja por ID
        public static bool EliminarCaja(int id)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.EliminarCaja(id); // Llamo al método que elimina desde la base de datos
        }

        // Método estático para actualizar una caja
        public static bool ActualizarCaja(ENCajaSorpresa caja)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            return cad.ActualizarCaja(caja); // Llamo al método que actualiza en la base de datos
        }
        public static ENCajaSorpresa ObtenerCajaPorId(int id)
        {
            List<ENCajaSorpresa> cajas = ObtenerCajasFiltradas(""); // o puedes llamar a un método específico si lo tienes
            return cajas.FirstOrDefault(c => c.Id == id);
        }
    }
}
