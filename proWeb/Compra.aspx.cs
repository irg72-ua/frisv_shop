using System;
using System.Web;
using System.Web.UI;
using library;  // Asegúrate de que el espacio de nombres library está incluido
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
                // Obtén el parámetro 'id' de la URL
                string idStr = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int id))
                {
                    // Cargar los datos del producto usando el id
                    CargarCamiseta(id);
                }
                else
                {
                    // Si no hay un id válido, redirigir al inicio
                    Response.Redirect("Default.aspx");
                }
            }
        }

        private void CargarCamiseta(int id)
        {
            // Obtener el idProveedor y la URL de la imagen desde la base de datos
            int idProveedor = ObtenerIdProveedor(id);
            string imagenUrl = ObtenerImagenUrl(id);  // Nuevo método para obtener la URL de la imagen

            if (idProveedor != -1)  // Verificar que el idProveedor es válido
            {
                ENCamiseta camiseta = new ENCamiseta(id, "", "", 0f, 0, 0, idProveedor, imagenUrl);

                // Llamar al método Read() para obtener los detalles del producto
                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = camiseta.Precio.ToString("F2") + " €";

                    // Cargar las imágenes correspondientes
                    imgMain.ImageUrl = $"~/images/productos/{camiseta.Id}_main.jpg"; // Esto debería estar en la base de datos, si es necesario
                    imgBack.ImageUrl = $"~/images/productos/{camiseta.Id}_back.jpg";  // Lo mismo aquí
                    imgDetail.ImageUrl = $"~/images/productos/{camiseta.Id}_detail.jpg"; // Lo mismo aquí
                }
                else
                {
                    lblNombre.Text = "Producto no encontrado";
                    lblPrecio.Text = "";
                    imgMain.Visible = false;
                    imgBack.Visible = false;
                    imgDetail.Visible = false;
                }
            }
            else
            {
                lblNombre.Text = "Producto no encontrado";
                lblPrecio.Text = "";
                imgMain.Visible = false;
                imgBack.Visible = false;
                imgDetail.Visible = false;
            }
        }



        private int ObtenerIdProveedor(int id)
        {
            int idProveedor = -1; // Valor por defecto en caso de error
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
                    // Loguear el error o manejar la excepción según sea necesario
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
                    imagenUrl = cmd.ExecuteScalar()?.ToString(); // Obtiene la URL de la imagen
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message); // Manejo de errores
                }
            }

            return imagenUrl;
        }


    }
}
