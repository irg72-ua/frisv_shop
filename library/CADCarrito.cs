using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using library;

namespace Library
{
    public class CADCarrito
    {
        private readonly string connectionString;

        public CADCarrito()
        {
            connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;
        }

        public bool AgregarItem(ENCarrito item)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"MERGE Carrito AS target
                               USING (VALUES (@idUsuario, @idCamiseta, @talla, @cantidad)) 
                                  AS source (idUsuario, idCamiseta, talla, cantidad)
                               ON target.idUsuario = source.idUsuario 
                                  AND target.idCamiseta = source.idCamiseta 
                                  AND target.talla = source.talla
                               WHEN MATCHED THEN
                                   UPDATE SET cantidad = target.cantidad + @cantidad
                               WHEN NOT MATCHED THEN
                                   INSERT (idUsuario, idCamiseta, talla, cantidad)
                                   VALUES (source.idUsuario, source.idCamiseta, source.talla, source.cantidad);";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idUsuario", item.IdUsuario);
                cmd.Parameters.AddWithValue("@idCamiseta", item.IdCamiseta);
                cmd.Parameters.AddWithValue("@talla", item.Talla);
                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarCantidad(ENCarrito item)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Carrito SET cantidad = @cantidad WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", item.Id);
                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarItem(int idItem)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Carrito WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idItem);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public ENCarrito ObtenerItemPorId(int idItem)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.*, cam.precio, cam.imagen_url 
                               FROM Carrito c
                               JOIN Camiseta cam ON c.idCamiseta = cam.id
                               WHERE c.id = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idItem);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ENCarrito
                        {
                            Id = (int)reader["id"],
                            IdUsuario = (int)reader["idUsuario"],
                            IdCamiseta = (int)reader["idCamiseta"],
                            Talla = reader["talla"].ToString(),
                            Cantidad = (int)reader["cantidad"],
                            Camiseta = new ENCamiseta
                            {
                                Precio = (decimal)reader["precio"],
                                Imagen = reader["imagen_url"].ToString()
                            }
                        };
                    }
                    return null;
                }
            }
        }
        public bool EliminarCarritoPorUsuario(int idUsuario)
        {
            string sql = "DELETE FROM Carrito WHERE IdUsuario = @idUsuario";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<ENCarrito> ObtenerCarritoPorUsuario(int idUsuario)
        {
            List<ENCarrito> carrito = new List<ENCarrito>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.*, cam.nombre, cam.precio, cam.stock, cam.imagen_url 
                               FROM Carrito c
                               JOIN Camiseta cam ON c.idCamiseta = cam.id
                               WHERE c.idUsuario = @idUsuario";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        carrito.Add(new ENCarrito
                        {
                            Id = (int)reader["id"],
                            IdUsuario = idUsuario,
                            IdCamiseta = (int)reader["idCamiseta"],
                            Talla = reader["talla"].ToString(),
                            Cantidad = (int)reader["cantidad"],
                            Camiseta = new ENCamiseta
                            {
                                Id = (int)reader["idCamiseta"],
                                Nombre = reader["nombre"].ToString(),
                                Precio = (decimal)reader["precio"],
                                Stock = (int)reader["stock"],
                                Imagen = reader["imagen_url"].ToString()
                            }
                        });
                    }
                    return carrito;
                }
            }
        }
    }
}