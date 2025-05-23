using System;
using System.Web.UI;
using library;
using library.Excepciones;
using System.Security.Cryptography;
using System.Text;

namespace proWeb
{
    public partial class Sesion : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid) return;

            string email = txtCorreo.Text.Trim();
            string claveIntroducida = txtContrasena.Text;
            bool loginOk = false;

            try
            {
                // Validar formato email
                if (!IsValidEmail(txtCorreo.Text)) throw new ArgumentException("Formato de email inválido");

                // 1. Obtener contraseña hasheada desde la BD usando CAD
                CADUsuarioRegistrado cadUsuario = new CADUsuarioRegistrado();
                string claveBD = cadUsuario.ObtenerContrasenyaPorEmail(email);  // Esto devuelve el hash almacenado

                // 2. Hashear la contraseña introducida para comparar
                string hashClaveIntroducida = HashPassword(claveIntroducida);

                // 3. Comparar hashes
                if (hashClaveIntroducida != claveBD)
                {
                    lblError.Text = "Contraseña incorrecta";
                    lblError.Visible = true;
                    return;
                }

                // 4. Cargar datos completos del usuario usando CAD
                ENUsuarioRegistrado usuario = new ENUsuarioRegistrado { Email = email };
                if (cadUsuario.LeerPorEmail(usuario))
                {
                    Session["Usuario"] = usuario;
                    loginOk = true;
                }
                else
                {
                    throw new UsuarioNoEncontradoException(email);
                }
            }
            catch (UsuarioNoEncontradoException ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema: " + ex.Message;
                lblError.Visible = true;
            }

            if (loginOk)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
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
    }
}