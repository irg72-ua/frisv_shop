using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using library; // Usa tu clase ENCamiseta
using System.Configuration;
using System.Data.SqlClient;

namespace proWeb
{
    public partial class Carrito : System.Web.UI.Page
    {
        private class ItemCarrito
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Talla { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Total => PrecioUnitario * Cantidad;
            public string Imagen { get; set; }
        }

        private List<ItemCarrito> CarritoActual
        {
            get
            {
                if (Session["Carrito"] == null)
                    Session["Carrito"] = new List<ItemCarrito>();
                return (List<ItemCarrito>)Session["Carrito"];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["ProductoID"] != null && Session["Talla"] != null && Session["Cantidad"] != null)
                {
                    int id = (int)Session["ProductoID"];
                    string talla = Session["Talla"].ToString();
                    int cantidad = (int)Session["Cantidad"];

                    AgregarProductoAlCarrito(id, talla, cantidad);

                    // Limpiar datos de sesión después de usarlos
                    Session.Remove("ProductoID");
                    Session.Remove("Talla");
                    Session.Remove("Cantidad");
                }

                CargarCarrito();
            }
        }

        private void AgregarProductoAlCarrito(int id, string talla, int cantidad)
        {
            // Verificar si ya está el producto con esa talla
            var existente = CarritoActual.Find(p => p.Id == id && p.Talla == talla);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                return;
            }

            // Cargar datos del producto desde la base de datos
            ENCamiseta camiseta = new ENCamiseta();
            camiseta.Id = id;
            if (camiseta.Read())
            {
                CarritoActual.Add(new ItemCarrito
                {
                    Id = id,
                    Nombre = camiseta.Nombre,
                    Talla = talla,
                    Cantidad = cantidad,
                    PrecioUnitario = Convert.ToDecimal(camiseta.Precio),
                    Imagen = camiseta.Imagen

                });
            }
        }

        private void CargarCarrito()
        {
            gridCarrito.DataSource = CarritoActual;
            gridCarrito.DataBind();

            if (CarritoActual.Count == 0)
            {
                lblEmptyCart.Visible = true;
            }

            decimal subtotal = 0;
            foreach (var item in CarritoActual)
            {
                subtotal += item.Total;
            }

            lblSubtotal.Text = subtotal.ToString("C");
            lblTotal.Text = subtotal.ToString("C"); // Aquí puedes restar puntos si se usan
        }

        protected void gridCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            string talla = ""; // No se puede obtener desde aquí directamente (mejorar si se indexa por ID+Talla)

            var item = CarritoActual.Find(p => p.Id == id);

            if (item != null)
            {
                switch (e.CommandName)
                {
                    case "Remove":
                        CarritoActual.Remove(item);
                        break;
                    case "Increment":
                        item.Cantidad++;
                        break;
                    case "Decrement":
                        if (item.Cantidad > 1)
                            item.Cantidad--;
                        break;
                }
            }

            CargarCarrito();
        }
    }
}
