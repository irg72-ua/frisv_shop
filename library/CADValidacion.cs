using System;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADValidacion
    {
        private string _constring;

        public CADValidacion()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public ENValidacion ObtenerValidacionPorUsuario(int idUsuario)
        {
            ENValidacion validacion = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"SELECT TOP 1 * FROM Validaciones 
                                   WHERE idUsuario = @idUsuario 
                                   ORDER BY fechaEnvio DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            validacion = new ENValidacion
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                IdUsuario = Convert.ToInt32(reader["idUsuario"]),
                                CodigoValidacion = reader["codigoValidacion"].ToString(),
                                Validado = Convert.ToBoolean(reader["validado"]),
                                FechaEnvio = Convert.ToDateTime(reader["fechaEnvio"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener validación: " + ex.Message);
            }
            return validacion;
        }

        public void InsertarValidacion(ENValidacion validacion)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Validaciones 
                                   (idUsuario, codigoValidacion, validado, fechaEnvio)
                                   VALUES (@idUsuario, @codigo, @validado, @fechaEnvio)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idUsuario", validacion.IdUsuario);
                    cmd.Parameters.AddWithValue("@codigo", validacion.CodigoValidacion);
                    cmd.Parameters.AddWithValue("@validado", validacion.Validado);
                    cmd.Parameters.AddWithValue("@fechaEnvio", validacion.FechaEnvio);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar validación: " + ex.Message);
            }
        }

        public void ActualizarValidacion(ENValidacion validacion)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Validaciones SET 
                                    codigoValidacion = @codigo,
                                    validado = @validado,
                                    fechaEnvio = @fechaEnvio
                                    WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@codigo", validacion.CodigoValidacion);
                    cmd.Parameters.AddWithValue("@validado", validacion.Validado);
                    cmd.Parameters.AddWithValue("@fechaEnvio", validacion.FechaEnvio);
                    cmd.Parameters.AddWithValue("@id", validacion.Id);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar validación: " + ex.Message);
            }
        }

        public void EliminarValidacion(int idValidacion)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Validaciones WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idValidacion);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar validación: " + ex.Message);
            }
        }
    }
}