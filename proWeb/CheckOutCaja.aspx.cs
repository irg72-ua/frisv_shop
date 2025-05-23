using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;

namespace proWeb
{
    public partial class CheckOutCaja : System.Web.UI.Page
    {
        // Evento que se ejecuta cada vez que la página se carga
        protected void Page_Load(object sender, EventArgs e)
        {
            // Se verifica si es la primera vez que se carga la página y no un postback (evento de botón, etc.)
            if (!IsPostBack)
            {
                // Se intenta obtener de la sesión el objeto "CajaSeleccionada" y se convierte al tipo ENCajaSorpresa
                var caja = Session["CajaSeleccionada"] as ENCajaSorpresa;

                // Si la caja fue encontrada en sesión (no es null)
                if (caja != null)
                {
                    // Se asignan los valores al label del nombre y precio, y a la imagen de la caja
                    lblNombre.Text = caja.Nombre;
                    lblPrecio.Text = caja.Precio.ToString("0.00") + " €"; // Precio formateado a dos decimales con símbolo €
                    imgCaja.ImageUrl = caja.ImagenUrl;
                }
                else
                {
                    // Si no hay caja seleccionada en sesión, se muestra mensaje y se deshabilita el botón de pagar
                    lblNombre.Text = "No se seleccionó ninguna caja.";
                    btnPagar.Enabled = false;
                }
            }
        }

        // Evento que se ejecuta al hacer clic en el botón "Pagar Ahora"
        protected void btnPagar_Click(object sender, EventArgs e)
        {
            // Redirige al usuario a la página ResultadoCaja.aspx después de hacer clic en pagar
            Response.Redirect("ResultadoCaja.aspx");
        }
    }
}