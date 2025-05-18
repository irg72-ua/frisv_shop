using library;
using System;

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
        public ENCamiseta Camiseta { get; set; }
    }
}