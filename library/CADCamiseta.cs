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

        /*
         * Insertar una nueva camiseta en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Create(ENCamiseta en)
        {
            bool checkCreate = false;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string insertQuery = @"INSERT INTO [dbo].[Camiseta] 
                    (nombre, talla, precio, stock, categoria, idProveedor, imagen_url) 
                    VALUES (@nombre, @talla, @precio, @stock, @categoria, @idProveedor, @image)";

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

        /*
         * Actualizar una camiseta en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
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

        /*
         * Borrar una camiseta en la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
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

        /*
         * Lee una camiseta de la base de datos.
         * Se utilizaría panel de administrado. (Futuras mejoras)
         */
        public bool Read(ENCamiseta en)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    string query = "SELECT * FROM [dbo].[Camiseta] WHERE id = @id";
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", en.Id);
                    adapter.SelectCommand = cmd;

                    DataTable dt = new DataTable();
                    adapter.Fill(dt); // Llena el DataTable y cierra la conexión automáticamente

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0]; // Como solo esperamos una fila
                        en.Id = Convert.ToInt32(row["id"]);
                        en.Nombre = row["nombre"].ToString();
                        en.Talla = row["talla"].ToString();
                        en.Precio = Convert.ToDecimal(row["precio"]);
                        en.Stock = Convert.ToInt32(row["stock"]);
                        en.Categoria = Convert.ToInt32(row["categoria"]);
                        en.IdProveedor = Convert.ToInt32(row["idProveedor"]);
                        en.Imagen = row["imagen_url"].ToString();

                        return true;
                    }
                    return false;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL: " + ex.Message);
            }
        }

        /*
         * Lee todas las camiseta de la base de datos.
         * Se utiliza en Default para mostar las camiseta. (Futuras mejoras)
         */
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

        /*
         * Lee todas las camiseta de la base de datos.
         * Se utiliza en Default para mostar la busqueda de camisetas. (Futuras mejoras)
         */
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
        public ENCamiseta ObtenerCamisetaAleatoria()
        {
            SqlConnection connection = null;
            SqlDataReader reader = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string query = "SELECT TOP 1 * FROM [dbo].[Camiseta] ORDER BY NEWID()";
                SqlCommand command = new SqlCommand(query, connection);
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ENCamiseta
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Nombre = reader["nombre"].ToString(),
                        Talla = reader["talla"].ToString(),
                        Precio = Convert.ToDecimal(reader["precio"]),
                        Stock = Convert.ToInt32(reader["stock"]),
                        Categoria = Convert.ToInt32(reader["categoria"]),
                        IdProveedor = Convert.ToInt32(reader["idProveedor"]),
                        Imagen = reader["imagen_url"].ToString()
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener camiseta aleatoria: " + ex.Message);
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }
        }

        /*Se usa para actualizar el stock despues de una compra*/
        public bool ActualizarStock(int camisetaId, int cantidadVendida)
        {
            bool actualizado = false;
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(constring);
                connection.Open();

                string updateQuery = @"
                    BEGIN TRAN
                    DECLARE @stockActual INT
                    SELECT @stockActual = stock 
                    FROM [dbo].[Camiseta] WITH (UPDLOCK) 
                    WHERE id = @camisetaId
            
                    IF @stockActual >= @cantidadVendida
                    BEGIN
                        UPDATE [dbo].[Camiseta] 
                        SET stock = @stockActual - @cantidadVendida 
                        WHERE id = @camisetaId
                    END
                    COMMIT TRAN";

                SqlCommand cmd = new SqlCommand(updateQuery, connection);
                cmd.Parameters.AddWithValue("@cantidadVendida", cantidadVendida);
                cmd.Parameters.AddWithValue("@camisetaId", camisetaId);

                int rowsAffected = cmd.ExecuteNonQuery();
                actualizado = rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al actualizar el stock: " + ex.Message);
            }
            finally
            {
                connection?.Close();
            }

            return actualizado;
        }


    }
}