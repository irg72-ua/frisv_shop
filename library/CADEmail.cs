using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Library
{
    public class CADEmail
    {
        private string connectionString = "tu_connection_string"; //Reemplazar luego

        // Método para obtener todos los correos electrónicos de los usuarios
        public List<ENEmail> ObtenerCorreos()
        {
            List<ENEmail> listaCorreos = new List<ENEmail>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT email FROM UsuarioRegistrado"; 

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ENEmail correo = new ENEmail
                        {
                            Email = reader["email"].ToString() // Guardamos el correo electrónico
                        };
                        listaCorreos.Add(correo); // Añadimos a la lista
                    }
                }
            }

            return listaCorreos; // Retornamos la lista con todos los correos
        }
    }
}

