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
                    string query = "SELECT * FROM Puja WHERE id = @id";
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
                throw new Exception("Error al obtener puja: " + ex.Message);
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
                    string query = "SELECT * FROM Puja WHERE idSubasta = @idSubasta ORDER BY fechaPuja DESC";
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
                throw new Exception("Error al obtener pujas por subasta: " + ex.Message);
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
                    string query = @"INSERT INTO Puja 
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
                throw new Exception("Error al insertar puja: " + ex.Message);
            }
        }

        public void ActualizarPuja(ENPuja puja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Puja SET 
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
                throw new Exception("Error al actualizar puja: " + ex.Message);
            }
        }

        public void EliminarPuja(int idPuja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Puja WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPuja);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar puja: " + ex.Message);
            }
        }

        public ENSubasta ObtenerSubastaPorId(int id)
        {
            ENSubasta subasta = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT s.*, c.nombre AS NombreCamiseta, c.talla, c.imagen_url FROM Subasta s JOIN Camiseta c ON s.idCamiseta = c.id WHERE s.id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            subasta = new ENSubasta
                            {
                                Id = (int)reader["id"],
                                CamisetaId = (int)reader["idCamiseta"],
                                FechaInicio = (DateTime)reader["Inicio"],
                                FechaFin = (DateTime)reader["Fin"],
                                PrecioInicial = (decimal)reader["PrecioInicial"],
                                PrecioActual = (decimal)reader["PrecioActual"],
                                Estado = reader["Estado"].ToString(),
                                NombreCamiseta = reader["NombreCamiseta"].ToString(),
                                Talla = reader["talla"].ToString(),
                                Imagen = reader["imagen_url"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener subasta por ID desde CADPuja: " + ex.Message);
            }
            return subasta;
        }

        public void ActualizarPrecioSubasta(int idSubasta, decimal nuevoPrecio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "UPDATE Subasta SET PrecioActual = @precio WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@precio", nuevoPrecio);
                    cmd.Parameters.AddWithValue("@id", idSubasta);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar precio de subasta desde CADPuja: " + ex.Message);
            }
        }
    }
}
