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

        /*
         * Añade un ítem al carrito. Si ya existe, incrementa su cantidad.
         * Usado cuando el usuario añade un producto desde la tienda (default.aspx.cs).
         */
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

        /*
         * Actualiza la cantidad de un ítem específico en el carrito.
         * Usado al modificar la cantidad desde la vista del carrito (Carrito.aspx.cs).
         */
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

        /*
         * Elimina un ítem específico del carrito según su ID.
         * Usado al pulsar el botón de eliminar en el carrito (Carrito.aspx.cs).
         */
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

        /*
         * Obtiene los detalles de un ítem del carrito por su ID.
         * Usado al cargar datos para edición o verificación del contenido.
         */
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

        /*
         * Elimina todos los ítems del carrito de un usuario.
         * Usado al realizar una compra o al vaciar el carrito.
         */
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

        /*
         * Obtiene todos los ítems del carrito de un usuario con detalles de camiseta.
         * Usado para mostrar el contenido del carrito (Carrito.aspx.cs).
         */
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
