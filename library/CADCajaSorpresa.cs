using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADCajaSorpresa
    {
        private string _constring;

        public CADCajaSorpresa()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public List<ENCajaSorpresa> ObtenerCajas(string filtro)
        {
            List<ENCajaSorpresa> lista = new List<ENCajaSorpresa>();
            string orden = "";

            switch (filtro)
            {
                case "precio":
                    orden = "ORDER BY precio DESC";
                    break;
                case "nombre":
                    orden = "ORDER BY nombre ASC";
                    break;
                default:
                    orden = "ORDER BY id ASC";
                    break;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = $"SELECT * FROM CajaSorpresa {orden}";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENCajaSorpresa caja = new ENCajaSorpresa
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["precio"])
                        };
                        lista.Add(caja);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener cajas sorpresa: " + ex.Message);
            }

            return lista;
        }
        public bool InsertarCaja(ENCajaSorpresa caja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "INSERT INTO CajaSorpresa (nombre, precio) VALUES (@nombre, @precio)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                    cmd.Parameters.AddWithValue("@precio", caja.Precio);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0; // Retorna true si se insertó correctamente
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar la caja sorpresa: " + ex.Message);
                return false;
            }
        }
        public bool EliminarCaja(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM CajaSorpresa WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    return rowsAffected > 0; // Retorna true si se eliminó correctamente
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar la caja sorpresa: " + ex.Message);
                return false;
            }
        }
        public bool ActualizarCaja(ENCajaSorpresa caja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE CajaSorpresa 
                             SET nombre = @nombre, precio = @precio 
                             WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                    cmd.Parameters.AddWithValue("@precio", caja.Precio);
                    cmd.Parameters.AddWithValue("@id", caja.Id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar: " + ex.Message);
                return false;
            }
        }

    }
}
