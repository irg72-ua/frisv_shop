using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCajaSorpresa
    {
        public ENCajaSorpresa() { }
        public ENCajaSorpresa(int id, string nombre, decimal precio) { }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public void AñadirProducto() { }
        public void QuitarProducto() { }
    }
}
