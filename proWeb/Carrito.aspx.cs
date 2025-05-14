using System;
using System.Collections.Generic;
using System.Web.UI;
using Library;
using library;
using System.Web.UI.WebControls;

namespace proWeb
{
    public partial class Carrito : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCarrito();
                CalcularTotales();
            }
        }

        private void CargarCarrito()
        {
            try
            {
                List<ENCarrito> carrito;

                if (Session["Usuario"] != null)
                {
                    ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                    carrito = new CADCarrito().ObtenerCarritoPorUsuario(usuario.Id);
                }
                else
                {
                    carrito = (List<ENCarrito>)Session["Carrito"] ?? new List<ENCarrito>();
                }

                gridCarrito.DataSource = carrito;
                gridCarrito.DataBind();
                lblEmptyCart.Visible = carrito.Count == 0;
            }
            catch (Exception ex)
            {
                MostrarError($"Error al cargar el carrito: {ex.Message}");
            }
        }

        protected void gridCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int idItem = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "Remove")
                {
                    EliminarItem(idItem);
                }
                else if (e.CommandName == "Increment" || e.CommandName == "Decrement")
                {
                    ActualizarCantidad(idItem, e.CommandName == "Increment");
                }

                CargarCarrito();
                CalcularTotales();
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }
        }

        private void EliminarItem(int idItem)
        {
            if (Session["Usuario"] != null)
            {
                new CADCarrito().EliminarItem(idItem);
            }
            else
            {
                List<ENCarrito> carrito = (List<ENCarrito>)Session["Carrito"];
                carrito.RemoveAll(c => c.Id == idItem);
                Session["Carrito"] = carrito;
            }
        }

        private void ActualizarCantidad(int idItem, bool incrementar)
        {
            ENCarrito item = ObtenerItem(idItem);

            if (item != null)
            {
                item.Cantidad += incrementar ? 1 : -1;

                if (item.Cantidad < 1) item.Cantidad = 1;

                if (Session["Usuario"] != null)
                {
                    new CADCarrito().ActualizarCantidad(item);
                }
            }
        }

        private ENCarrito ObtenerItem(int idItem)
        {
            if (Session["Usuario"] != null)
            {
                return new CADCarrito().ObtenerItemPorId(idItem);
            }
            else
            {
                List<ENCarrito> carrito = (List<ENCarrito>)Session["Carrito"];
                return carrito.Find(c => c.Id == idItem);
            }
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;
            List<ENCarrito> carrito;

            if (Session["Usuario"] != null)
            {
                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                carrito = new CADCarrito().ObtenerCarritoPorUsuario(usuario.Id);
            }
            else
            {
                carrito = (List<ENCarrito>)Session["Carrito"] ?? new List<ENCarrito>();
            }

            foreach (ENCarrito item in carrito)
            {
                subtotal += item.Camiseta.Precio * item.Cantidad;
            }

            lblSubtotal.Text = subtotal.ToString("0.00") + " €";
            lblTotal.Text = subtotal.ToString("0.00") + " €";
        }

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            try
            {
                List<ENCarrito> carrito;

                // Obtener el carrito actual
                if (Session["Usuario"] != null)
                {
                    ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                    carrito = new CADCarrito().ObtenerCarritoPorUsuario(usuario.Id);
                }
                else
                {
                    carrito = (List<ENCarrito>)Session["Carrito"] ?? new List<ENCarrito>();
                }

                // Validar que el carrito no esté vacío
                if (carrito.Count == 0)
                {
                    MostrarError("El carrito está vacío");
                    return;
                }

                // Vaciar el carrito según tipo de usuario
                if (Session["Usuario"] != null)
                {
                    ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                    new CADCarrito().EliminarCarritoPorUsuario(usuario.Id); // Método para borrar todo el carrito
                }
                else
                {
                    Session["Carrito"] = new List<ENCarrito>(); // Vaciar carrito de sesión
                }

                // Actualizar interfaz y mostrar confirmación
                CargarCarrito();
                CalcularTotales();
                lblConfirmacion.Visible = true;
                lblConfirmacion.Text = "¡Compra realizada con éxito!";
            }
            catch (Exception ex)
            {
                MostrarError($"Error al procesar el pedido: {ex.Message}");
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Visible = true;
            lblError.Text = mensaje;
        }
    }
}