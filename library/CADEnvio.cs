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
                Console.WriteLine("Error al crear el envío: {0}", ex.Message);
                return false;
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
                Console.WriteLine("Error al actualizar el envío: {0}", ex.Message);
                return false;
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
                Console.WriteLine("Error al eliminar el envío: {0}", ex.Message);
                return false;
            }
        }

        public bool ReadEnvio(ENEnvio envio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM Envio WHERE idEnvio = @idEnvio";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idEnvio", envio.IdEnvio);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        envio.NombreEnvio = reader["nombreEnvio"].ToString();
                        envio.DireccionEnvio = reader["direccionEnvio"].ToString();
                        envio.CiudadEnvio = reader["ciudadEnvio"].ToString();
                        envio.PaisEnvio = reader["paisEnvio"].ToString();
                        envio.FechaEnvio = Convert.ToDateTime(reader["fechaEnvio"]);
                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al leer el envío: {0}", ex.Message);
            }
            return false;
        }
    }
}
