using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using library.Excepciones;

namespace Library
{
    public class CADUsuarioRegistrado
    {
        private string _constring;

        public CADUsuarioRegistrado()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        /*
         * Inserta un nuevo usuario en la base de datos.
         * Utilizado al registrarse un nuevo usuario (Registro.aspx.cs).
         */
        public bool CrearUsuario(ENUsuarioRegistrado usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO UsuarioRegistrado
                    (nombre, email, contrasena, direccion, fechaRegistro)
                    VALUES (@nombre, @email, @contrasena, @direccion, @fechaRegistro)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", usuario.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasenya ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@direccion", usuario.Direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaRegistro", usuario.FechaRegistro);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException)
            {
                throw new Exception("Error al crear usuario");
            }
        }

        /*
         * Obtiene los datos de un usuario registrado a partir de su email.
         * Se utiliza principalmente durante el inicio de sesión para cargar sus datos.
         */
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
                        return true;
                    }
                    return false;
                }
            }
            catch (SqlException)
            {
                throw new Exception("Error al leer usuario por email: {0}");
            }
        }

        /*
         * Obtiene la contraseña de un usuario mediante su email.
         * Usado para validación en Login.aspx.cs o recuperación de contraseña.
         */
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
                        contrasenya = reader["contrasena"].ToString();
                    }
                }
                //Comprobamos que la contraseña no sea nula
                if (contrasenya == "") {
                    throw new UsuarioNoEncontradoException(email);
                }
            }
            catch (SqlException)
            {
                throw new UsuarioNoEncontradoException(email);
            }

            return contrasenya;
        }

        /*
         * Actualiza los datos de un usuario ya existente.
         * Usado desde el panel de edición de perfil del usuario.
         */
        public bool Actualizar(ENUsuarioRegistrado usuario)
        {
            try
            {
                using (var conn = new SqlConnection(_constring))
                using (var cmd = conn.CreateCommand())
                {
                    // Construir UPDATE dinámico
                    var sb = new StringBuilder();
                    sb.Append(@"UPDATE UsuarioRegistrado 
                        SET nombre    = @nombre,
                            direccion = @direccion,
                            email     = @email");
                    if (!string.IsNullOrWhiteSpace(usuario.Contrasenya))
                        sb.Append(", contrasenya = @contrasenya");
                    sb.Append(" WHERE id = @id");

                    cmd.CommandText = sb.ToString();

                    // Parámetros con tipo y tamaño explícito
                    cmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = usuario.Nombre ?? "";
                    cmd.Parameters.Add("@direccion", SqlDbType.NVarChar, 200).Value = usuario.Direccion ?? "";
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = usuario.Email ?? "";
                    if (!string.IsNullOrWhiteSpace(usuario.Contrasenya))
                        cmd.Parameters.Add("@contrasenya", SqlDbType.NVarChar, 128)
                           .Value = usuario.Contrasenya;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = usuario.Id;

                    conn.Open();

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (SqlException ex)
            {
                // Incluye el mensaje real en la excepción para depurar
                throw new Exception($"Error al actualizar en la base de datos: {ex.Message}", ex);
            }
        }

        /*
         * Elimina un usuario de la base de datos a partir de su ID.
         * Usado por administradores o al dar de baja una cuenta.
         */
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
            catch (SqlException)
            {
                throw new Exception("Error al eliminar usuario");
            }
        }

        /*
         * Obtiene una lista de todos los usuarios registrados.
         * Usado por administradores para mostrar todos los usuarios del sistema.
         */
        public List<ENUsuarioRegistrado> LeerTodos()
        {
            List<ENUsuarioRegistrado> lista = new List<ENUsuarioRegistrado>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    string query = "SELECT * FROM UsuarioRegistrado";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt); // Se llena el DataTable en memoria

                    foreach (DataRow row in dt.Rows)
                    {
                        ENUsuarioRegistrado u = new ENUsuarioRegistrado
                        {
                            Id = Convert.ToInt32(row["id"]),
                            Nombre = row["nombre"].ToString(),
                            Email = row["email"].ToString(),
                            Contrasenya = row["contrasena"].ToString(),
                            Direccion = row["direccion"].ToString(),
                            FechaRegistro = Convert.ToDateTime(row["fechaRegistro"]),
                            EsAdmin = Convert.ToBoolean(row["esAdmin"])
                        };
                        lista.Add(u);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al leer usuarios:");
            }

            return lista;
        }

    }
}
