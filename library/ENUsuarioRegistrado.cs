using System;
using System.Security.Cryptography;
using System.Text;

namespace library
{
    public class ENUsuarioRegistrado
    {

        //Atributos de la clase ENUsuarioRegistrado

        private int id;
        private string nombre;
        private string email;
        private string contrasenya;
        private string direccion;
        private DateTime fechaRegistro;
        private bool esAdmin;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }
public string Contrasenya
        {
            get { return contrasenya; }
            set { contrasenya = value; }
        }
        

        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        public DateTime FechaRegistro
        {
            get { return fechaRegistro; }
            set { fechaRegistro = value; }
        }

        public bool EsAdmin
        {
            get { return esAdmin; }
            set { esAdmin = value; }
        }
        public ENUsuarioRegistrado()
        {
            FechaRegistro = DateTime.Now;
            EsAdmin = false;
        }
        // Constructor con parámetros, si algun parametro es nulo o vacío lanza una excepción
        public ENUsuarioRegistrado(string nombre, string email, string contrasenya, string direccion)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(contrasenya) || string.IsNullOrWhiteSpace(direccion))
            {
                throw new ArgumentException("Todos los campos son obligatorios");
            }

            Nombre = nombre.Trim();
            Email = email.Trim().ToLower();
            Contrasenya = HashPassword(contrasenya); // Aplicar hash aquí
            Direccion = direccion.Trim();
            FechaRegistro = DateTime.Now;
            EsAdmin = false;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }


        //Actualiza los datos del usuario registrado
        public bool ActualizarDatos()
        {
            bool actualizar = false;
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();

            if (!string.IsNullOrWhiteSpace(contrasenya))
            {
                contrasenya = HashPassword(contrasenya); // Aplica el hash antes de enviar
            }

            if (cad.Actualizar(this))
            {
                actualizar = true;
            }

            return actualizar;
        }

        //Obtene la contraseña del usuario registrado con el email
        public string ObtenerContrasenyaPorEmail(string email)
        {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return cad.ObtenerContrasenyaPorEmail(email);
        }

        public bool LeerPorEmail()
        {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return cad.LeerPorEmail(this);

        }
    }
}