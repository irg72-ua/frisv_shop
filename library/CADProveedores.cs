using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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
                    cmd.Parameters.AddWithValue("@nombre", proveedor.GetNombre());
                    cmd.Parameters.AddWithValue("@email", proveedor.GetEmail());
                    cmd.Parameters.AddWithValue("@contrasenya", proveedor.GetContrasenya());
                    cmd.Parameters.AddWithValue("@direccion", proveedor.GetDireccion());
                    cmd.Parameters.AddWithValue("@fechaRegistro", proveedor.GetFechaRegistro());
                    cmd.Parameters.AddWithValue("@descripcion", proveedor.GetDescripcion());
                    cmd.Parameters.AddWithValue("@estaActivo", proveedor.GetEstaActivo());
                    cmd.Parameters.AddWithValue("@telefono", proveedor.GetTelefono());
                    cmd.Parameters.AddWithValue("@categoria", proveedor.GetCategoria());

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL al crear proveedor: " + ex.Message);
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
                    cmd.Parameters.AddWithValue("@Email", proveedor.GetEmail());

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        proveedor.SetId(Convert.ToInt32(reader["id"]));
                        proveedor.SetNombre(reader["nombre"].ToString());
                        proveedor.SetContrasenya(reader["contrasenya"].ToString());
                        proveedor.SetDireccion(reader["direccion"].ToString());
                        proveedor.SetFechaRegistro(Convert.ToDateTime(reader["fechaRegistro"]));
                        proveedor.SetDescripcion(reader["descripcion"].ToString());
                        proveedor.SetEstaActivo(Convert.ToBoolean(reader["estaActivo"]));
                        proveedor.SetTelefono(reader["telefono"].ToString());
                        proveedor.SetCategoria(reader["categoria"].ToString());
                        return true;
                    }
                    return false;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL al leer proveedor por email: " + ex.Message);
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
                throw new Exception("Error en SQL al obtener contraseña: " + ex.Message);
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
                    cmd.Parameters.AddWithValue("@nombre", proveedor.GetNombre());
                    cmd.Parameters.AddWithValue("@direccion", proveedor.GetDireccion());
                    cmd.Parameters.AddWithValue("@contrasenya", proveedor.GetContrasenya());
                    cmd.Parameters.AddWithValue("@descripcion", proveedor.GetDescripcion());
                    cmd.Parameters.AddWithValue("@estaActivo", proveedor.GetEstaActivo());
                    cmd.Parameters.AddWithValue("@telefono", proveedor.GetTelefono());
                    cmd.Parameters.AddWithValue("@categoria", proveedor.GetCategoria());
                    cmd.Parameters.AddWithValue("@id", proveedor.GetId());

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL al actualizar proveedor: " + ex.Message);
            }
        }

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
                throw new Exception("Error en SQL al eliminar proveedor: " + ex.Message);
            }
        }

        public List<ENProveedores> LeerTodos()
        {
            List<ENProveedores> lista = new List<ENProveedores>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    string query = "SELECT * FROM Proveedores";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt); // Llena el DataTable, manejando conexión automáticamente

                    foreach (DataRow row in dt.Rows)
                    {
                        ENProveedores p = new ENProveedores();
                        p.SetId(Convert.ToInt32(row["id"]));
                        p.SetNombre(row["nombre"].ToString());
                        p.SetEmail(row["email"].ToString());
                        p.SetContrasenya(row["contrasenya"].ToString());
                        p.SetDireccion(row["direccion"].ToString());
                        p.SetFechaRegistro(Convert.ToDateTime(row["fechaRegistro"]));
                        p.SetDescripcion(row["descripcion"].ToString());
                        p.SetEstaActivo(Convert.ToBoolean(row["estaActivo"]));
                        p.SetTelefono(row["telefono"].ToString());
                        p.SetCategoria(row["categoria"].ToString());

                        lista.Add(p);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error en SQL al leer proveedores: " + ex.Message);
            }

            return lista;
        }

    }
}
