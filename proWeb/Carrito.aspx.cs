using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using library;
using Library;

namespace proWeb
{
    public partial class Carrito : System.Web.UI.Page
    {
        private class ItemCarrito
        {
            public int Id { get; set; }
            public int IdCamiseta { get; set; }
            public string Nombre { get; set; }
            public string Talla { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Total => PrecioUnitario * Cantidad;
            public string Imagen { get; set; }
            public int Stock { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCarrito();
                ActualizarTotales();
            }
        }

        private void CargarCarrito()
        {
            List<ItemCarrito> carritoCombinado = new List<ItemCarrito>();

            // Cargar desde BD si el usuario está autenticado
            if (Session["Usuario"] != null)
            {
                int idUsuario = ((ENUsuarioRegistrado)Session["Usuario"]).Id;
                CADCarrito cadCarrito = new CADCarrito();
                var carritoBD = cadCarrito.ObtenerCarritoPorUsuario(idUsuario);

                foreach (var itemBD in carritoBD)
                {
                    carritoCombinado.Add(new ItemCarrito
                    {
                        Id = itemBD.Id,
                        IdCamiseta = itemBD.IdCamiseta,
                        Nombre = itemBD.Camiseta.Nombre,
                        Talla = itemBD.Talla,
                        Cantidad = itemBD.Cantidad,
                        PrecioUnitario = (decimal)itemBD.Camiseta.Precio,
                        Imagen = itemBD.Camiseta.Imagen,
                        Stock = itemBD.Camiseta.Stock
                    });
                }
            }

            // Combinar con la sesión (para usuarios no autenticados)
            var carritoSesion = (List<ItemCarrito>)Session["Carrito"] ?? new List<ItemCarrito>();
            carritoCombinado.AddRange(carritoSesion);

            gridCarrito.DataSource = carritoCombinado;
            gridCarrito.DataBind();
            lblEmptyCart.Visible = carritoCombinado.Count == 0;
        }

        private void ActualizarTotales()
        {
            decimal subtotal = 0;
            var items = Session["Usuario"] != null
                ? new CADCarrito().ObtenerCarritoPorUsuario(((ENUsuarioRegistrado)Session["Usuario"]).Id)
                : (List<ENCarrito>)Session["Carrito"] ?? new List<ENCarrito>();

            foreach (var item in items)
            {
                subtotal += (decimal)item.Camiseta.Precio * item.Cantidad;
            }

            lblSubtotal.Text = subtotal.ToString("C");
            lblTotal.Text = subtotal.ToString("C");
        }

        protected void gridCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gridCarrito.Rows[rowIndex];
            int idItem = Convert.ToInt32(gridCarrito.DataKeys[rowIndex].Value);
            string talla = ((Label)row.FindControl("lblTalla")).Text;

            if (Session["Usuario"] != null) // Usuario autenticado
            {
                ManejarCarritoBD(e.CommandName, idItem, talla);
            }
            else // Usuario anónimo
            {
                ManejarCarritoSesion(e.CommandName, idItem, talla);
            }

            CargarCarrito();
            ActualizarTotales();
        }

        private void ManejarCarritoBD(string comando, int idItem, string talla)
        {
            CADCarrito cadCarrito = new CADCarrito();
            ENCarrito item = new ENCarrito { Id = idItem };

            switch (comando)
            {
                case "Remove":
                    cadCarrito.EliminarItem(idItem);
                    break;

                case "Increment":
                    var itemActual = cadCarrito.ObtenerCarritoPorUsuario(((ENUsuarioRegistrado)Session["Usuario"]).Id)
                        .Find(i => i.Id == idItem);
                    if (itemActual != null)
                    {
                        itemActual.Cantidad++;
                        cadCarrito.ActualizarCantidad(itemActual);
                    }
                    break;

                case "Decrement":
                    var itemExistente = cadCarrito.ObtenerCarritoPorUsuario(((ENUsuarioRegistrado)Session["Usuario"]).Id)
                        .Find(i => i.Id == idItem);
                    if (itemExistente != null && itemExistente.Cantidad > 1)
                    {
                        itemExistente.Cantidad--;
                        cadCarrito.ActualizarCantidad(itemExistente);
                    }
                    break;
            }
        }

