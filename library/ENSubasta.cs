using System;

namespace library
{
    public class ENSubasta
    {
        private int id;
        private int camisetaId;
        private DateTime fechaInicio;
        private DateTime fechaFin;
        private decimal precioInicial;
        private decimal precioActual;
        private string estado;
        private string nombreCamiseta;
        private string talla;
        private string imagen;

        public int Id { get => id; set => id = value; }
        public int CamisetaId { get => camisetaId; set => camisetaId = value; }
        public DateTime FechaInicio { get => fechaInicio; set => fechaInicio = value; }
        public DateTime FechaFin { get => fechaFin; set => fechaFin = value; }
        public decimal PrecioInicial { get => precioInicial; set => precioInicial = value; }
        public decimal PrecioActual { get => precioActual; set => precioActual = value; }
        public string Estado { get => estado; set => estado = value; }
        public string NombreCamiseta { get => nombreCamiseta; set => nombreCamiseta = value; }
        public string Talla { get => talla; set => talla = value; }
        public string Imagen { get => imagen; set => imagen = value; }

        /*
         * Recupera una subasta desde la base de datos usando su ID.
         * Usado en Puja.aspx.cs para mostrar detalles al pujar.
         */
        public static ENSubasta ObtenerPorId(int id)
        {
            CADSubasta cad = new CADSubasta();
            return cad.ObtenerSubastaPorId(id);
        }

        /*
         * Actualiza el precio actual de la subasta con un nuevo valor tras una puja.
         * Usado en Puja.aspx.cs después de insertar la puja.
         */
        public static void ActualizarPrecio(int idSubasta, decimal nuevoPrecio)
        {
            CADSubasta cad = new CADSubasta();
            cad.ActualizarPrecioSubasta(idSubasta, nuevoPrecio);
        }
    }
}
