using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Diagnostics;
using System.Security.Cryptography;
namespace library
{
    class CADEnvio
    {

        private string _constring;
        public CADEnvio()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconec"].ToString();
        }


        public bool CreateEnvio(ENEnvio envio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Envio
                                    (idEnvio, nombreEnvio, direccionEnvio, ciudadEnvio, paisEnvio, fechaEnvio)
                                    VALUES (@idEnvio, @nombreEnvio, @direccionEnvio, @ciudadEnvio, @paisEnvio, @fechaEnvio)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idEnvio", envio.IdEnvio);
                    cmd.Parameters.AddWithValue("@nombreEnvio", envio.NombreEnvio);
                    cmd.Parameters.AddWithValue("@direccionEnvio", envio.DireccionEnvio);
                    cmd.Parameters.AddWithValue("@ciudadEnvio", envio.CiudadEnvio);
                    cmd.Parameters.AddWithValue("@paisEnvio", envio.PaisEnvio);
                    cmd.Parameters.AddWithValue("@fechaEnvio", envio.FechaEnvio);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception();
            }
        }

        public bool UpdateEnvio(ENEnvio envio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Envio
                                    SET nombreEnvio = @nombreEnvio, direccionEnvio = @direccionEnvio, ciudadEnvio = @ciudadEnvio, paisEnvio = @paisEnvio, fechaEnvio = @fechaEnvio
                                    WHERE idEnvio = @idEnvio";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idEnvio", envio.IdEnvio);
                    cmd.Parameters.AddWithValue("@nombreEnvio", envio.NombreEnvio);
                    cmd.Parameters.AddWithValue("@direccionEnvio", envio.DireccionEnvio);
                    cmd.Parameters.AddWithValue("@ciudadEnvio", envio.CiudadEnvio);
                    cmd.Parameters.AddWithValue("@paisEnvio", envio.PaisEnvio);
                    cmd.Parameters.AddWithValue("@fechaEnvio", envio.FechaEnvio);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception();
            }
        }

        public bool DeleteEnvio(int idEnvio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Envio WHERE idEnvio = @idEnvio";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idEnvio", idEnvio);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception();
            }
        }

        public bool ReadEnvio(ENEnvio envio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    string query = "SELECT * FROM Envio WHERE idEnvio = @idEnvio";
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idEnvio", envio.IdEnvio);
                    adapter.SelectCommand = cmd;

                    DataTable dt = new DataTable();
                    adapter.Fill(dt); // Abre y cierra la conexión automáticamente

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        envio.NombreEnvio = row["nombreEnvio"].ToString();
                        envio.DireccionEnvio = row["direccionEnvio"].ToString();
                        envio.CiudadEnvio = row["ciudadEnvio"].ToString();
                        envio.PaisEnvio = row["paisEnvio"].ToString();
                        envio.FechaEnvio = Convert.ToDateTime(row["fechaEnvio"]);
                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al leer datos de envío: " + ex.Message);
            }

            return false;
        }

    }
}
