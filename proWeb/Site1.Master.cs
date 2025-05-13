using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Library;

namespace proWeb
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool logueado = Session["Usuario"] != null;

            // ocultar login/registro si está logueado
            hlSesion.Visible = !logueado;
            hlRegistro.Visible = !logueado;

            // mostrar logout y nombre
            //lnkLogout.Visible = logueado;
            //lblUser.Visible = logueado;
            //if (logueado)
            //{
             //   var usr = (ENUsuarioRegistrado)Session["Usuario"];
              //  lblUser.Text = "Hola, " + usr.Nombre;
            //}
        }
    }
}