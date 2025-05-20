using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace library
{
    /// <summary>
    /// Acceso a datos para la entidad Categoría (sólo Id y Liga)
    /// </summary>
    public class CADCategoria
    {
        private readonly string _constring;
        public CADCategoria()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public bool CreateCategoria(ENCategoria categoria)
        {
            try
            {
                using (var conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    const string sql = @"INSERT INTO Categoria (Id, Liga) VALUES (@Id, @Liga)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", categoria.Id);
                        cmd.Parameters.AddWithValue("@Liga", categoria.Liga);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException)
            {
                throw;
            }
        }

        public bool UpdateCategoria(ENCategoria categoria)
        {
            try
            {
                using (var conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    const string sql = @"UPDATE Categoria SET Liga = @Liga WHERE Id = @Id";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", categoria.Id);
                        cmd.Parameters.AddWithValue("@Liga", categoria.Liga);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException)
            {
                throw;
            }
        }

        public bool DeleteCategoria(int id)
        {
            try
            {
                using (var conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    const string sql = @"DELETE FROM Categoria WHERE Id = @Id";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqlException)
            {
                throw;
            }
        }

        public List<ENCategoria> ReadAll()
        {
            var lista = new List<ENCategoria>();

            try
            {
                using (var conn = new SqlConnection(_constring))
                {
                    const string sql = "SELECT Id, Liga FROM Categoria";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();

                    adapter.Fill(dt); // Conexión se abre, llena y se cierra automáticamente

                    foreach (DataRow row in dt.Rows)
                    {
                        lista.Add(new ENCategoria
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Liga = row["Liga"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer categorías: " + ex.Message);
            }

            return lista;
        }
    }
}