using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Library;
using library.Excepciones;


namespace proWeb
{
    public partial class Sesion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null)
            {
                Response.Redirect("~/Site1.Master.aspx");
            }
        }
        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid) return;

            string email = txtCorreo.Text.Trim();
            string claveIntroducida = txtContrasena.Text;
            var cad = new CADUsuarioRegistrado();
            bool loginOk = false;

            try
            {
                // 1) Obtengo pwd o lanzo UsuarioNoEncontradoException
                string claveBD = cad.ObtenerContrasenyaPorEmail(email);

                // 2) Compruebo contraseña
                if (claveBD != claveIntroducida)
                {
                    lblError.Text = "Contraseña incorrecta.";
                    return;
                }

                // 3) Cargo el usuario completo
                var usuario = new ENUsuarioRegistrado { Email = email };
                if (!cad.LeerPorEmail(usuario))
                {
                    lblError.Text = "No se pudieron cargar los datos del usuario.";
                    return;
                }

                Session["Usuario"] = usuario;
                loginOk = true;
            }
            catch (UsuarioNoEncontradoException exUsr)
            {
                lblError.Text = exUsr.Message;
            }

            // 4) Si todo ha ido bien, redirijo *aquí*, fuera del try
            if (loginOk)
                Response.Redirect("~/Default.aspx");
        }

    }
}