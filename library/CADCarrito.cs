using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using library;

namespace Library
{
    public class CADCarrito
    {
        private string connectionString;

        public CADCarrito()
        {
            connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public bool AgregarItem(ENCarrito item)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"MERGE INTO Carrito AS target
                               USING (VALUES (@idUsuario, @idCamiseta, @talla)) AS source (idUsuario, idCamiseta, talla)
                               ON target.idUsuario = source.idUsuario 
                                  AND target.idCamiseta = source.idCamiseta 
                                  AND target.talla = source.talla
                               WHEN MATCHED THEN
                                   UPDATE SET cantidad = target.cantidad + 1
                               WHEN NOT MATCHED THEN
                                   INSERT (idUsuario, idCamiseta, talla, cantidad)
                                   VALUES (source.idUsuario, source.idCamiseta, source.talla, 1);";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idUsuario", item.IdUsuario);
                cmd.Parameters.AddWithValue("@idCamiseta", item.IdCamiseta);
                cmd.Parameters.AddWithValue("@talla", item.Talla);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Error en CADCarrito: {ex.Message}");
                    return false;
                }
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

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Error en CADCarrito: {ex.Message}");
                    return false;
                }
            }
        }

        public bool EliminarItem(int idCarrito)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Carrito WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idCarrito);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Error en CADCarrito: {ex.Message}");
                    return false;
                }
            }
        }

        public List<ENCarrito> ObtenerCarritoPorUsuario(int idUsuario)
        {
            List<ENCarrito> carrito = new List<ENCarrito>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.*, cam.nombre, cam.precio, cam.imagen_url, cam.stock 
                       FROM Carrito c
                       JOIN Camiseta cam ON c.idCamiseta = cam.id
                       WHERE c.idUsuario = @idUsuario";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        carrito.Add(new ENCarrito
                        {
                            Id = (int)reader["id"],
                            IdUsuario = idUsuario,
                            IdCamiseta = (int)reader["idCamiseta"],
                            Talla = reader["talla"].ToString(),
                            Cantidad = (int)reader["cantidad"],
                            FechaAgregado = (DateTime)reader["fechaAgregado"],
                            Camiseta = new ENCamiseta
                            {
                                Id = (int)reader["idCamiseta"],
                                Nombre = reader["nombre"].ToString(),
                                // Conversión explícita aquí
                                Precio = Convert.ToSingle(reader["precio"]),
                                Stock = (int)reader["stock"],
                                Imagen = reader["imagen_url"].ToString()
                            }
                        });
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Error en CADCarrito: {ex.Message}");
                }
            }
            return carrito;
        }
        public ENCarrito ObtenerItemPorId(int idItem)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Carrito WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idItem);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return new ENCarrito
                        {
                            Id = (int)reader["id"],
                            IdUsuario = (int)reader["idUsuario"],
                            IdCamiseta = (int)reader["idCamiseta"],
                            Talla = reader["talla"].ToString(),
                            Cantidad = (int)reader["cantidad"],
                            FechaAgregado = (DateTime)reader["fechaAgregado"]
                        };
                    }
                }
                catch { /* Manejar error */ }
                return null;
            }
        }
    }
}