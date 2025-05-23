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
                // Verifico si se obtuvo correctamente
                if (camiseta != null)
                {
                    Session["CamisetaSorpresa"] = camiseta;
                    // Asigno la imagen al control imgCamiseta para mostrarla al usuario
                    imgCamiseta.ImageUrl = camiseta.Imagen;
                   
                }
                else
                {
                    // Si no se pudo obtener la camiseta, informo al usuario
                    lblEquipo.Text = "No se pudo obtener una camiseta.";
                    lblTemporada.Text = "";
                }
            }
        }
        // Este evento se lanza cuando el usuario hace clic en el botón "Confirmar"
        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            
            Session.Remove("CamisetaSorpresa");
            // Redirijo al usuario a la página de checkout para finalizar la compra
            Response.Redirect("Checkout.aspx");
        }
    }
}
    
