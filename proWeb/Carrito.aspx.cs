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
        // Se ejecuta al cargar la página
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCarrito();
                CalcularTotales();
            }
        }

        // Carga los productos del carrito desde sesión o base de datos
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

        // Calcula el total del carrito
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

        // WebMethod: actualiza la cantidad de un ítem desde AJAX
        [WebMethod(EnableSession = true)]
        public static string ActualizarCantidad(int idItem, bool incrementar)
        {
            try
            {
                ENCarrito item = ObtenerItemStatic(idItem);

                if (item == null)
                    return "ERROR: Item no encontrado.";

                int nuevaCantidad = item.Cantidad + (incrementar ? 1 : -1);

                if (nuevaCantidad < 1)
                    return "ERROR: La cantidad mínima es 1.";

                // Verifica que no se supere el stock disponible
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

                decimal subtotalItem = item.Camiseta.Precio * item.Cantidad;
                decimal subtotalGeneral = CalcularTotalesStatic();

                return $"OK|{nuevaCantidad}|{subtotalItem:0.00}|{subtotalGeneral:0.00}";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // WebMethod: elimina un ítem del carrito desde AJAX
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

                decimal subtotalGeneral = CalcularTotalesStatic();
                bool carritoVacio = VerificarCarritoVacio();

                return $"OK|{subtotalGeneral:0.00}|{carritoVacio}";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Busca un ítem por ID en sesión o base de datos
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

        // Calcula el total del carrito (versión estática)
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

        // Verifica si el carrito está vacío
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

        // Procesa el pago y finaliza el pedido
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

                // Verifica el stock antes de continuar
                foreach (var item in carrito)
                {
                    ENCamiseta camiseta = new ENCamiseta { Id = item.IdCamiseta };
                    if (!camiseta.Read() || item.Cantidad > camiseta.Stock)
                    {
                        MostrarError($"Stock insuficiente para: {camiseta.Nombre} (Stock disponible: {camiseta.Stock})");
                        return;
                    }
                }

                // Transacción para procesar el pedido completo
                using (var transaction = new TransactionScope())
                {
                    try
                    {
                        var productosCarrito = new Dictionary<int, (int cantidad, string talla, decimal precioUnitario)>();
                        decimal precioTotal = 0;

                        foreach (var item in carrito)
                        {
                            if (!ENCamiseta.ActualizarStock(item.IdCamiseta, item.Cantidad))
                            {
                                throw new Exception($"Error actualizando stock para: {item.Camiseta.Nombre}");
                            }

                            productosCarrito[item.IdCamiseta] = (item.Cantidad, item.Talla, item.Camiseta.Precio);
                            precioTotal += item.Camiseta.Precio * item.Cantidad;
                        }

                        CADPedido cadPedido = new CADPedido();
                        if (!cadPedido.FormalizarPedido(usuario.Id, productosCarrito, precioTotal))
                        {
                            throw new Exception("Error al crear el pedido");
                        }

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

        // Muestra un mensaje de error
        private void MostrarError(string mensaje)
        {
            lblError.Visible = true;
            lblError.Text = mensaje;
            lblConfirmacion.Visible = false;
        }
    }
}
