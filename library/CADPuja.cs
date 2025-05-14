using System;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADPuja
    {
        private string _constring;

        public CADPuja()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        /*
         * Inserta una nueva puja en la base de datos.
         * Usado en Puja.aspx.cs al confirmar una puja válida.
         */
        public void InsertarPuja(ENPuja puja)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = @"INSERT INTO Puja 
                                   (idSubasta, idUsuario, monto, fechaPuja)
                                   VALUES (@idSubasta, @idUsuario, @monto, @fechaPuja)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSubasta", puja.IdSubasta);
                    cmd.Parameters.AddWithValue("@idUsuario", puja.IdUsuario);
                    cmd.Parameters.AddWithValue("@monto", puja.Monto);
                    cmd.Parameters.AddWithValue("@fechaPuja", puja.FechaPuja);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar puja: " + ex.Message);
            }
        }

        /*
         * Actualiza el precio actual de una subasta.
         * Llamado tras insertar una puja nueva (Puja.aspx.cs).
         */
        public void ActualizarPrecioSubasta(int idSubasta, decimal nuevoPrecio)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "UPDATE Subasta SET PrecioActual = @precio WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@precio", nuevoPrecio);
                    cmd.Parameters.AddWithValue("@id", idSubasta);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar precio de subasta desde CADPuja: " + ex.Message);
            }
        }
    }
}
