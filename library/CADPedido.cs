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
                                                                    // tupla con los datos necesarios
        public bool FormalizarPedido(int usuarioId, Dictionary<int, (int cantidad, string talla, decimal precioUnitario)> carrito, decimal precioTotal)
        {
            bool checkFormalizar = false;
            SqlConnection connection = null;
            SqlTransaction transaction = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();
                transaction = connection.BeginTransaction();

                // Validar stock antes de continuar
                foreach (var item in carrito)
                {
                    int camisetaId = item.Key;
                    int cantidad = item.Value.cantidad;

                    string stockQuery = "SELECT Stock FROM Camiseta WHERE Id = @id";
                    SqlCommand stockCmd = new SqlCommand(stockQuery, connection, transaction);
                    stockCmd.Parameters.AddWithValue("@id", camisetaId);
                    int stockDisponible = (int)stockCmd.ExecuteScalar();

                    if (stockDisponible < cantidad)
                    {
                        throw new Exception($"Stock insuficiente para la camiseta con ID {camisetaId}. Stock disponible: {stockDisponible}");
                    }
                }

                string insertPedido = @"INSERT INTO [dbo].[Pedido] (precioTotal, Usuario, FechaPedido) 
                              OUTPUT INSERTED.id 
                              VALUES (@precioTotal, @Usuario, GETDATE())";
                SqlCommand pedidoCmd = new SqlCommand(insertPedido, connection, transaction);
                pedidoCmd.Parameters.AddWithValue("@precioTotal", precioTotal);
                pedidoCmd.Parameters.AddWithValue("@Usuario", usuarioId);
                int pedidoId = (int)pedidoCmd.ExecuteScalar();

                // Insertar productos asociados al pedido
                foreach (var item in carrito)
                {
                    string insertProducto = "INSERT INTO [dbo].[PedidoProducto] (pedidoId, camisetaId, talla, cantidad, precioUnitario) VALUES (@pedidoId, @camisetaId, @talla, @cantidad, @precioUnitario)";
                    SqlCommand productoCmd = new SqlCommand(insertProducto, connection, transaction);
                    productoCmd.Parameters.AddWithValue("@pedidoId", pedidoId);
                    productoCmd.Parameters.AddWithValue("@camisetaId", item.Key);
                    productoCmd.Parameters.AddWithValue("@talla", item.Value.talla);
                    productoCmd.Parameters.AddWithValue("@cantidad", item.Value.cantidad);
                    productoCmd.Parameters.AddWithValue("@precioUnitario", item.Value.precioUnitario);
                    productoCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                checkFormalizar = true;
            }
            catch (Exception e)
            {
                transaction?.Rollback();
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                connection?.Close();
            }

            return checkFormalizar;
        }
        public DataTable ObtenerIngresosParaGrafica()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(constring))
            {
                string query = @"SELECT 
                            YEAR(FechaPedido) AS Año,
                            MONTH(FechaPedido) AS Mes,
                            SUM(precioTotal) AS Total
                        FROM Pedido
                        GROUP BY YEAR(FechaPedido), MONTH(FechaPedido)
                        ORDER BY Año, Mes";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable ObtenerTodosLosPedidosNoCompletados()
        {
            DataTable pedidosTable = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {

                    string query = @"SELECT p.id AS Id, u.nombre AS Usuario, p.precioTotal AS PrecioTotal, p.FechaPedido AS FechaPedido 
                                   FROM Pedido p INNER JOIN UsuarioRegistrado u ON p.Usuario = u.id WHERE p.Completado = 0 ORDER BY p.FechaPedido DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        adapter.Fill(pedidosTable);  // Carga los datos de forma desconectada
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener los pedidos: " + ex.Message);
            }

            return pedidosTable;
        }

        public DataTable ObtenerDetallePedido(int pedidoId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {
                    string query = @"SELECT 
                                cp.camisetaId AS Id,
                                c.nombre AS Nombre,
                                c.imagen_url AS Imagen,
                                cp.talla AS Talla,
                                cp.cantidad AS Cantidad,
                                cp.precioUnitario AS PrecioUnitario
                             FROM PedidoProducto cp
                             INNER JOIN Camiseta c ON cp.camisetaId = c.id
                             WHERE cp.pedidoId = @pedidoId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@pedidoId", pedidoId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de error (puedes loguearlo o mostrarlo)
                Console.WriteLine("Error al obtener detalle del pedido: " + ex.Message);
            }

            return dt;
        }

        public decimal ObtenerTotalPedido(string pedidoId)
        {
            decimal total = 0;

            string query = @"
            SELECT SUM(cantidad * precioUnitario) AS Total
            FROM PedidoProducto
            WHERE pedidoId = @pedidoId";

            using (SqlConnection con = new SqlConnection(constring))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@pedidoId", pedidoId);
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    total = Convert.ToDecimal(result);
                }
            }

            return total;
        }

        public bool MarcarPedidoComoCompletado(string pedidoId)
        {
            bool marcadoCorrectamente = false;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string query = "UPDATE Pedido SET Completado = 1 WHERE id = @pedidoId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@pedidoId", pedidoId);

                int filasAfectadas = command.ExecuteNonQuery();
                marcadoCorrectamente = filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al marcar el pedido como completado: " + ex.Message);
            }
            finally
            {
                connection?.Close();
            }

            return marcadoCorrectamente;
        }

    }
}