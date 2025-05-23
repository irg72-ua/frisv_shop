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
                // Recuperar la caja seleccionada de la sesión
                var caja = Session["CajaSeleccionada"] as ENCajaSorpresa;
                if (caja == null)
                {
                    Response.Redirect("Cajas.aspx");
                    return;
                }

                decimal rangoInferior = 0;
                decimal rangoSuperior = 0;

                // Definimos los rangos en función del precio de la caja
                if (caja.Precio == 50)
                {
                    rangoInferior = 40;
                    rangoSuperior = 63;
                }
                else if (caja.Precio == 60)
                {
                    rangoInferior = 50;
                    rangoSuperior = 70;
                }
                else if (caja.Precio == 75)
                {
                    rangoInferior = 65;
                    rangoSuperior = 85; 
                }
                else {
                    rangoInferior = 80;
                    rangoSuperior = 120;
                }

                var camisetas = ENCamiseta.ObtenerCamisetasFiltradasPorPrecio(rangoInferior, rangoSuperior);
                if (camisetas.Count > 0)
                {
                    var rand = new Random();
                    var camiseta = camisetas[rand.Next(camisetas.Count)];
                    Session["CamisetaSorpresa"] = camiseta;
                    imgCamiseta.ImageUrl = camiseta.Imagen;
                }
                else
                {
                    lblEquipo.Text = "No se pudo encontrar una camiseta en este rango de precio.";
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
    
