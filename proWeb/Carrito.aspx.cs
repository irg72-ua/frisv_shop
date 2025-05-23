using System;
using System.Collections.Generic;
using System.Transactions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web;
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

        // WebMethod para actualizar cantidad vía AJAX
        [WebMethod(EnableSession = true)]
        public static string ActualizarCantidad(int idItem, bool incrementar)
        {
            try
            {
                ENCarrito item = ObtenerItemStatic(idItem);

                if (item == null)
                    return "ERROR: Item no encontrado.";

                int nuevaCantidad = item.Cantidad + (incrementar ? 1 : -1);

                // Validar que no sea menor a 1
                if (nuevaCantidad < 1)
                    return "ERROR: La cantidad mínima es 1.";

                // Validar stock máximo antes de actualizar
                if (incrementar)
                {
                    ENCamiseta camiseta = new ENCamiseta { Id = item.IdCamiseta };
                    if (camiseta.Read() && nuevaCantidad > camiseta.Stock)
                    {
                        return $"ERROR: No hay suficiente stock. Máximo disponible: {camiseta.Stock}";
                    }
                }

                item.Cantidad = nuevaCantidad;

                if (HttpContext.Current.Session["Usuario"] != null)
                {
                    item.ActualizarCantidad();
                }

                // Calcular nuevo subtotal del item
                decimal subtotalItem = item.Camiseta.Precio * item.Cantidad;

                // Calcular totales generales
                decimal subtotalGeneral = CalcularTotalesStatic();

                return $"OK|{nuevaCantidad}|{subtotalItem:0.00}|{subtotalGeneral:0.00}";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // WebMethod para eliminar item vía AJAX  
        [WebMethod(EnableSession = true)]
        public static string EliminarItem(int idItem)
        {
            try
            {
                if (HttpContext.Current.Session["Usuario"] != null)
                {
                    ENCarrito.EliminarItem(idItem);
                }
                else
                {
                    List<ENCarrito> carrito = (List<ENCarrito>)HttpContext.Current.Session["Carrito"];
                    if (carrito != null)
                    {
                        carrito.RemoveAll(c => c.Id == idItem);
                        HttpContext.Current.Session["Carrito"] = carrito;
                    }
                }

                // Calcular totales después de eliminar
                decimal subtotalGeneral = CalcularTotalesStatic();

                // Verificar si el carrito quedó vacío
                bool carritoVacio = VerificarCarritoVacio();

                return $"OK|{subtotalGeneral:0.00}|{carritoVacio}";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Métodos auxiliares estáticos para los WebMethods
        private static ENCarrito ObtenerItemStatic(int idItem)
        {
            if (HttpContext.Current.Session["Usuario"] != null)
            {
                return ENCarrito.ObtenerItemPorId(idItem);
            }
            else
            {
                List<ENCarrito> carrito = (List<ENCarrito>)HttpContext.Current.Session["Carrito"];
                return carrito?.Find(c => c.Id == idItem);
            }
        }

        private static decimal CalcularTotalesStatic()
        {
            decimal subtotal = 0;
            List<ENCarrito> carrito;

            if (HttpContext.Current.Session["Usuario"] != null)
            {
                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)HttpContext.Current.Session["Usuario"];
                carrito = ENCarrito.ObtenerCarritoPorUsuario(usuario.Id);
            }
            else
            {
                carrito = (List<ENCarrito>)HttpContext.Current.Session["Carrito"] ?? new List<ENCarrito>();
            }

            foreach (ENCarrito item in carrito)
            {
                subtotal += item.Camiseta.Precio * item.Cantidad;
            }

            return subtotal;
        }

        private static bool VerificarCarritoVacio()
        {
            List<ENCarrito> carrito;

            if (HttpContext.Current.Session["Usuario"] != null)
            {
                ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)HttpContext.Current.Session["Usuario"];
                carrito = ENCarrito.ObtenerCarritoPorUsuario(usuario.Id);
            }
            else
            {
                carrito = (List<ENCarrito>)HttpContext.Current.Session["Carrito"] ?? new List<ENCarrito>();
            }

            return carrito.Count == 0;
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