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

    }
}