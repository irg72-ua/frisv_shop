using System;
using System.Web.UI;
using library;
using System.Configuration;
using System.Data.SqlClient;
using Library;

namespace proWeb
{
    public partial class Compra : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string idStr = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int id))
                {
                    CargarCamiseta(id);
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        private void CargarCamiseta(int id)
        {
            int idProveedor = ObtenerIdProveedor(id);

            if (idProveedor != -1)
            {
                ENCamiseta camiseta = new ENCamiseta();
                camiseta.Id = id;

                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = camiseta.Precio.ToString("F2") + " €";

                    // Usamos la propiedad Imagen directamente
                    imgMain.ImageUrl = camiseta.Imagen;
                }
                else
                {
                    MostrarProductoNoEncontrado();
                }
            }
            else
            {
                MostrarProductoNoEncontrado();
            }
        }

        private int ObtenerIdProveedor(int id)
        {
            int idProveedor = -1;
            string connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT idProveedor FROM Camiseta WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    con.Open();
                    idProveedor = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return idProveedor;
        }

        private void MostrarProductoNoEncontrado()
        {
            lblNombre.Text = "Producto no encontrado";
            lblPrecio.Text = "";
            imgMain.Visible = false;
        }

        protected void btnAnadirCarrito_Click(object sender, EventArgs e)
        {
            string talla = ddlTalla.SelectedValue;
            int cantidad = int.TryParse(txtCantidad.Text, out int cant) ? cant : 1;
            string idStr = Request.QueryString["id"];

            if (int.TryParse(idStr, out int id))
            {
                if (Session["Usuario"] != null) // Usuario registrado
                {
                    ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                    ENCarrito item = new ENCarrito
                    {
                        IdUsuario = usuario.Id,
                        IdCamiseta = id,
                        Talla = talla,
                        Cantidad = cantidad
                    };

                    CADCarrito cadCarrito = new CADCarrito();
                    bool exito = cadCarrito.AgregarItem(item);

                    if (!exito)
                    {
                        // Manejar error
                    }
                }
                else // Usuario público (guardar en sesión)
                {
                    Session["ProductoID"] = id;
                    Session["Talla"] = talla;
                    Session["Cantidad"] = cantidad;
                }

                Response.Redirect("Carrito.aspx");
            }
        }
    }
}
