using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using library;

namespace Library
{
    public class ENCarrito
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdCamiseta { get; set; }
        public string Talla { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaAgregado { get; set; }

        // Propiedades de navegación (opcional)
        public ENUsuarioRegistrado Usuario { get; set; }
        public ENCamiseta Camiseta { get; set; }
    }
}