using System;
using System.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using library;

namespace proWeb
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            ENAdmin admin = new ENAdmin
            {
                Nombre = usuario,
                Contrasenya = password
            };

            CADAdmin cadAdmin = new CADAdmin();

            if (cadAdmin.ValidarAdmin(admin))
            {
                Session["EsAdmin"] = true;
                Response.Redirect("AdminHome.aspx");
            }
            else
            {
                lblError.Text = "Usuario o contraseña incorrectos";
                lblError.Visible = true;
            }
        }

        private bool ValidarAdmin(string usuario, string password)
        {
            // Verifica que la cadena de conexión existe
            string connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("La cadena de conexión no está configurada correctamente.");
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Admin WHERE Usuario = @Usuario AND Contrasenya = @Contrasenya";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasenya", password);

                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}
