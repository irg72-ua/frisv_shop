using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    // Esta clase representa las operaciones disponibles para un usuario público.
    // Sirve como un intermediario que llama a las clases CADCamiseta y CADCajaSorpresa
    // para obtener la información necesaria sin que el usuario tenga acceso directo a esas clases.

    public class CADUsuarioPublico
    {
        // Método para obtener todas las camisetas disponibles
        public List<ENCamiseta> ObtenerCamisetas()
        {
            CADCamiseta cad = new CADCamiseta(); // Se crea una instancia del acceso a datos de camisetas
            return cad.ReadAll(); // Devuelve todas las camisetas disponibles desde la base de datos
        }

        // Método para buscar camisetas por su nombre (filtro de búsqueda)
        public List<ENCamiseta> BuscarCamisetasPorNombre(string nombre)
        {
            CADCamiseta cad = new CADCamiseta();
            List<ENCamiseta> todas = cad.ReadAll(); // Obtiene todas las camisetas
            // Filtra las camisetas cuyo nombre contiene el texto buscado (sin importar mayúsculas/minúsculas)
            return todas.Where(c => c.Nombre.ToLower().Contains(nombre.ToLower())).ToList();
        }

        // Método para obtener una sola camiseta por su ID
        public ENCamiseta ObtenerCamisetaPorId(int id)
        {
            CADCamiseta cad = new CADCamiseta();
            ENCamiseta camiseta = new ENCamiseta { Id = id }; // Crea un objeto camiseta con el ID
            return cad.Read(camiseta) ? camiseta : null; // Si la lectura tiene éxito, devuelve el objeto, si no, null
        }

        // Método para obtener todas las cajas sorpresa disponibles
        public List<ENCajaSorpresa> ObtenerCajas()
        {
            CADCajaSorpresa cad = new CADCajaSorpresa(); // Se crea una instancia del acceso a datos de cajas
            return cad.ObtenerCajas("precio"); // Devuelve las cajas ordenadas por precio (mayor a menor)
        }

        // Método para obtener una caja sorpresa específica por su ID
        public ENCajaSorpresa ObtenerCajaPorId(int id)
        {
            CADCajaSorpresa cad = new CADCajaSorpresa();
            // Busca la primera caja en la lista que tenga el ID indicado. Si no hay ninguna, devuelve null.
            return cad.ObtenerCajas("").FirstOrDefault(c => c.Id == id);
        }
    }
}
