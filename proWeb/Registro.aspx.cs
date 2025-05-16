using System;
using System.Web.UI;
using Library;

namespace proWeb
{
    public partial class Registro : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string username = txtUsername.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            // Validar campos requeridos
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(direccion))
            {
                MostrarError("Todos los campos son obligatorios.");
                return;
            }

            // Validar coincidencia de contraseñas
            if (password != confirmPassword)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            // Validar formato de email (opcional)
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
            }
            catch
            {
                MostrarError("El correo electrónico no es válido.");
                return;
            }

            // Verificar si el email ya está registrado
            ENUsuarioRegistrado usuario = new ENUsuarioRegistrado { Email = email };
            CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
            if (cad.LeerPorEmail(usuario))
            {
                MostrarError("El correo electrónico ya está registrado.");
                return;
            }

            // Crear nuevo usuario
            ENUsuarioRegistrado nuevoUsuario = new ENUsuarioRegistrado(username, email, password, direccion);
            bool exito = cad.CrearUsuario(nuevoUsuario);

            if (exito)
            {
                Response.Redirect("Sesion.aspx"); // Redirigir a login
            }
            else
            {
                MostrarError("Error al registrar el usuario. Inténtelo de nuevo.");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}