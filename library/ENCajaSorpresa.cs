using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class CajaSorpresaEN
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public void AñadirProducto(); // solo cabecera
        public void QuitarProducto(); // solo cabecera
    }
}
