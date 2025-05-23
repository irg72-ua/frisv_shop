using System;
using System.Web.UI;
using library;
using System.Security.Cryptography;
using System.Text;

namespace proWeb
{
    public partial class Registro : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string username = txtUsername.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            try
            {
                // Validación básica
                if (string.IsNullOrEmpty(email)) throw new ArgumentException("El email es obligatorio");
                if (string.IsNullOrEmpty(password)) throw new ArgumentException("La contraseña es obligatoria");
                if (password != confirmPassword) throw new ArgumentException("Las contraseñas no coinciden");
                if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario es obligatorio");
                if (string.IsNullOrEmpty(direccion)) throw new ArgumentException("La dirección es obligatoria");

                // Validar formato email
                if (!IsValidEmail(email)) throw new ArgumentException("Formato de email inválido");

                // Verificar si el email ya existe
                CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
                ENUsuarioRegistrado usuarioCheck = new ENUsuarioRegistrado { Email = email };
                if (cad.LeerPorEmail(usuarioCheck))
                {
                    throw new ArgumentException("El email ya está registrado");
                }

                // Crear nuevo usuario con contraseña hasheada
                ENUsuarioRegistrado nuevoUsuario = new ENUsuarioRegistrado(
                    username,
                    email,
                    password,  // El constructor aplica el hash automáticamente
                    direccion
                );

                // Guardar en base de datos
                if (cad.CrearUsuario(nuevoUsuario))
                {
                    Session["UsuarioTemporal"] = nuevoUsuario; // Opcional para confirmación

                    // Mostrar modal de éxito y configurar redirección
                    MostrarMensajeExito();
                }
                else
                {
                    throw new Exception("Error al guardar el usuario en la base de datos");
                }
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError($"Error inesperado: {ex.Message}");
                // Registrar error en logs (implementar según necesidad)
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void MostrarMensajeExito()
        {
            // Limpiar el formulario
            LimpiarFormulario();

            // Ejecutar JavaScript para mostrar el modal de éxito
            string script = @"
                <script type='text/javascript'>
                    window.onload = function() {
                        mostrarModalExito();
                    };
                </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "MostrarExito", script);
        }

        private void LimpiarFormulario()
        {
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtUsername.Text = "";
            txtDireccion.Text = "";
        }
    }
}