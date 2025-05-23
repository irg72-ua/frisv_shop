using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using library;

namespace proWeb
{
    public partial class Cajas : System.Web.UI.Page
    {

       
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            CargarCajas(); // Cargar siempre, para que se conecten los eventos
        }

        protected void CargarCajas()
        {
            List<ENCajaSorpresa> cajas = ENCajaSorpresa.ObtenerCajasFiltradas("");

            foreach (var caja in cajas)
            {
                // Crear contenedor col
                var col = new System.Web.UI.HtmlControls.HtmlGenericControl("div");
                col.Attributes["class"] = "col-md-4";

                // Crear tarjeta
                var card = new System.Web.UI.HtmlControls.HtmlGenericControl("div");
                card.Attributes["class"] = "card caja-card";

                // Imagen
                var img = new System.Web.UI.WebControls.Image
                {
                    ImageUrl = caja.ImagenUrl,
                    CssClass = "card-img-top",
                    AlternateText = "Imagen de " + caja.Nombre
                };

                // Body de la tarjeta
                var cardBody = new System.Web.UI.HtmlControls.HtmlGenericControl("div");
                cardBody.Attributes["class"] = "card-body";

                // Título
                var title = new System.Web.UI.HtmlControls.HtmlGenericControl("h5");
                title.Attributes["class"] = "card-title";
                title.InnerText = caja.Nombre;

                // Precio
                var precio = new System.Web.UI.HtmlControls.HtmlGenericControl("p");
                precio.Attributes["class"] = "precio-caja";
                precio.InnerText = caja.Precio.ToString("C");

                // Botón Comprar
                var btnComprar = new System.Web.UI.WebControls.Button
                {
                    Text = "Comprar",
                    CommandArgument = caja.Id.ToString(),
                    CssClass = "btn btn-primary",
                    ID = "btnComprar_" + caja.Id
                };
                btnComprar.Click += new EventHandler(ComprarCaja_Click);

                // Añadir al body
                cardBody.Controls.Add(title);
                cardBody.Controls.Add(precio);
                cardBody.Controls.Add(btnComprar);

                // Añadir todo a la tarjeta
                card.Controls.Add(img);
                card.Controls.Add(cardBody);

                // Añadir al contenedor
                col.Controls.Add(card);
                listaCajas.Controls.Add(col);
            }
        }
        protected void ComprarCaja_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int idCaja = int.Parse(btn.CommandArgument);

            // Verificamos si el usuario está autenticado
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/sesion.aspx");
                return;
            }

            // Obtenemos la caja seleccionada desde la base de datos
            CADCajaSorpresa cad = new CADCajaSorpresa();
            ENCajaSorpresa cajaSeleccionada = cad.ObtenerCajas("") 
                                                 .FirstOrDefault(c => c.Id == idCaja);

            

            // Guardamos la caja completa en sesión para usarla en la página de pago
            Session["CajaSeleccionada"] = cajaSeleccionada;

            // Redirigimos a la página donde se confirma y paga la caja
            Response.Redirect("CheckoutCaja.aspx");
        }



    }
}
    
