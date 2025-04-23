using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Library;

namespace library
{
    public class CADSubasta
    {
        private string _constring;

        public CADSubasta()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        public List<ENSubasta> ObtenerSubastas(string filtro)
        {
            List<ENSubasta> lista = new List<ENSubasta>();
            string orden = "";

            switch (filtro)
            {
                case "precio":
                    orden = "ORDER BY precioActual DESC";
                    break;
                case "estado":
                    orden = "ORDER BY estado";
                    break;
                case "tiempo":
                    orden = "ORDER BY fechaFin ASC";
                    break;
                default:
                    orden = "ORDER BY fechaFin ASC";
                    break;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = $"SELECT * FROM Subasta {orden}";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENSubasta s = new ENSubasta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            CamisetaId = Convert.ToInt32(reader["camisetaId"]),
                            FechaInicio = Convert.ToDateTime(reader["fechaInicio"]),
                            FechaFin = Convert.ToDateTime(reader["fechaFin"]),
                            PrecioInicial = Convert.ToDecimal(reader["precioInicial"]),
                            PrecioActual = Convert.ToDecimal(reader["precioActual"]),
                            Estado = reader["estado"].ToString()
                        };
                        lista.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener subastas: " + ex.Message);
            }

            return lista;
        }
    }
}
