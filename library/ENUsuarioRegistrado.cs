using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class UsuarioRegistrado
    {
        public int id {  get; set; }
        public string Nombre {  get; set; }
        public string Email {  get; set; }
        public string Contrasenya {  get; set; }
        public string Direccion {  get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool EsAdmin {  get; set; }

        public UsuarioRegistrado() { }
        public void ActualizarDatos() { }
        public bool ValidarCreedenciales() { return true; }

    }
}