        private void ManejarCarritoSesion(string comando, int idItem, string talla)
        {
            List<ItemCarrito> carrito = (List<ItemCarrito>)Session["Carrito"] ?? new List<ItemCarrito>();
            var item = carrito.Find(i => i.IdCamiseta == idItem && i.Talla == talla);

            if (item != null)
            {
                switch (comando)
                {
                    case "Remove":
                        carrito.Remove(item);
                        break;

                    case "Increment":
                        item.Cantidad++;
                        break;

                    case "Decrement":
                        if (item.Cantidad > 1) item.Cantidad--;
                        break;
                }
            }
            Session["Carrito"] = carrito;
        }

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Sesion.aspx");
                return;
            }

            int idUsuario = ((ENUsuarioRegistrado)Session["Usuario"]).Id;
            CADCarrito cadCarrito = new CADCarrito();
            var items = cadCarrito.ObtenerCarritoPorUsuario(idUsuario);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["miconexion"].ToString()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Crear envío
                    SqlCommand cmdEnvio = new SqlCommand(
                        @"INSERT INTO Envio (nombreEnvio, direccionEnvio, ciudadEnvio, paisEnvio, fechaEnvio)
                          VALUES (@nombre, @direccion, @ciudad, @pais, GETDATE());
                          SELECT SCOPE_IDENTITY();",
                        conn, transaction);

                    cmdEnvio.Parameters.AddWithValue("@nombre", ((ENUsuarioRegistrado)Session["Usuario"]).Nombre);
                    cmdEnvio.Parameters.AddWithValue("@direccion", ((ENUsuarioRegistrado)Session["Usuario"]).Direccion);
                    cmdEnvio.Parameters.AddWithValue("@ciudad", "Ciudad");
                    cmdEnvio.Parameters.AddWithValue("@pais", "España");

                    int idEnvio = Convert.ToInt32(cmdEnvio.ExecuteScalar());

                    // Crear pedido
                    SqlCommand cmdPedido = new SqlCommand(
                        @"INSERT INTO Pedido (productos, precioTotal, Usuario, envio)
                          VALUES (@productos, @total, @usuario, @envio);
                          UPDATE Camiseta SET stock = stock - @cantidad WHERE id = @idCamiseta;",
                        conn, transaction);

                    decimal total = 0;
                    foreach (var item in items)
                    {
                        total += (decimal)item.Camiseta.Precio * item.Cantidad;
                        cmdPedido.Parameters.Clear();
                        cmdPedido.Parameters.AddWithValue("@productos", item.Camiseta.Nombre);
                        cmdPedido.Parameters.AddWithValue("@total", total);
                        cmdPedido.Parameters.AddWithValue("@usuario", idUsuario);
                        cmdPedido.Parameters.AddWithValue("@envio", idEnvio);
                        cmdPedido.Parameters.AddWithValue("@cantidad", item.Cantidad);
                        cmdPedido.Parameters.AddWithValue("@idCamiseta", item.IdCamiseta);
                        cmdPedido.ExecuteNonQuery();
                    }

                    // Vaciar carrito
                    SqlCommand cmdLimpiar = new SqlCommand(
                        "DELETE FROM Carrito WHERE idUsuario = @idUsuario",
                        conn, transaction);
                    cmdLimpiar.Parameters.AddWithValue("@idUsuario", idUsuario);
                    cmdLimpiar.ExecuteNonQuery();

                    transaction.Commit();

                    lblConfirmacion.Text = "¡Pedido realizado con éxito!";
                    lblConfirmacion.Visible = true;
                    Session["Carrito"] = null;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblError.Text = "Error al procesar el pedido: " + ex.Message;
                    lblError.Visible = true;
                }
            }

            CargarCarrito();
        }
    }
}