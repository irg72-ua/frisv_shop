using System;

namespace Library
{
    public class ENProveedores
    {
        // Propiedades privadas
        private int id;
        private string nombre;
        private string email;
        private string contrasenya;
        private string direccion;
        private DateTime fechaRegistro;
        private string descripcion;
        private bool estaActivo;
        private string telefono;
        private string categoria;

        // Constructor por defecto
        public ENProveedores()
        {
            fechaRegistro = DateTime.Now;
            estaActivo = true;
        }

        // Constructor completo con ID
        public ENProveedores(int id, string nombre, string email, string contrasenya, string dir, DateTime fechaReg, string descripcion, bool estaActivo, string telefono, string categoria)
        {
            this.id = id;
            this.nombre = nombre;
            this.email = email;
            this.contrasenya = contrasenya;
            this.direccion = dir;
            this.fechaRegistro = fechaReg;
            this.descripcion = descripcion;
            this.estaActivo = estaActivo;
            this.telefono = telefono;
            this.categoria = categoria;
        }

        // Constructor sin ID
        public ENProveedores(string nombre, string email, string contrasenya, string direccion, string descripcion, bool estaActivo, string telefono, string categoria)
        {
            this.nombre = nombre;
            this.email = email;
            this.contrasenya = contrasenya;
            this.direccion = direccion;
            this.fechaRegistro = DateTime.Now;
            this.descripcion = descripcion;
            this.estaActivo = estaActivo;
            this.telefono = telefono;
            this.categoria = categoria;
        }

        // Métodos de acceso (getters y setters)

        public int GetId() => id;
        public void SetId(int value) => id = value;

        public string GetNombre() => nombre;
        public void SetNombre(string value) => nombre = value;

        public string GetEmail() => email;
        public void SetEmail(string value) => email = value;

        public string GetContrasenya() => contrasenya;
        public void SetContrasenya(string value) => contrasenya = value;

        public string GetDireccion() => direccion;
        public void SetDireccion(string value) => direccion = value;

        public DateTime GetFechaRegistro() => fechaRegistro;
        public void SetFechaRegistro(DateTime value) => fechaRegistro = value;

        public string GetDescripcion() => descripcion;
        public void SetDescripcion(string value) => descripcion = value;

        public bool GetEstaActivo() => estaActivo;
        public void SetEstaActivo(bool value) => estaActivo = value;

        public string GetTelefono() => telefono;
        public void SetTelefono(string value) => telefono = value;

        public string GetCategoria() => categoria;
        public void SetCategoria(string value) => categoria = value;

        // Métodos funcionales

        public bool ValidarCreedenciales()
        {
            CADProveedores cad = new CADProveedores();
            return (cad.LeerPorEmail(this) && this.contrasenya == cad.ObtenerContrasenyaPorEmail(this.email));
        }

        public bool ActualizarDatos()
        {
            CADProveedores cad = new CADProveedores();
            return cad.Actualizar(this);
        }
    }
}
