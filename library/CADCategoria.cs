using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
namespace library
{
    class CADCategoria
    {

        private string _constring;
        public CADCategoria()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconec"].ToString();
        }

        public bool CreateCategoria(ENCategoria categoria)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Categoria
                                    (idCategoria, nombreCategoria, descripcionCategoria)
                                    VALUES (@idCategoria, @nombreCategoria, @descripcionCategoria)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idCategoria", categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("@nombreCategoria", categoria.NombreCategoria);
                    cmd.Parameters.AddWithValue("@descripcionCategoria", categoria.DescripcionCategoria);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al crear la categoría: {0}", ex.Message);
                return false;
            }
        }
        public bool UpdateCategoria(ENCategoria categoria)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"UPDATE Categoria
                                    SET nombreCategoria = @nombreCategoria, descripcionCategoria = @descripcionCategoria
                                    WHERE idCategoria = @idCategoria";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idCategoria", categoria.IdCategoria);
                    cmd.Parameters.AddWithValue("@nombreCategoria", categoria.NombreCategoria);
                    cmd.Parameters.AddWithValue("@descripcionCategoria", categoria.DescripcionCategoria);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al actualizar la categoría: {0}", ex.Message);
                return false;
            }
        }
        public bool DeleteCategoria(int idCategoria)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Categoria WHERE idCategoria = @idCategoria";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al eliminar la categoría: {0}", ex.Message);
                return false;
            }
        }
        
    }
}
