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

        /*
         * Inserta una nueva puja en la base de datos.
         * Usado en Puja.aspx.cs al confirmar una puja válida.
         */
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

        /*
         * Actualiza el precio actual de una subasta.
         * Llamado tras insertar una puja nueva (Puja.aspx.cs).
         */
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

        /*
         * Obtiene quien es el último pujador para mostrarlo en la pestaña de puja.
         * Utilizado para saber el ganador por el momento (Puja.aspx.cs).
         */

        public string ObtenerNombreUltimoPujador(int idSubasta)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"
                SELECT TOP 1 ur.nombre
                FROM Puja p
                INNER JOIN UsuarioRegistrado ur ON p.idUsuario = ur.id
                WHERE p.idSubasta = @idSubasta
                ORDER BY p.FechaPuja DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSubasta", idSubasta);

                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "Sin pujas aún";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener último pujador: " + ex.Message);
            }
        }


        /*
         * Sirve para conocer las pujas que el usuario ha pujado
         * Usado en el apartado de Mis pujas (Puja.aspx.cs).
         */
        public List<(ENSubasta Subasta, decimal Monto, bool VaGanando)> ObtenerPujasUsuario(int idUsuario)
        {
            var lista = new List<(ENSubasta, decimal, bool)>();

            using (SqlConnection conn = new SqlConnection(_constring))
            {
                conn.Open();

                string query = @"
            WITH UltimaPuja AS (
                SELECT idSubasta, MAX(FechaPuja) AS UltimaFecha
                FROM Puja
                WHERE idUsuario = @idUsuario
                GROUP BY idSubasta
            )
            SELECT 
                s.id, s.Inicio, s.Fin, s.PrecioInicial, s.PrecioActual, s.Estado,
                c.nombre AS NombreCamiseta, c.talla, c.imagen_url,
                p.Monto,
                CASE 
                    WHEN p.Monto = (
                        SELECT TOP 1 monto FROM Puja WHERE idSubasta = s.id ORDER BY FechaPuja DESC
                    ) THEN 1 ELSE 0
                END AS VaGanando
            FROM UltimaPuja u
            JOIN Puja p ON p.idSubasta = u.idSubasta AND p.FechaPuja = u.UltimaFecha
            JOIN Subasta s ON s.id = p.idSubasta
            JOIN Camiseta c ON c.id = s.idCamiseta
            ORDER BY s.Fin DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var subasta = new ENSubasta
                    {
                        Id = (int)reader["id"],
                        FechaInicio = (DateTime)reader["Inicio"],
                        FechaFin = (DateTime)reader["Fin"],
                        PrecioInicial = (decimal)reader["PrecioInicial"],
                        PrecioActual = (decimal)reader["PrecioActual"],
                        Estado = reader["Estado"].ToString(),
                        NombreCamiseta = reader["NombreCamiseta"].ToString(),
                        Talla = reader["talla"].ToString(),
                        Imagen = reader["imagen_url"].ToString()
                    };

                    decimal monto = (decimal)reader["Monto"];
                    bool vaGanando = Convert.ToBoolean(reader["VaGanando"]);

                    lista.Add((subasta, monto, vaGanando));
                }
            }

            return lista;
        }

    }
}
