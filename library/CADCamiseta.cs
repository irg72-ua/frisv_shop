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
    public class CADCamiseta
    {
        private string constring;

        public CADCamiseta()
        {
            //constring = ConfigurationManger.ConnectionString["Database"].ToString(); //Cambiar
        }

        public bool Create(ENCamiseta en)
        {
            bool checkCreate = false;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string insertQuery = "INSERT INTO [dbo].[Camisetas] (id, nombre, talla, precio, stock, categoria) VALUES (@id, @nombre, @talla, @precio, @stock, @categoria)";
                string checkQuery = "SELECT 1 FROM [dbo].[Camisetasw] where id = @id"; //Query para verificar que no exista una camiseta con ese id

                // Consultar si ya existe una camiseta con ese id
                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int alredyExists = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;


                if (alredyExists > 0)
                {
                    throw new Exception("Ya existe una camiseta con este id.");
                }

                SqlCommand consulta = new SqlCommand(insertQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@nombre", en.Nombre);
                consulta.Parameters.AddWithValue("@talla", en.Talla);
                consulta.Parameters.AddWithValue("@precio", en.Precio);
                consulta.Parameters.AddWithValue("@stock", en.Stock);
                consulta.Parameters.AddWithValue("@categoria", en.Categoria);
                consulta.ExecuteNonQuery();
                checkCreate = true;
                Console.WriteLine("Camiseta creado con éxito");
            }
            catch (SqlException e)
            {
                checkCreate = false;
                Console.WriteLine("Error: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                connection.Close();
            }

            return checkCreate;

        }

        public bool Update(ENCamiseta en)
        {
            bool checkUpdate = false;
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string updateQuery = "UPDATE [dbo].[Camisetas] SET id = @id, name = @name, talla = @talla, precio = @precio, stock = @stock, categoria = @categoria WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Camisetas] where id = @id";

                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int doesNotExist = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (doesNotExist == 0)
                {
                    throw new Exception("No existe una camiseta con ese id");
                }


                SqlCommand consulta = new SqlCommand(updateQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@nombre", en.Nombre);
                consulta.Parameters.AddWithValue("@talla", en.Talla);
                consulta.Parameters.AddWithValue("@precio", en.Precio);
                consulta.Parameters.AddWithValue("@stock", en.Stock);
                consulta.Parameters.AddWithValue("@categoria", en.Categoria);
                consulta.ExecuteNonQuery();
                checkUpdate = true;
                Console.WriteLine("Camiseta actualizada con éxito");
            }
            catch (SqlException e)
            {
                checkUpdate = false;
                Console.WriteLine("Error: " + e.Message);
            }
            catch (Exception e)
            {
                checkUpdate = false;
                Console.WriteLine("Erro: " + e.Message);
            }
            finally
            {
                connection.Close();
            }

            return checkUpdate;
        }


        public bool Delete(ENCamiseta en)
        {
            bool checkDelete = false;
            SqlConnection connection = null;
            try
            {

                connection = new SqlConnection(constring);
                connection.Open();

                string deleteQuery = "DELETE FROM [dbo].[Camisetas] WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Camisetas] where id = @id";

                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();
                int doesNotExist = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                if (doesNotExist == 0)
                {
                    throw new Exception("No existe una camiseta con ese id");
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
        public bool Read(ENCamiseta en)
        {
            bool checkRead = true;
            SqlConnection connection = null;
            SqlDataReader busqueda = null;
            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string query = "SELECT * FROM [dbo].[Camisetas] WHERE id = @id";
                SqlCommand consulta = new SqlCommand(query, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                busqueda = consulta.ExecuteReader();


                if (busqueda.Read())
                {
                    en.Id = Convert.ToInt32(busqueda["id"]);
                    en.Nombre = busqueda["nombre"].ToString();
                    en.Talla = busqueda["talla"].ToString();
                    en.Precio = Convert.ToSingle(busqueda["precio"]);
                    en.Stock = Convert.ToInt32(busqueda["stock"]);
                    en.Categoria = Convert.ToInt32(busqueda["categoria"]);
                }
                else checkRead = false;
            }
            catch (SqlException e)
            {
                checkRead = false;
                Console.WriteLine("Error: ", e.Message);
            }
            finally
            {
                busqueda.Close();
                connection.Close();
            }

            return checkRead;
        }
        //public bool AddToPedido(ENCamiseta e);
        //public bool DeleteFromPedido(ENCamiseta e);
    }
}
