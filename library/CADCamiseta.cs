using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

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

                string insertQuery = @"INSERT INTO [dbo].[Camiseta] 
                    (id, nombre, talla, precio, stock, categoria, idProveedor, imagen_url) 
                    VALUES (@id, @nombre, @talla, @precio, @stock, @categoria, @idProveedor, @image)";

                string checkQuery = "SELECT 1 FROM [dbo].[Camiseta] WHERE id = @id";

                SqlCommand verificar = new SqlCommand(checkQuery, connection);
                verificar.Parameters.AddWithValue("@id", en.Id);
                object result = verificar.ExecuteScalar();

                if (result != null)
                    throw new Exception("Ya existe una camiseta con este id.");

                SqlCommand consulta = new SqlCommand(insertQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@nombre", en.Nombre);
                consulta.Parameters.AddWithValue("@talla", en.Talla);
                consulta.Parameters.AddWithValue("@precio", en.Precio);
                consulta.Parameters.AddWithValue("@stock", en.Stock);
                consulta.Parameters.AddWithValue("@categoria", en.Categoria);
                consulta.Parameters.AddWithValue("@idProveedor", en.IdProveedor);
                consulta.Parameters.AddWithValue("@image", en.Imagen);

                consulta.ExecuteNonQuery();
                checkCreate = true;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                connection?.Close();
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

                string updateQuery = @"UPDATE [dbo].[Camiseta] 
                    SET nombre = @nombre, 
                        talla = @talla, 
                        precio = @precio, 
                        stock = @stock, 
                        categoria = @categoria, 
                        idProveedor = @idProveedor, 
                        imagen_url = @image 
                    WHERE id = @id";

                SqlCommand consulta = new SqlCommand(updateQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);
                consulta.Parameters.AddWithValue("@nombre", en.Nombre);
                consulta.Parameters.AddWithValue("@talla", en.Talla);
                consulta.Parameters.AddWithValue("@precio", en.Precio);
                consulta.Parameters.AddWithValue("@stock", en.Stock);
                consulta.Parameters.AddWithValue("@categoria", en.Categoria);
                consulta.Parameters.AddWithValue("@idProveedor", en.IdProveedor);
                consulta.Parameters.AddWithValue("@image", en.Imagen);

                checkUpdate = consulta.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                connection?.Close();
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
                SqlCommand consulta = new SqlCommand(deleteQuery, connection);
                consulta.Parameters.AddWithValue("@id", en.Id);

                checkDelete = consulta.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                connection?.Close();
            }
            return checkDelete;
        }

        public bool Read(ENCamiseta en)
        {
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
                    en.Precio = Convert.ToDecimal(busqueda["precio"]);
                    en.Stock = Convert.ToInt32(busqueda["stock"]);
                    en.Categoria = Convert.ToInt32(busqueda["categoria"]);
                    en.IdProveedor = Convert.ToInt32(busqueda["idProveedor"]);
                    en.Imagen = busqueda["imagen_url"].ToString();
                    return true;
                }
                return false;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                busqueda?.Close();
                connection?.Close();
            }
        }

        public List<ENCamiseta> ReadAll()
        {
            List<ENCamiseta> lista = new List<ENCamiseta>();
            SqlConnection connection = null;
            SqlDataReader busqueda = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string query = "SELECT * FROM [dbo].[Camiseta]";
                SqlCommand consulta = new SqlCommand(query, connection);
                busqueda = consulta.ExecuteReader();

                while (busqueda.Read())
                {
                    ENCamiseta camiseta = new ENCamiseta
                    {
                        Id = Convert.ToInt32(busqueda["id"]),
                        Nombre = busqueda["nombre"].ToString(),
                        Talla = busqueda["talla"].ToString(),
                        Precio = Convert.ToDecimal(busqueda["precio"]),
                        Stock = Convert.ToInt32(busqueda["stock"]),
                        Categoria = Convert.ToInt32(busqueda["categoria"]),
                        IdProveedor = Convert.ToInt32(busqueda["idProveedor"]),
                        Imagen = busqueda["imagen_url"].ToString()
                    };
                    lista.Add(camiseta);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                busqueda?.Close();
                connection?.Close();
            }
        }
        public List<ENCamiseta> ReadSimilar(string termino)
        {
            List<ENCamiseta> lista = new List<ENCamiseta>();
            SqlConnection connection = null;
            SqlDataReader busqueda = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string query = "SELECT * FROM [dbo].[Camiseta] WHERE LOWER(nombre) LIKE @term";
                SqlCommand consulta = new SqlCommand(query, connection);
                consulta.Parameters.AddWithValue("@term", "%" + termino.ToLower() + "%");

                busqueda = consulta.ExecuteReader();

                while (busqueda.Read())
                {
                    ENCamiseta camiseta = new ENCamiseta
                    {
                        Id = Convert.ToInt32(busqueda["id"]),
                        Nombre = busqueda["nombre"].ToString(),
                        Talla = busqueda["talla"].ToString(),
                        Precio = Convert.ToDecimal(busqueda["precio"]),
                        Stock = Convert.ToInt32(busqueda["stock"]),
                        Categoria = Convert.ToInt32(busqueda["categoria"]),
                        IdProveedor = Convert.ToInt32(busqueda["idProveedor"]),
                        Imagen = busqueda["imagen_url"].ToString()
                    };
                    lista.Add(camiseta);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
            finally
            {
                busqueda?.Close();
                connection?.Close();
            }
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
                                Precio = Convert.ToDecimal(rdr["precio"]),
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