// Uso librerías necesarias
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

// Declaro el namespace para agrupar mis clases
namespace library
{
    // Esta clase se encarga de la lógica de acceso a datos para las cajas sorpresa
    public class CADCajaSorpresa
    {
        // Cadena de conexión a la base de datos
        private string _constring;

        // Constructor: aquí obtengo la cadena de conexión desde el archivo de configuración (web.config o app.config)
        public CADCajaSorpresa()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        // Método para obtener la lista de cajas desde la base de datos con un filtro de ordenación
        public List<ENCajaSorpresa> ObtenerCajas(string filtro)
        {
            // Lista que voy a devolver con las cajas encontradas
            List<ENCajaSorpresa> lista = new List<ENCajaSorpresa>();
            string orden = "";

            // Según el filtro recibido, elijo el orden de la consulta SQL
            switch (filtro)
            {
                case "precio":
                    orden = "ORDER BY precio DESC"; // Ordena por precio descendente
                    break;
                case "nombre":
                    orden = "ORDER BY nombre ASC"; // Ordena por nombre alfabéticamente
                    break;
                default:
                    orden = "ORDER BY id ASC"; // Si no hay filtro válido, ordeno por ID
                    break;
            }

            try
            {
                // Me conecto a la base de datos
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    // Construyo la consulta SQL
                    string query = $"SELECT * FROM CajaSorpresa {orden}";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    // Leo todos los resultados y los convierto en objetos ENCajaSorpresa
                    while (reader.Read())
                    {
                        ENCajaSorpresa caja = new ENCajaSorpresa
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["precio"]),
                            ImagenUrl = reader["imagenUrl"].ToString()
                        };
                        lista.Add(caja); // Añado cada caja a la lista
                    }
                }
            }
            catch (Exception ex)
            {
                // Muestro error si algo falla al obtener las cajas
                Console.WriteLine("Error al obtener cajas sorpresa: " + ex.Message);
            }

            return lista; // Devuelvo la lista de cajas
        }

        // Método para insertar una nueva caja en la base de datos
        public bool InsertarCaja(ENCajaSorpresa caja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    // SQL para insertar una nueva caja
                    string query = "INSERT INTO CajaSorpresa (nombre, precio) VALUES (@nombre, @precio)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Le paso los parámetros a la consulta
                    cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                    cmd.Parameters.AddWithValue("@precio", caja.Precio);

                    // Ejecuto la consulta y devuelvo true si afectó alguna fila
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // Muestro error si algo falla al insertar
                Console.WriteLine("Error al insertar la caja sorpresa: " + ex.Message);
                return false;
            }
        }

        // Método para eliminar una caja por su ID
        public bool EliminarCaja(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    // SQL para eliminar la caja por ID
                    string query = "DELETE FROM CajaSorpresa WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    // Devuelvo true si se eliminó al menos una fila
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // Muestro error si algo falla al eliminar
                Console.WriteLine("Error al eliminar la caja sorpresa: " + ex.Message);
                return false;
            }
        }

        // Método para actualizar los datos de una caja existente
        public bool ActualizarCaja(ENCajaSorpresa caja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    // SQL para actualizar los datos de la caja
                    string query = @"UPDATE CajaSorpresa 
                                     SET nombre = @nombre, precio = @precio 
                                     WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Le paso los parámetros a la consulta
                    cmd.Parameters.AddWithValue("@nombre", caja.Nombre);
                    cmd.Parameters.AddWithValue("@precio", caja.Precio);
                    cmd.Parameters.AddWithValue("@id", caja.Id);

                    // Devuelvo true si se actualizó correctamente
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                // Muestro error si algo falla al actualizar
                Console.WriteLine("Error al actualizar: " + ex.Message);
                return false;
            }
        }
    }
}
