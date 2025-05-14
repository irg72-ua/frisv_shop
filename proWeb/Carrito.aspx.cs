using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using library;
using System.Configuration;
using System.Data.SqlClient;
using Library;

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
            public bool EsGanado { get; set; } // NUEVO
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
                new CADSubasta().MarcarSubastasComoFinalizadas();

                if (Session["ProductoID"] != null && Session["Talla"] != null && Session["Cantidad"] != null)
                {
                    int id = (int)Session["ProductoID"];
                    string talla = Session["Talla"].ToString();
                    int cantidad = (int)Session["Cantidad"];

                    AgregarProductoAlCarrito(id, talla, cantidad);

                    Session.Remove("ProductoID");
                    Session.Remove("Talla");
                    Session.Remove("Cantidad");
                }

                CargarCarrito();
            }
        }

        private void AgregarProductoAlCarrito(int id, string talla, int cantidad)
        {
            var existente = CarritoActual.Find(p => p.Id == id && p.Talla == talla);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                return;
            }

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
                    Imagen = camiseta.Imagen,
                    EsGanado = false
                });
            }
        }

        private void CargarCarrito()
        {
            if (Session["Usuario"] != null)
            {
                int idUsuario = ((ENUsuarioRegistrado)Session["Usuario"]).Id;
                string constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();

                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            c.id,
                            c.nombre,
                            c.talla,
                            c.imagen_url,
                            p.precioTotal
                        FROM Pedido p
                        JOIN Camiseta c ON p.productos LIKE '%(ID:' + CAST(c.id AS VARCHAR) + ')%'
                        WHERE p.Usuario = @id AND p.envio IS NULL";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idUsuario);

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id"]);
                        string talla = reader["talla"].ToString();

                        bool yaExiste = CarritoActual.Exists(x => x.Id == id && x.Talla == talla);
                        if (!yaExiste)
                        {
                            CarritoActual.Add(new ItemCarrito
                            {
                                Id = id,
                                Nombre = reader["nombre"].ToString(),
                                Talla = talla,
                                Imagen = reader["imagen_url"].ToString(),
                                PrecioUnitario = Convert.ToDecimal(reader["precioTotal"]),
                                Cantidad = 1,
                                EsGanado = true // 🚨 Producto ganado
                            });
                        }
                    }
                }
            }

            gridCarrito.DataSource = CarritoActual;
            gridCarrito.DataBind();

            lblEmptyCart.Visible = CarritoActual.Count == 0;

            decimal subtotal = 0;
            foreach (var item in CarritoActual)
                subtotal += item.Total;

            lblSubtotal.Text = subtotal.ToString("C");
            lblTotal.Text = subtotal.ToString("C");
        }

        protected void gridCarrito_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split(';');
            if (args.Length < 2) return;

            int id = int.Parse(args[0]);
            string talla = args[1].Trim().ToLower();

            var item = CarritoActual.Find(p =>
                p.Id == id && p.Talla.Trim().ToLower() == talla);

            if (item != null)
            {
                if (item.EsGanado)
                {
                    ClientScript.RegisterStartupScript(GetType(), "alert", "alert('No puedes modificar ni eliminar una camiseta ganada en subasta.');", true);
                    return;
                }

                switch (e.CommandName)
                {
                    case "Remove":
                        CarritoActual.RemoveAll(p =>
                            p.Id == id && p.Talla.Trim().ToLower() == talla);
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

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null) return;

            var usuario = (ENUsuarioRegistrado)Session["Usuario"];
            int idUsuario = usuario.Id;

            string constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();

            using (SqlConnection conn = new SqlConnection(constring))
            {
                conn.Open();

                // 1. Crear nuevo envío
                string insertEnvio = @"
            INSERT INTO Envio (nombreEnvio, direccionEnvio, ciudadEnvio, paisEnvio, fechaEnvio)
            OUTPUT INSERTED.idEnvio
            VALUES (@nombre, @direccion, @ciudad, @pais, GETDATE())";

                SqlCommand cmdEnvio = new SqlCommand(insertEnvio, conn);
                cmdEnvio.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmdEnvio.Parameters.AddWithValue("@direccion", usuario.Direccion ?? "Dirección desconocida");
                cmdEnvio.Parameters.AddWithValue("@ciudad", "Ciudad");
                cmdEnvio.Parameters.AddWithValue("@pais", "España");

                int idEnvio = (int)cmdEnvio.ExecuteScalar();

                // 2. Actualizar pedidos no enviados del usuario
                string updatePedidos = "UPDATE Pedido SET envio = @envio WHERE Usuario = @id AND envio IS NULL";
                SqlCommand cmdUpdate = new SqlCommand(updatePedidos, conn);
                cmdUpdate.Parameters.AddWithValue("@envio", idEnvio);
                cmdUpdate.Parameters.AddWithValue("@id", idUsuario);
                cmdUpdate.ExecuteNonQuery();
            }
            Session["Carrito"] = null;

            // Mostrar mensaje de éxito
            lblConfirmacion.Text = "¡Tu pedido ha sido tramitado con éxito!";
            lblConfirmacion.Visible = true;

            // Recargar la vista
            CargarCarrito();
        }
    }
}
