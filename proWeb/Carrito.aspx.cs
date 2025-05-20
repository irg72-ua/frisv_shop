using System;
using System.Collections.Generic;
using System.Transactions;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;
using Library;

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
                    carrito = ENCarrito.ObtenerCarritoPorUsuario(usuario.Id);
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
                ENCarrito.EliminarItem(idItem);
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
                int nuevaCantidad = item.Cantidad + (incrementar ? 1 : -1);

                // Validar stock máximo antes de actualizar
                if (incrementar)
                {
                    ENCamiseta camiseta = new ENCamiseta { Id = item.IdCamiseta };
                    if (camiseta.Read() && nuevaCantidad > camiseta.Stock)
                    {
                        MostrarError($"No hay suficiente stock. Máximo disponible: {camiseta.Stock}");
                        return;
                    }
                }

                item.Cantidad = Math.Max(nuevaCantidad, 1);

                if (Session["Usuario"] != null)
                {
                    item.ActualizarCantidad();
                }
            }
        }

        private ENCarrito ObtenerItem(int idItem)
        {
            if (Session["Usuario"] != null)
            {
                return ENCarrito.ObtenerItemPorId(idItem);
            }
            else
            {
                List<ENCarrito> carrito = (List<ENCarrito>)Session["Carrito"];
                return carrito?.Find(c => c.Id == idItem);
            }
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;
            List<ENCarrito> carrito;

            if (Session["Usuario"] != null)
            {
                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                carrito = ENCarrito.ObtenerCarritoPorUsuario(usuario.Id);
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
                if (Session["Usuario"] == null)
                {
                    MostrarError("Debe iniciar sesión para realizar el pedido.");
                    return;
                }

                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                List<ENCarrito> carrito = ENCarrito.ObtenerCarritoPorUsuario(usuario.Id);

                if (carrito.Count == 0)
                {
                    MostrarError("El carrito está vacío");
                    return;
                }

                // Validación previa de stock
                foreach (var item in carrito)
                {
                    ENCamiseta camiseta = new ENCamiseta { Id = item.IdCamiseta };
                    if (!camiseta.Read() || item.Cantidad > camiseta.Stock)
                    {
                        MostrarError($"Stock insuficiente para: {camiseta.Nombre} (Stock disponible: {camiseta.Stock})");
                        return;
                    }
                }

                using (var transaction = new TransactionScope())
                {
                    try
                    {
                        var productosCarrito = new Dictionary<int, (int cantidad, string talla, decimal precioUnitario)>();
                        decimal precioTotal = 0;

                        // Actualización de stock y preparación de pedido
                        foreach (var item in carrito)
                        {
                            if (!ENCamiseta.ActualizarStock(item.IdCamiseta, item.Cantidad))
                            {
                                throw new Exception($"Error actualizando stock para: {item.Camiseta.Nombre}");
                            }

                            productosCarrito[item.IdCamiseta] = (item.Cantidad, item.Talla, item.Camiseta.Precio);
                            precioTotal += item.Camiseta.Precio * item.Cantidad;
                        }

                        // Creación del pedido
                        CADPedido cadPedido = new CADPedido();
                        if (!cadPedido.FormalizarPedido(usuario.Id, productosCarrito, precioTotal))
                        {
                            throw new Exception("Error al crear el pedido");
                        }

                        // Limpiar carrito solo si todo fue exitoso
                        ENCarrito.EliminarCarritoPorUsuario(usuario.Id);

                        transaction.Complete();
                        Response.Redirect("checkout.aspx");
                    }
                    catch (Exception ex)
                    {
                        MostrarError($"Error en la transacción: {ex.Message}");
                    }
                }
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
            lblConfirmacion.Visible = false;
        }
    }
}