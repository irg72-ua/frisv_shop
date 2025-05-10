using System;
using System.Collections.Generic;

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

        // Datos camiseta
        public string NombreCamiseta { get; set; }
        public string Talla { get; set; }
        public string Imagen { get; set; }
        public static ENSubasta ObtenerPorId(int id)
        {
            CADSubasta cad = new CADSubasta();
            return cad.ObtenerSubastaPorId(id);
        }
        public static void ActualizarPrecio(int idSubasta, decimal nuevoPrecio)
        {
            CADSubasta cad = new CADSubasta();
            cad.ActualizarPrecioSubasta(idSubasta, nuevoPrecio);
        }

    }
}
