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
            constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public bool Create(ENCamiseta en)
        {
            bool checkCreate = false;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string insertQuery = "INSERT INTO [dbo].[Camiseta] (id, nombre, talla, precio, stock, categoria) VALUES (@id, @nombre, @talla, @precio, @stock, @categoria)";
                string checkQuery = "SELECT 1 FROM [dbo].[Camiseta] where id = @id"; //Query para verificar que no exista una camiseta con ese id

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
                consulta.Parameters.AddWithValue("@idPorveedor", en.IdProveedor);
                consulta.Parameters.AddWithValue("@image", en.Imagen);
                consulta.ExecuteNonQuery();
                checkCreate = true;
                Console.WriteLine("Camiseta creado con éxito");
            }
            catch (SqlException)
            {
                checkCreate = false;
                return checkCreate;
    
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

                string updateQuery = "UPDATE [dbo].[Camiseta] SET id = @id, name = @name, talla = @talla, precio = @precio, stock = @stock, categoria = @categoria WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Camiseta] where id = @id";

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
                consulta.Parameters.AddWithValue("@idPorveedor", en.IdProveedor);
                consulta.Parameters.AddWithValue("@image", en.Imagen);
                consulta.ExecuteNonQuery();
                checkUpdate = true;
                Console.WriteLine("Camiseta actualizada con éxito");
            }
            catch (SqlException)
            {
                checkUpdate = false;
                return checkUpdate;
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

                string deleteQuery = "DELETE FROM [dbo].[Camiseta] WHERE id = @id";
                string checkQuery = "SELECT 1 FROM [dbo].[Camiseta] where id = @id";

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
            catch (SqlException)
            {
                checkDelete = false;
                return checkDelete;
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

                string query = "SELECT * FROM [dbo].[Camiseta] WHERE id = @id";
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
                    en.IdProveedor = Convert.ToInt32(busqueda["idProveedor"]);
                    en.Imagen = busqueda["imagen_url"].ToString();
                }
                else checkRead = false;
            }
            catch (SqlException)
            {
                checkRead = false;
                return checkRead;
            }
            finally
            {
                busqueda.Close();
                connection.Close();
            }

            return checkRead;
        }
        public List<ENCamiseta> ReadAll()
        {
            List<ENCamiseta> listaCamisetas = new List<ENCamiseta>();
            SqlConnection conexion = null;
            SqlDataReader busqueda = null;

            try
            {
                // Crear conexión a la base de datos
                conexion = new SqlConnection(constring);
                conexion.Open();

                // Crear el comando SQL
                string query = "SELECT * FROM [dbo].[Camiseta]";
                SqlCommand consulta = new SqlCommand(query, conexion);

                // Ejecutar la consulta
                busqueda = consulta.ExecuteReader();

                // Leer los resultados de la consulta
                while (busqueda.Read())
                {
                    // Crear un objeto ENCamiseta y asignar los valores obtenidos de la base de datos
                    ENCamiseta camiseta = new ENCamiseta();

                    camiseta.Id = Convert.ToInt32(busqueda["id"]);
                    camiseta.Nombre = busqueda["nombre"].ToString();
                    camiseta.Talla = busqueda["talla"].ToString();
                    camiseta.Precio = Convert.ToSingle(busqueda["precio"]);
                    camiseta.Stock = Convert.ToInt32(busqueda["stock"]);
                    camiseta.Categoria = Convert.ToInt32(busqueda["categoria"]);
                    camiseta.IdProveedor = busqueda["idProveedor"] != DBNull.Value ? Convert.ToInt32(busqueda["idProveedor"]) : 0;
                    camiseta.Imagen = busqueda["imagen_url"] != DBNull.Value ? busqueda["imagen_url"].ToString() : string.Empty;
                    

                    // Agregar el objeto camiseta a la lista
                    listaCamisetas.Add(camiseta);
                }
            }
            catch (SqlException)
            {
                // Manejo de excepciones, devolver una lista vacía si ocurre un error
                return new List<ENCamiseta>();
            }
            finally
            {
                // Asegurarse de cerrar el DataReader y la conexión
                if (busqueda != null) busqueda.Close();
                if (conexion != null) conexion.Close();
            }

            // Retornar la lista de camisetas
            return listaCamisetas;
        }

        public List<ENCamiseta> ReadSimilar(string termino)
        {
            List<ENCamiseta> listaCamisetas = new List<ENCamiseta>();
            SqlConnection conexion = null;
            SqlDataReader busqueda = null;

            try {
                // Crear conexión a la base de datos
                conexion = new SqlConnection(constring);
                conexion.Open();

                // Crear el comando SQL
                string query = "SELECT * FROM [dbo].[Camiseta] WHERE LOWER(nombre) LIKE @term";
                SqlCommand consulta = new SqlCommand(query, conexion);
                consulta.Parameters.AddWithValue("@term", "%" + termino.ToLower() + "%");

                busqueda = consulta.ExecuteReader();

                while(busqueda.Read())
                {
                    ENCamiseta camiseta = new ENCamiseta();

                    camiseta.Id = Convert.ToInt32(busqueda["id"]);
                    camiseta.Nombre = busqueda["nombre"].ToString();
                    camiseta.Talla = busqueda["talla"].ToString();
                    camiseta.Precio = Convert.ToSingle(busqueda["precio"]);
                    camiseta.Stock = Convert.ToInt32(busqueda["stock"]);
                    camiseta.Categoria = Convert.ToInt32(busqueda["categoria"]);
                    camiseta.IdProveedor = busqueda["idProveedor"] != DBNull.Value ? Convert.ToInt32(busqueda["idProveedor"]) : 0;
                    camiseta.Imagen = busqueda["imagen_url"] != DBNull.Value ? busqueda["imagen_url"].ToString() : string.Empty;

                    listaCamisetas.Add(camiseta);
                }
            }
            catch (SqlException)
            {
                return new List<ENCamiseta>();
            }
            finally
            {
                if (busqueda != null) busqueda.Close();
                if (conexion != null) conexion.Close();
            }

            return listaCamisetas;
        }
        /*
         * 
         * Devuelve todas las camisetas que pertenecen a la categoría indicada.
         * 
         * 
         */
        public List<ENCamiseta> ReadByCategory(int categoriaId)
        {
            var lista = new List<ENCamiseta>();
            using (var conn = new SqlConnection(constring))
            {
                conn.Open();
                const string sql = @"
                SELECT id, nombre, talla, precio, stock, categoria, idProveedor, imagen_url
                FROM Camiseta
                WHERE categoria = @categoriaId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@categoriaId", categoriaId);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            lista.Add(new ENCamiseta
                            {
                                Id = rdr.GetInt32(rdr.GetOrdinal("id")),
                                Nombre = rdr.GetString(rdr.GetOrdinal("nombre")),
                                Talla = rdr.GetString(rdr.GetOrdinal("talla")),
                                Precio = Convert.ToSingle(rdr["precio"]),
                                Stock = rdr.GetInt32(rdr.GetOrdinal("stock")),
                                Categoria = rdr.GetInt32(rdr.GetOrdinal("categoria")),
                                IdProveedor = rdr.IsDBNull(rdr.GetOrdinal("idProveedor"))
                                                 ? 0
                                                 : rdr.GetInt32(rdr.GetOrdinal("idProveedor")),
                                Imagen = rdr.IsDBNull(rdr.GetOrdinal("imagen_url"))
                                                 ? string.Empty
                                                 : rdr.GetString(rdr.GetOrdinal("imagen_url"))
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
