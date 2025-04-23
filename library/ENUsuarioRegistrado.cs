using System;

namespace Library
{
    public class ENUsuarioRegistrado
    {
        public int Id {  get; set; }
        public string Nombre {  get; set; }
        public string Email {  get; set; }
        public string Contrasenya {  get; set; }
        public string Direccion {  get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool EsAdmin {  get; set; }

        public ENUsuarioRegistrado() {
            FechaRegistro = DateTime.Now;
            EsAdmin = false;
        }
        public ENUsuarioRegistrado(int id, string nombre, string email, string contra, string dir, DateTime fechaReg, bool Admin) {
            Id = id;
            Nombre = nombre;
            Email = email;
            Contrasenya = contra;
            Direccion = dir;
            FechaRegistro = fechaReg;
            EsAdmin = Admin;
        }

        public ENUsuarioRegistrado(string nombre, string email, string contra, string dir)
        {
            Nombre = nombre;
            Email = email;
            Contrasenya = contra;
            Direccion = dir;
            FechaRegistro = DateTime.Now;
            EsAdmin = false;
        }


        public bool ValidarCreedenciales() {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return (cad.LeerPorEmail(this) && this.Contrasenya == cad.ObtenerContrasenyaPorEmail(this.Email));
        }

        public bool ActualizarDatos()
        {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return cad.Actualizar(this);
        }

    }
}
