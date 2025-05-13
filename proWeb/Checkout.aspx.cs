using System;
using System.Collections.Generic;

namespace proWeb
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Limpiar el carrito después de simular el pago
                Session["Carrito"] = null;
            }
        }
    }
}
