using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace proWeb
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Cargar datos del usuario autenticado
                var user = ObtenerUsuarioActual(); // Método que retorna modelo de usuario
                if (user != null)
                {
                    txtEmail.Text = user.Email;
                    txtUsername.Text = user.Nombre;
                    txtDireccion.Text = user.Direccion;
                    txtPassword.Text = user.Contrasenya;
                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblStatus.Visible = false;

            // Validar contraseña si se ha ingresado
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    lblError.Text = "Las contraseñas no coinciden.";
                    lblError.Visible = true;
                    return;
                }
            }
            // Validar formato email
            if (!IsValidEmail(txtEmail.Text)) throw new ArgumentException("Formato de email inválido");

            try
            {
                var user = ObtenerUsuarioActual();
                user.Email = txtEmail.Text;
                user.Nombre = txtUsername.Text;
                user.Direccion = txtDireccion.Text;
                user.Contrasenya = txtPassword.Text;

                ActualizarUsuario(user); // Guardar en BD

                lblStatus.Text = "Perfil actualizado correctamente.";
                lblStatus.Visible = true;
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al actualizar perfil: " + ex.Message;
                lblError.Visible = true;
            }
        }

        private ENUsuarioRegistrado ObtenerUsuarioActual()
        {
            // Ejemplo: recuperar usuario a partir de sesión
            var user = (ENUsuarioRegistrado)Session["Usuario"];
            return user;
        }

        private bool ActualizarUsuario(ENUsuarioRegistrado user)
        {
            return user.ActualizarDatos();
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
    }
}