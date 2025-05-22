using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;

namespace proWeb
{
    public partial class ResultadoCaja : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                

                // Obtener camiseta aleatoria
                var camiseta = ENCamiseta.ObtenerCamisetaAleatoria();
                if (camiseta != null)
                {
                    Session["CamisetaSorpresa"] = camiseta;

                    imgCamiseta.ImageUrl = camiseta.Imagen;
                   
                }
                else
                {
                    lblEquipo.Text = "No se pudo obtener una camiseta.";
                    lblTemporada.Text = "";
                }
            }
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            
            Session.Remove("CamisetaSorpresa");
            Response.Redirect("Checkout.aspx");
        }
    }
}
    
