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
    public class CADPedido
    {
        private string constring;

        public CADPedido()
        {
            constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        /*
         * Crea un nuevo pedido en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Create(ENPedido en)
        {
            bool checkCreate = false;
            SqlConnection connection = null;
            SqlTransaction transaction = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();
                transaction = connection.BeginTransaction();

                string checkQuery = "SELECT 1 FROM [dbo].[Pedidos] where id = @id";
                SqlCommand verificar = new SqlCommand(checkQuery, connection, transaction);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int alreadyExists = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (alreadyExists > 0)
                {
                    throw new Exception("Ya existe un pedido con este id.");
                }

                // Insertar el pedido principal (sin productos)
                string insertQuery = "INSERT INTO [dbo].[Pedidos] (precioTotal, deUsuario, envio) VALUES (@precioTotal, @deUsuario, @envio)";
                SqlCommand consulta = new SqlCommand(insertQuery, connection, transaction);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@precioTotal", en.PrecioTotal);
                consulta.Parameters.AddWithValue("@deUsuario", en.DeUsuario);
                consulta.Parameters.AddWithValue("@envio", en.Envio);
                consulta.ExecuteNonQuery();

                // Insertar los productos en tabla de relación
                foreach (var producto in en.Productos)
                {
                    string insertProductoQuery = "INSERT INTO [dbo].[PedidoProductos] (PedidoId, ProductoId, Cantidad) VALUES (@pedidoId, @productoId, @cantidad)";
                    SqlCommand cmdProducto = new SqlCommand(insertProductoQuery, connection, transaction);
                    cmdProducto.Parameters.AddWithValue("@pedidoId", en.Id);
                    cmdProducto.Parameters.AddWithValue("@productoId", producto.Key);
                    cmdProducto.Parameters.AddWithValue("@cantidad", producto.Value);
                    cmdProducto.ExecuteNonQuery();
                }

                transaction.Commit();
                checkCreate = true;
            }
            catch (Exception e)
            {
                transaction?.Rollback();
            }
            finally
            {
                connection?.Close();
            }

            return checkCreate;
        }

        /*
         * Actualiza un pedido en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Update(ENPedido en)
        {
            bool checkUpdate = false;
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string updateQuery = "UPDATE [dbo].[Pedidos] SET productos = @productos, precioTotal = @precioTotal, deUsuario = @deUsuario, envio = @envio WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Pedidos] where id = @id";

                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int doesNotExist = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (doesNotExist == 0)
                {
                    throw new Exception("No existe un pedido con ese id");
                }


                SqlCommand consulta = new SqlCommand(updateQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@productos", en.Productos); //Repasar tema de predidos
                consulta.Parameters.AddWithValue("@precioTotal", en.PrecioTotal);
                consulta.Parameters.AddWithValue("@deUsuario", en.DeUsuario);
                consulta.Parameters.AddWithValue("@envio", en.Envio);
                consulta.ExecuteNonQuery();
                checkUpdate = true;
            }
            catch (SqlException e)
            {
                checkUpdate = false;
            }
            catch (Exception e)
            {
                checkUpdate = false;
            }
            finally
            {
                connection.Close();
            }

            return checkUpdate;
        }

        /*
         * Elimina un pedido en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Delete(ENPedido en)
        {
            bool checkDelete = false;
            SqlConnection connection = null;
            try
            {

                connection = new SqlConnection(constring);
                connection.Open();

                string deleteQuery = "DELETE FROM [dbo].[Pedidos] WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Pedidos] where id = @id";

                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int doesNotExist = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (doesNotExist == 0)
                {
                    throw new Exception("No existe un pedido con ese id");
                }

                SqlCommand consulta = new SqlCommand(deleteQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.ExecuteNonQuery();
                checkDelete = true;
            }
            catch (SqlException e)
            {
                checkDelete = false;
                Console.WriteLine("Error: " + e.Message);
            }
            catch (Exception e)
            {
                checkDelete = false;
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                connection.Close();
            }

            return checkDelete;
        }

        /*
         * Lee un pedido en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Read(ENPedido en)
        {
            bool checkRead = true;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string checkQuery = "SELECT 1 FROM [dbo].[Pedidos] where id = @id";
                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int doesNotExist = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (doesNotExist == 0)
                {
                    return false;
                }

                string query = "SELECT * FROM [dbo].[Pedidos] WHERE id = @id";
                SqlCommand consulta = new SqlCommand(query, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);

                using (SqlDataReader busqueda = consulta.ExecuteReader())
                {
                    if (busqueda.Read())
                    {
                        en.Id = Convert.ToInt32(busqueda["id"]);
                        en.PrecioTotal = Convert.ToSingle(busqueda["precioTotal"]);
                        en.DeUsuario = Convert.ToInt32(busqueda["deUsuario"]);
                        en.Envio = Convert.ToInt32(busqueda["envio"]);
                    }
                    else
                    {
                        return false;
                    }
                }

                string productosQuery = "SELECT ProductoId, Cantidad FROM [dbo].[PedidoProductos] WHERE PedidoId = @pedidoId";
                SqlCommand cmdProductos = new SqlCommand(productosQuery, connection);
                cmdProductos.Parameters.AddWithValue("@pedidoId", en.Id);

                en.Productos = new Dictionary<int, int>();
                using (SqlDataReader reader = cmdProductos.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productoId = Convert.ToInt32(reader["ProductoId"]);
                        int cantidad = Convert.ToInt32(reader["Cantidad"]);
                        en.Productos.Add(productoId, cantidad);
                    }
                }
            }
            catch (Exception e)
            {
                checkRead = false;
            }
            finally
            {
                connection?.Close();
            }

            return checkRead;
        }
    }
}