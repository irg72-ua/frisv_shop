using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADPuja
    {
        private string _constring;

        public CADPuja()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public ENPuja ObtenerPuja(int idPuja)
        {
            ENPuja puja = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM Pujas WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPuja);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            puja = new ENPuja
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                IdSubasta = Convert.ToInt32(reader["idSubasta"]),
                                IdUsuario = Convert.ToInt32(reader["idUsuario"]),
                                Monto = Convert.ToDecimal(reader["monto"]),
                                FechaPuja = Convert.ToDateTime(reader["fechaPuja"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener puja: " + ex.Message);
            }
            return puja;
        }

        public List<ENPuja> ObtenerPujasPorSubasta(int idSubasta)
        {
            List<ENPuja> pujas = new List<ENPuja>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM Pujas WHERE idSubasta = @idSubasta ORDER BY fechaPuja DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSubasta", idSubasta);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pujas.Add(new ENPuja
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                IdSubasta = Convert.ToInt32(reader["idSubasta"]),
                                IdUsuario = Convert.ToInt32(reader["idUsuario"]),
                                Monto = Convert.ToDecimal(reader["monto"]),
                                FechaPuja = Convert.ToDateTime(reader["fechaPuja"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener pujas: " + ex.Message);
            }
            return pujas;
        }

        public void InsertarPuja(ENPuja puja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Pujas 
                                   (idSubasta, idUsuario, monto, fechaPuja)
                                   VALUES (@idSubasta, @idUsuario, @monto, @fechaPuja)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSubasta", puja.IdSubasta);
                    cmd.Parameters.AddWithValue("@idUsuario", puja.IdUsuario);
                    cmd.Parameters.AddWithValue("@monto", puja.Monto);
                    cmd.Parameters.AddWithValue("@fechaPuja", puja.FechaPuja);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar puja: " + ex.Message);
            }
        }

        public void ActualizarPuja(ENPuja puja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Pujas SET 
                                    idSubasta = @idSubasta,
                                    idUsuario = @idUsuario,
                                    monto = @monto,
                                    fechaPuja = @fechaPuja
                                    WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSubasta", puja.IdSubasta);
                    cmd.Parameters.AddWithValue("@idUsuario", puja.IdUsuario);
                    cmd.Parameters.AddWithValue("@monto", puja.Monto);
                    cmd.Parameters.AddWithValue("@fechaPuja", puja.FechaPuja);
                    cmd.Parameters.AddWithValue("@id", puja.Id);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar puja: " + ex.Message);
            }
        }

        public void EliminarPuja(int idPuja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Pujas WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPuja);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar puja: " + ex.Message);
            }
        }
    }
}