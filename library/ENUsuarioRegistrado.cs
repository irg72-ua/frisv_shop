using System;
using System.Security.Cryptography;
using System.Text;

namespace Library
{
    public class ENUsuarioRegistrado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Contrasenya { get; set; } // Propiedad pública temporalmente
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool EsAdmin { get; set; }

        public ENUsuarioRegistrado()
        {
            FechaRegistro = DateTime.Now;
            EsAdmin = false;
        }

        public ENUsuarioRegistrado(string nombre, string email, string contrasenya, string direccion)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(contrasenya) || string.IsNullOrWhiteSpace(direccion))
            {
                throw new ArgumentException("Todos los campos son obligatorios");
            }

            Nombre = nombre.Trim();
            Email = email.Trim().ToLower();
            Contrasenya = HashPassword(contrasenya); // Hashear la contraseña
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

        public bool ValidarCredenciales()
        {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return cad.LeerPorEmail(this) && Contrasenya == cad.ObtenerContrasenyaPorEmail(Email);
        }

        public bool ActualizarDatos()
        {
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            return cad.Actualizar(this);
        }
    }
}