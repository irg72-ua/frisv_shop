using System;
using System.Collections.Generic;
using System.Web.UI;
using Library;
using library;
using System.Web.UI.WebControls;

namespace proWeb
{
    public partial class Compra : System.Web.UI.Page
    {
        private ENCamiseta camiseta;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                int idCamiseta;
                if (!int.TryParse(Request.QueryString["id"], out idCamiseta))
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                camiseta = new ENCamiseta { Id = idCamiseta };

                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = camiseta.Precio.ToString("0.00") + " €";
                    imgMain.ImageUrl = camiseta.Imagen;
                }
                else
                {
                    MostrarError("Producto no encontrado.");
                }
            }
        }


        private void CargarDatosProducto()
        {
            lblNombre.Text = camiseta.Nombre;
            lblPrecio.Text = camiseta.Precio.ToString("0.00") + " €";
            imgMain.ImageUrl = camiseta.Imagen;
        }

        protected void btnAnadirCarrito_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(Request.QueryString["id"], out int idCamiseta))
                {
                    MostrarError("Producto inválido");
                    return;
                }

                int cantidad = int.TryParse(txtCantidad.Text, out int cant) ? cant : 1;
                string talla = ddlTalla.SelectedValue;

                ENCamiseta camiseta = new ENCamiseta { Id = idCamiseta };
                if (!camiseta.Read())
                {
                    MostrarError("El producto no existe");
                    return;
                }

                if (camiseta.Stock < cantidad)
                {
                    MostrarError($"Stock insuficiente. Disponible: {camiseta.Stock}");
                    return;
                }

                // Verificar si el usuario está autenticado
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("~/sesion.aspx");
                    return; // Importante para detener la ejecución
                }

                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                if (!new CADCarrito().AgregarItem(new ENCarrito
                {
                    IdUsuario = usuario.Id,
                    IdCamiseta = idCamiseta,
                    Talla = talla,
                    Cantidad = cantidad
                }))
                {
                    MostrarError("Error al agregar al carrito");
                    return;
                }

                Response.Redirect("Carrito.aspx");
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
