using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    // Esta clase representa a un usuario público dentro del sistema (por ejemplo, un cliente que solo consulta).
    // Funciona como una capa de entidad (EN) que expone métodos estáticos para interactuar con los datos públicos disponibles.
    public class ENUsuarioPublico
    {
        // Atributo privado que almacena el ID del usuario
        private int _id;

        // Propiedad pública para acceder o modificar el ID del usuario
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        // Constructor vacío: se puede usar cuando no es necesario inicializar nada al crear el objeto
        public ENUsuarioPublico() { }

        // Constructor que permite inicializar el objeto directamente con un ID
        public ENUsuarioPublico(int id)
        {
            _id = id;
        }

        // Método estático que devuelve todas las camisetas disponibles
        public static List<ENCamiseta> ObtenerTodasLasCamisetas()
        {
            CADUsuarioPublico cad = new CADUsuarioPublico(); // Instancia de la clase que accede a los datos
            return cad.ObtenerCamisetas(); // Llama al método correspondiente y devuelve la lista
        }

        // Método estático que busca camisetas por nombre (texto parcial)
        public static List<ENCamiseta> BuscarCamisetasPorNombre(string nombre)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico(); // Se crea instancia del CAD
            return cad.BuscarCamisetasPorNombre(nombre); // Se devuelve el resultado filtrado
        }

        // Método estático para obtener una sola camiseta a partir de su ID
        public static ENCamiseta ObtenerCamisetaPorId(int id)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCamisetaPorId(id);
        }

        // Método para obtener todas las cajas sorpresa disponibles
        public static List<ENCajaSorpresa> ObtenerTodasLasCajas()
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCajas();
        }

        // Método para obtener una sola caja sorpresa por su ID
        public static ENCajaSorpresa ObtenerCajaPorId(int id)
        {
            CADUsuarioPublico cad = new CADUsuarioPublico();
            return cad.ObtenerCajaPorId(id);
        }
    }
}
