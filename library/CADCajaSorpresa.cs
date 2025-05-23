
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using library.Excepciones; 


namespace library
{
   
    public class CADCajaSorpresa
    {
        // Cadena de conexión a la base de datos, la cargo desde el archivo de configuración
        private string _constring;

        // Constructor: leo la cadena de conexión desde web.config o app.config usando ConfigurationManager
        public CADCajaSorpresa()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        // Este método devuelve una lista de cajas sorpresa desde la base de datos.
        // Acepta un string de filtro para decidir el orden (por precio, nombre o por defecto ID).
        public List<ENCajaSorpresa> ObtenerCajas(string filtro)
        {
            List<ENCajaSorpresa> lista = new List<ENCajaSorpresa>();
            string orden = ""; // Variable para construir dinámicamente la cláusula ORDER BY

            // Según el filtro recibido, preparo la ordenación de la consulta
            switch (filtro)
            {
                case "precio":
                    orden = "ORDER BY precio DESC";
                    break;
                case "nombre":
                    orden = "ORDER BY nombre ASC";
                    break;
                default:
                    orden = "ORDER BY id ASC"; // Si no llega ningún filtro válido, ordeno por ID por defecto
                    break;
            }

            try
            {
                // Uso acceso desconectado mediante SqlDataAdapter y DataTable
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    string query = $"SELECT * FROM CajaSorpresa {orden}";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt); // Lleno el DataTable con los resultados de la consulta

                    // Recorro todas las filas del DataTable para convertirlas en objetos ENCajaSorpresa
                    foreach (DataRow row in dt.Rows)
                    {
                        ENCajaSorpresa caja = new ENCajaSorpresa
                        {
                            Id = Convert.ToInt32(row["id"]),
                            Nombre = row["nombre"].ToString(),
                            Precio = Convert.ToDecimal(row["precio"]),
                            ImagenUrl = row["imagenUrl"].ToString()
                        };
                        lista.Add(caja); // Agrego la caja a la lista final
                    }
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error durante la consulta, lo muestro por consola
                // (Esto podría mejorarse en el futuro lanzando una excepción personalizada)
                Console.WriteLine("Error al obtener cajas sorpresa: " + ex.Message);
            }

            return lista; // Devuelvo la lista de cajas (aunque esté vacía si algo falla)
        }

        // Método para insertar una nueva caja sorpresa en la base de datos
        public bool InsertarCaja(ENCajaSorpresa caja)
        {
            using (SqlConnection conn = new SqlConnection(_constring))
            {
                conn.Open(); // Abro conexión con la base de datos

                string query = "INSERT INTO CajaSorpresa (nombre, precio) VALUES (@nombre, @precio)";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Asigno los parámetros para evitar inyecciones SQL
                cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                cmd.Parameters.AddWithValue("@precio", caja.Precio);

                int rowsAffected = cmd.ExecuteNonQuery(); // Ejecuto la consulta

                // Si no se insertó ninguna fila, lanzo una excepción personalizada
                if (rowsAffected == 0)
                {
                    throw new CajaSorpresaException("No se pudo insertar la caja sorpresa.");
                }

                return true; // Si todo fue bien, devuelvo true
            }
        }

        // Método para eliminar una caja de la base de datos según su ID
        public bool EliminarCaja(int id)
        {
            using (SqlConnection conn = new SqlConnection(_constring))
            {
                conn.Open(); // Abro la conexión

                string query = "DELETE FROM CajaSorpresa WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id); // Paso el ID como parámetro

                int rowsAffected = cmd.ExecuteNonQuery(); // Ejecuto la eliminación

                // Si no se eliminó ninguna fila, significa que el ID no existe
                if (rowsAffected == 0)
                {
                    throw new CajaSorpresaException($"No se encontró ninguna caja con ID {id} para eliminar.");
                }

                return true; // Todo correcto
            }
        }

        // Método para actualizar una caja ya existente (nombre y precio)
        public bool ActualizarCaja(ENCajaSorpresa caja)
        {
            using (SqlConnection conn = new SqlConnection(_constring))
            {
                conn.Open(); // Abro la conexión

                string query = @"UPDATE CajaSorpresa 
                                 SET nombre = @nombre, precio = @precio 
                                 WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Asigno los nuevos valores
                cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                cmd.Parameters.AddWithValue("@precio", caja.Precio);
                cmd.Parameters.AddWithValue("@id", caja.Id); // Necesario para saber qué caja actualizar

                int rowsAffected = cmd.ExecuteNonQuery(); // Ejecuto la actualización

                // Si no se modificó ninguna fila, el ID no existe en la base de datos
                if (rowsAffected == 0)
                {
                    throw new CajaSorpresaException($"No se encontró ninguna caja con ID {caja.Id} para actualizar.");
                }

                return true; // Actualización exitosa
            }
        }
    }
}
