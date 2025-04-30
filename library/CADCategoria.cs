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
                                    (Id, Marca, Equipo)
                                    VALUES (@Id, @Marca, @Equipo)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", categoria.Id);
                    cmd.Parameters.AddWithValue("@Marca", categoria.Marca);
                    cmd.Parameters.AddWithValue("@descripcionCategoria", categoria.Equipo);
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
                                    SET Marca = @Marca, Equipo = @Equipo
                                    WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", categoria.Id);
                    cmd.Parameters.AddWithValue("@Marca", categoria.Marca);
                    cmd.Parameters.AddWithValue("@descripcionCategoria", categoria.Equipo);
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
        public bool DeleteCategoria(int Id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "DELETE FROM Categoria WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id",Id);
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
