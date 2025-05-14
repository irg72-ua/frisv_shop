using System;

namespace Library
{
    public class ENProveedores
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Contrasenya { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Descripcion { get; set; }
        public bool EstaActivo { get; set; } 
        public string Telefono { get; set; } 
        public string Categoria { get; set; } 

        public ENProveedores()
        {
            FechaRegistro = DateTime.Now;
            EstaActivo = true; // Por defecto el proveedor está activo
        }

        public ENProveedores(int id, string nombre, string email, string contrasenya, string dir, DateTime fechaReg, string descripcion, bool estaActivo, string telefono, string categoria)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
            Contrasenya = contrasenya;
            Direccion = dir;
            FechaRegistro = fechaReg;
            Descripcion = descripcion;
            EstaActivo = estaActivo;
            Telefono = telefono;
            Categoria = categoria;
        }

        public ENProveedores(string nombre, string email, string contrasenya, string direccion, string descripcion, bool estaActivo, string telefono, string categoria)
        {
            Nombre = nombre;
            Email = email;
            Contrasenya = contrasenya;
            Direccion = direccion;
            FechaRegistro = DateTime.Now;
            Descripcion = descripcion;
            EstaActivo = estaActivo;
            Telefono = telefono;
            Categoria = categoria;
        }

        public bool ValidarCreedenciales()
        {
            CADProveedores cad = new CADProveedores();
            return (cad.LeerPorEmail(this) && this.Contrasenya == cad.ObtenerContrasenyaPorEmail(this.Email));
        }

        public bool ActualizarDatos()
        {
            CADProveedores cad = new CADProveedores();
            return cad.Actualizar(this);
        }
    }
}
