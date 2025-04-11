using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Subasta
    {
        public int id { get; set; }
        public int idCamiseta { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
        public float PrecioInicio { get; set; }
        public float PrecioActual { get; set; }
        public string Estado { get; set; } // Puede ser "Activa", "Finalizada" ó "Cancelada"

        public Subasta() { }
        public void IniciarSubasta() { }
        public void ActualizarPuja(float newpuja) { }
        public void FinSubasta() { }
    }
}

