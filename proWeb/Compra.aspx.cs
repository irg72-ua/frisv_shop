using System;
using System.Web.UI;
using Library;
using library;
using System.Collections.Generic;

namespace proWeb
{
    public partial class Compra : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!int.TryParse(Request.QueryString["id"], out int id))
                {
                    MostrarError("Producto no especificado");
                    return;
                }
                CargarCamiseta(id);
            }
        }

        private void CargarCamiseta(int id)
        {
            try
            {
                ENCamiseta camiseta = new ENCamiseta { Id = id };
                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = $"{camiseta.Precio:0.00} €";
                    imgMain.ImageUrl = camiseta.Imagen;
                }
                else
                {
                    MostrarError("Producto no encontrado");
                    imgMain.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error cargando producto: {ex.Message}");
            }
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