using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;

namespace proWeb
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bool logueado = Session["Usuario"] != null;

                // ocultar o mostrar login/registro
                hlSesion.Visible = !logueado;
                hlRegistro.Visible = !logueado;
                hlAdministrador.Visible = !logueado;

                // saludo y logout
                liBienvenida.Visible = logueado;
                liLogout.Visible = logueado;
                hlCarritoIcon.Visible = logueado;

                if (logueado)
                {
                    var usr = (ENUsuarioRegistrado)Session["Usuario"];
                    lblNombre.Text = $"{usr.Nombre}";
                }
            }
        }

        // Al pulsar Cerrar Sesión:
        protected void LnkLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}