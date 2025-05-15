using System;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADAdmin
    {
        private string connectionString;

        public CADAdmin()
        {
            connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("La cadena de conexión no está configurada correctamente.");
            }
        }

        public bool ValidarAdmin(ENAdmin admin)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Admin WHERE Usuario = @Usuario AND Contrasenya = @Contrasenya";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Usuario", admin.Nombre);
                cmd.Parameters.AddWithValue("@Contrasenya", admin.Contrasenya);

                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}
