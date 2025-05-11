using System;
using System.Web.UI;
using library;
using System.Configuration;
using System.Data.SqlClient;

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
            string imagenUrl = ObtenerImagenUrl(id);

            if (idProveedor != -1)
            {
                ENCamiseta camiseta = new ENCamiseta(id, "", "", 0f, 0, 0, idProveedor, imagenUrl);

                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = camiseta.Precio.ToString("F2") + " €";
                    imgMain.ImageUrl = $"~/images/productos/{camiseta.Id}_main.jpg";
                    imgBack.ImageUrl = $"~/images/productos/{camiseta.Id}_back.jpg";
                    imgDetail.ImageUrl = $"~/images/productos/{camiseta.Id}_detail.jpg";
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

        private string ObtenerImagenUrl(int id)
        {
            string imagenUrl = string.Empty;
            string connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT imagen_url FROM Camiseta WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    con.Open();
                    imagenUrl = cmd.ExecuteScalar()?.ToString();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return imagenUrl;
        }

        private void MostrarProductoNoEncontrado()
        {
            lblNombre.Text = "Producto no encontrado";
            lblPrecio.Text = "";
            imgMain.Visible = false;
            imgBack.Visible = false;
            imgDetail.Visible = false;
        }

        protected void btnAnadirCarrito_Click(object sender, EventArgs e)
        {
            string talla = ddlTalla.SelectedValue;
            int cantidad = int.TryParse(txtCantidad.Text, out int cant) ? cant : 1;

            string idStr = Request.QueryString["id"];
            if (int.TryParse(idStr, out int id))
            {
                Session["ProductoID"] = id;
                Session["Talla"] = talla;
                Session["Cantidad"] = cantidad;

                Response.Redirect("Carrito.aspx");
            }
        }
    }
}
