using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using library;

namespace library
{
    public class CADSubasta
    {
        private string _constring;

        public CADSubasta()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public List<ENSubasta> ObtenerSubastas(string filtro)
        {
            List<ENSubasta> lista = new List<ENSubasta>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = $"SELECT * FROM Subasta";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENSubasta s = new ENSubasta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            CamisetaId = Convert.ToInt32(reader["idCamiseta"]),
                            FechaInicio = Convert.ToDateTime(reader["Inicio"]),
                            FechaFin = Convert.ToDateTime(reader["Fin"]),
                            PrecioInicial = Convert.ToDecimal(reader["precioInicial"]),
                            PrecioActual = Convert.ToDecimal(reader["precioActual"]),
                            Estado = reader["estado"].ToString()
                        };
                        lista.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener subastas: " + ex.Message);
            }

            return lista;
        }

        public List<ENSubasta> ObtenerSubastasConCamiseta()
        {
            List<ENSubasta> lista = new List<ENSubasta>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            S.id,
                            S.idCamiseta,
                            S.Inicio,
                            S.Fin,
                            S.PrecioInicial,
                            S.PrecioActual,
                            S.Estado,
                            C.nombre AS NombreCamiseta,
                            C.talla,
                            C.imagen_url AS Imagen
                        FROM Subasta S
                        JOIN Camiseta C ON S.idCamiseta = C.id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENSubasta s = new ENSubasta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            CamisetaId = Convert.ToInt32(reader["idCamiseta"]),
                            FechaInicio = Convert.ToDateTime(reader["Inicio"]),
                            FechaFin = Convert.ToDateTime(reader["Fin"]),
                            PrecioInicial = Convert.ToDecimal(reader["PrecioInicial"]),
                            PrecioActual = Convert.ToDecimal(reader["PrecioActual"]),
                            Estado = reader["Estado"].ToString(),
                            NombreCamiseta = reader["NombreCamiseta"].ToString(),
                            Talla = reader["talla"].ToString(),
                            Imagen = reader["Imagen"].ToString()
                        };
                        lista.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener subastas con camiseta: " + ex.Message);
            }

            return lista;
        }

        public void CancelarSubasta(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "UPDATE Subasta SET Estado = 'Cancelada' WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cancelar subasta: " + ex.Message);
            }
        }

        public void MarcarSubastasComoFinalizadas()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Subasta
                        SET Estado = 'Finalizada'
                        WHERE Estado = 'Activa' AND Fin < GETDATE()";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al marcar subastas como finalizadas: " + ex.Message);
            }
        }

        public List<ENSubasta_BuscarCamiseta> ObtenerCamisetas()
        {
            List<ENSubasta_BuscarCamiseta> lista = new List<ENSubasta_BuscarCamiseta>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT id, nombre, talla FROM Camiseta";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new ENSubasta_BuscarCamiseta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = $"{reader["nombre"]} ({reader["talla"]})"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener camisetas: " + ex.Message);
            }

            return lista;
        }

        public void InsertarSubasta(int idCamiseta, decimal precioInicial, int duracionDias)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    DateTime inicio = DateTime.Now;
                    DateTime fin = inicio.AddDays(duracionDias);

                    string query = @"
                        INSERT INTO Subasta (Inicio, Fin, PrecioInicial, PrecioActual, Estado, idCamiseta)
                        VALUES (@inicio, @fin, @precio, @precio, 'Activa', @idCamiseta)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@inicio", inicio);
                    cmd.Parameters.AddWithValue("@fin", fin);
                    cmd.Parameters.AddWithValue("@precio", precioInicial);
                    cmd.Parameters.AddWithValue("@idCamiseta", idCamiseta);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar subasta: " + ex.Message);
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
                    string query = "SELECT s.*, c.nombre AS NombreCamiseta, c.talla, c.imagen_url " +
                                   "FROM Subasta s JOIN Camiseta c ON s.idCamiseta = c.id " +
                                   "WHERE s.id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            subasta = new ENSubasta
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                CamisetaId = Convert.ToInt32(reader["idCamiseta"]),
                                FechaInicio = Convert.ToDateTime(reader["Inicio"]),
                                FechaFin = Convert.ToDateTime(reader["Fin"]),
                                PrecioInicial = Convert.ToDecimal(reader["PrecioInicial"]),
                                PrecioActual = Convert.ToDecimal(reader["PrecioActual"]),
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
                throw new Exception("Error al obtener subasta por ID: " + ex.Message);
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
                throw new Exception("Error al actualizar precio: " + ex.Message);
            }
        }
    }
}
