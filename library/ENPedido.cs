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
        private int[] productos;
        private float precioTotal;
        private int deUsuario; // --> Usuario
        private int envio; // --> Envio

        public bool Create();
        public bool Delete();
        public bool Update();
        public bool Read();
    }
}
