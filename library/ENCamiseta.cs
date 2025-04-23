using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCamiseta
    {
        private int id;
        private string nombre;
        private string talla;
        private float precio;
        private int stock;
        private int categoria; // --> Categoria

        public bool Create();
        public bool Delete();
        public bool Update();
        public bool Read();
        public bool AddToCart();
        public bool DeleteFromCart();
    }
}
