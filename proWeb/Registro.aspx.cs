using System;
using System.Web.UI;
using library;
using System.Security.Cryptography;
using System.Text;

namespace proWeb
{
    public partial class Registro : Page
    {
        // Evento que se dispara al cargar la página
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Maneja el clic en el botón "Registrar"
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            // Recoge datos del formulario
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string username = txtUsername.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            try
            {
                // Validaciones básicas de campos obligatorios
                if (string.IsNullOrEmpty(email)) throw new ArgumentException("El email es obligatorio");
                if (string.IsNullOrEmpty(password)) throw new ArgumentException("La contraseña es obligatoria");
                if (password != confirmPassword) throw new ArgumentException("Las contraseñas no coinciden");
                if (string.IsNullOrEmpty(username)) throw new ArgumentException("El nombre de usuario es obligatorio");
                if (string.IsNullOrEmpty(direccion)) throw new ArgumentException("La dirección es obligatoria");

                // Validación del formato del email
                if (!IsValidEmail(email)) throw new ArgumentException("Formato de email inválido");

                // Verifica si el email ya existe en la base de datos
                CADUsuarioRegistrado cad = new CADUsuarioRegistrado();
                ENUsuarioRegistrado usuarioCheck = new ENUsuarioRegistrado { Email = email };
                if (cad.LeerPorEmail(usuarioCheck))
                {
                    throw new ArgumentException("El email ya está registrado");
                }

                // Crea el nuevo usuario (el constructor aplica hash a la contraseña)
                ENUsuarioRegistrado nuevoUsuario = new ENUsuarioRegistrado(
                    username,
                    email,
                    password,
                    direccion
                );

                // Guarda el usuario en la base de datos
                if (cad.CrearUsuario(nuevoUsuario))
                {
                    // Guarda temporalmente el usuario en sesión (opcional)
                    Session["UsuarioTemporal"] = nuevoUsuario;

                    // Muestra mensaje de éxito con redirección opcional
                    MostrarMensajeExito();
                }
                else
                {
                    throw new Exception("Error al guardar el usuario en la base de datos");
                }
            }
            catch (ArgumentException ex)
            {
                // Muestra errores de validación
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                // Muestra errores generales no esperados
                MostrarError($"Error inesperado: {ex.Message}");
                // Aquí podría añadirse código para loggear el error
            }
        }

        // Valida el formato de un correo electrónico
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

        // Muestra mensaje de error en pantalla
        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        // Muestra un modal de éxito y limpia el formulario
        private void MostrarMensajeExito()
        {
            LimpiarFormulario();

            // Inyecta JavaScript para mostrar un modal de éxito (definido en el .aspx)
            string script = @"
                <script type='text/javascript'>
                    window.onload = function() {
                        mostrarModalExito();
                    };
                </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "MostrarExito", script);
        }

        // Limpia todos los campos del formulario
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
