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
            var usuario = new ENUsuarioRegistrado { Email = email };
            
            bool loginOk = false;

            try
            {
                // 1) Obtengo pwd o lanzo UsuarioNoEncontradoException
                string claveBD = usuario.ObtenerContrasenyaPorEmail(email);

                // 2) Compruebo contraseña
                if (claveIntroducida != claveBD)
                {
                    lblError.Text = "Contraseña incorrecta";
                    return;
                }

                //Cargamos el usuario con todos sus atributos
                usuario.LeerPorEmail();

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