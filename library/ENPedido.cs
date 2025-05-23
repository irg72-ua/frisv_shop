using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENPedido
    {
        private int id;
        private decimal precioTotal;
        private Dictionary<int, (int cantidad, string talla, decimal precioUnitario)> productos;
        private int deUsuario; // --> Usuario
        private int completado;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public Dictionary<int, (int cantidad, string talla, decimal precioUnitario)> Productos
        {
            get { return productos; }
            set { productos = value; }
        }

        public decimal PrecioTotal
        {
            get { return precioTotal; }
            set { precioTotal = value; }
        }

        public int DeUsuario
        {
            get { return deUsuario; }
            set { deUsuario = value; }
        }

        public int Completado
        {
            get { return Completado; }
            set { Completado = value; }
        }
    }
}
