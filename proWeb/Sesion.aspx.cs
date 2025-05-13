using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace proWeb
{
	public partial class Sesion : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["Usuario"] != null) {
				Response.Redirect("~/Site1.Master.aspx");
			}
		}
		protected void btnIniciarSesion_Click(object sender, EventArgs e)
		{
			string usuario = txtCorreo.Text.Trim();
			string clave = txtContrasena.Text;

			
		}
	}
}