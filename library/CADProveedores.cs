using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Library
{
    public class CADProveedores
    {
        private string _constring;
        public CADProveedores()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconec"].ToString();
        }

        public bool CrearProveedor(ENProveedores proveedor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Proveedores
                                    (nombre, email, contrasenya, direccion, fechaRegistro, descripcion, estaActivo, telefono, categoria)
                                    VALUES (@nombre, @email, @contrasenya, @direccion, @fechaRegistro, @descripcion, @estaActivo, @telefono, @categoria)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                    cmd.Parameters.AddWithValue("@email", proveedor.Email);
                    cmd.Parameters.AddWithValue("@contrasenya", proveedor.Contrasenya);
                    cmd.Parameters.AddWithValue("@direccion", proveedor.Direccion);
                    cmd.Parameters.AddWithValue("@fechaRegistro", proveedor.FechaRegistro);
                    cmd.Parameters.AddWithValue("@descripcion", proveedor.Descripcion);
                    cmd.Parameters.AddWithValue("@estaActivo", proveedor.EstaActivo);
                    cmd.Parameters.AddWithValue("@telefono", proveedor.Telefono);
                    cmd.Parameters.AddWithValue("@categoria", proveedor.Categoria);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al crear proveedor: {0}, ex.Message");
                return false;
            }
        }

        public bool LeerPorEmail(ENProveedores proveedor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM Proveedores WHERE email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", proveedor.Email);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        proveedor.Id = Convert.ToInt32(reader["id"]);
                        proveedor.Nombre = reader["nombre"].ToString();
                        proveedor.Contrasenya = reader["contrasenya"].ToString();
                        proveedor.Direccion = reader["direccion"].ToString();
                        proveedor.FechaRegistro = Convert.ToDateTime(reader["fechaRegistro"]);
                        proveedor.Descripcion = reader["descripcion"].ToString();
                        proveedor.EstaActivo = Convert.ToBoolean(reader["estaActivo"]);
                        proveedor.Telefono = reader["telefono"].ToString();
                        proveedor.Categoria = reader["categoria"].ToString();
                        return true;
                    }
                    return false;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al leer proveedor por email: {0}", ex.Message);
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
                    string query = "SELECT contrasenya FROM Proveedores WHERE email = @Email";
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

        public bool Actualizar(ENProveedores proveedor)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Proveedores SET 
                                        nombre = @nombre,
                                        direccion = @direccion,
                                        contrasenya = @contrasenya,
                                        descripcion = @descripcion,
                                        estaActivo = @estaActivo,
                                        telefono = @telefono,
                                        categoria = @categoria
                                        WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                    cmd.Parameters.AddWithValue("@direccion", proveedor.Direccion);
                    cmd.Parameters.AddWithValue("@contrasenya", proveedor.Contrasenya);
                    cmd.Parameters.AddWithValue("@descripcion", proveedor.Descripcion);
                    cmd.Parameters.AddWithValue("@estaActivo", proveedor.EstaActivo);
                    cmd.Parameters.AddWithValue("@telefono", proveedor.Telefono);
                    cmd.Parameters.AddWithValue("@categoria", proveedor.Categoria);
                    cmd.Parameters.AddWithValue("@id", proveedor.Id);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al actualizar proveedor: {0}", ex.Message);
                return false;
            }
        }

        // Eliminar proveedor por ID
        public bool Eliminar(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Proveedores WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al eliminar proveedor: {0}", ex.Message);
                return false;
            }
        }

        // Leer todos los proveedores
        public List<ENProveedores> LeerTodos()
        {
            List<ENProveedores> lista = new List<ENProveedores>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT * FROM Proveedores";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENProveedores p = new ENProveedores
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["nombre"].ToString(),
                            Email = reader["email"].ToString(),
                            Contrasenya = reader["contrasenya"].ToString(),
                            Direccion = reader["direccion"].ToString(),
                            FechaRegistro = Convert.ToDateTime(reader["fechaRegistro"]),
                            Descripcion = reader["descripcion"].ToString(),
                            EstaActivo = Convert.ToBoolean(reader["estaActivo"]),
                            Telefono = reader["telefono"].ToString(),
                            Categoria = reader["categoria"].ToString(),
                        };
                        lista.Add(p);
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al leer proveedores: {0}", ex.Message);
            }

            return lista;
        }
    }
}
