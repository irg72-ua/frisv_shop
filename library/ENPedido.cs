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
        private Dictionary<int, int> productos; //Id, Cantidad
        private float precioTotal;
        private int deUsuario; // --> Usuario
        private int envio; // --> Envio

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public Dictionary<int, int> Productos
        {
            get { return productos; }
            set { productos = value; }
        }

        public float PrecioTotal
        {
            get { return precioTotal; }
            set { precioTotal = value; }
        }

        public int DeUsuario
        {
            get { return deUsuario; }
            set { deUsuario = value; }
        }

        public int Envio
        {
            get { return envio; }
            set { envio = value; }
        }

        public bool Create()
        {
            return new CADPedido().Create(this);
        }

        public bool Update()
        {
            return new CADPedido().Update(this);
        }
        public bool Delete()
        {
            return new CADPedido().Delete(this);
        }
        public bool Read()
        {
            return new CADPedido().Read(this);
        }
    }
}
