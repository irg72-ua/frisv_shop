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

        public static List<ENSubasta> ObtenerSubastasFiltradas(string filtro)
        {
            CADSubasta cad = new CADSubasta();
            return cad.ObtenerSubastas(filtro);
        }
    }
}
