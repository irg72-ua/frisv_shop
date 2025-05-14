using System;

namespace library
{
    public class ENSubasta
    {
        public int Id { get; set; }
        public int CamisetaId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal PrecioInicial { get; set; }
        public decimal PrecioActual { get; set; }
        public string Estado { get; set; }

        // Datos adicionales de la camiseta relacionados con la subasta
        public string NombreCamiseta { get; set; }
        public string Talla { get; set; }
        public string Imagen { get; set; }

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
