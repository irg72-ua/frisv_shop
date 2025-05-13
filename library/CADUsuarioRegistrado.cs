using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Library
{
    public class CADUsuarioRegistrado
    {
        private string _constring;
        public CADUsuarioRegistrado()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }
        public bool CrearUsuario(ENUsuarioRegistrado usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO UsuarioRegistrado
                    (nombre, email, contrasena, direccion, fechaRegistro, esAdmin)
                    VALUES (@nombre, @email, @contrasena, @direccion, @fechaRegistro, @esAdmin)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", usuario.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasenya ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@direccion", usuario.Direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaRegistro", usuario.FechaRegistro);
                    cmd.Parameters.AddWithValue("@esAdmin", usuario.EsAdmin);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                // Guardar el error en un log o mostrar detalles
                System.Diagnostics.Debug.WriteLine("ERROR SQL: " + ex.Message);
                return false;
            }
        }
        public bool LeerPorEmail(ENUsuarioRegistrado usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM UsuarioRegistrado WHERE email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        usuario.Id = Convert.ToInt32(reader["id"]);
                        usuario.Nombre = reader["nombre"].ToString();
                        usuario.Contrasenya = reader["contrasena"].ToString();
                        usuario.Direccion = reader["direccion"].ToString();
                        usuario.FechaRegistro = Convert.ToDateTime(reader["fechaRegistro"]);
                        usuario.EsAdmin = Convert.ToBoolean(reader["esAdmin"]);
                        return true;
                    }
                    return false;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al leer usuario por email: {0}", ex.Message);
                return false;
            }
        }

        public string ObtenerContrasenyaPorEmail(string email)
        {
            string contrasenya = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT contrasena FROM UsuarioRegistrado WHERE email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        contrasenya = reader["contrasenya"].ToString();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al obtener contraseña: {0}", ex.Message);
            }

            return contrasenya;
        }

        public bool Actualizar(ENUsuarioRegistrado usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE UsuarioRegistrado SET 
                                        nombre = @nombre,
                                        direccion = @direccion,
                                        contrasenya = @contrasenya,
                                        esAdmin = @esAdmin 
                                        WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@direccion", usuario.Direccion);
                    cmd.Parameters.AddWithValue("@contrasenya", usuario.Contrasenya);
                    cmd.Parameters.AddWithValue("@esAdmin", usuario.EsAdmin);
                    cmd.Parameters.AddWithValue("@id", usuario.Id);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al actualizar usuario: {0}", ex.Message);
                return false;
            }
        }

        // Eliminar usuario por ID
        public bool Eliminar(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM UsuarioRegistrado WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al eliminar usuario: {0}", ex.Message);
                return false;
            }
        }

        // Leer todos los usuarios
        public List<ENUsuarioRegistrado> LeerTodos()
        {
            List<ENUsuarioRegistrado> lista = new List<ENUsuarioRegistrado>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM UsuarioRegistrado";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENUsuarioRegistrado u = new ENUsuarioRegistrado
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["nombre"].ToString(),
                            Email = reader["email"].ToString(),
                            Contrasenya = reader["contrasenya"].ToString(),
                            Direccion = reader["direccion"].ToString(),
                            FechaRegistro = Convert.ToDateTime(reader["fechaRegistro"]),
                            EsAdmin = Convert.ToBoolean(reader["esAdmin"])
                        };
                        lista.Add(u);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al leer usuarios: {0}", ex.Message);
            }

            return lista;
        }
    }
}
