using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace library
{
    public class CADSubasta
    {
        private string _constring;

        public CADSubasta()
        {
            _constring = ConfigurationManager.ConnectionStrings["miconexion"].ToString();
        }

        /*
         * Marca automáticamente como finalizadas las subastas cuya fecha de fin ya ha pasado.
         * Creando un nuevo pedido sobre dicha subasta.
         * Usado en Subasta.aspx.cs al cargar la página.
         */
        public void MarcarSubastasComoFinalizadas()
        {
            using (SqlConnection conn = new SqlConnection(_constring))
            {
                conn.Open();

                // 1. Finalizar subastas vencidas (de Activa a Finalizada)
                string updateQuery = @"
                UPDATE Subasta
                SET Estado = 'Finalizada'
                WHERE Estado = 'Activa' AND Fin < GETDATE()";
                new SqlCommand(updateQuery, conn).ExecuteNonQuery();

                // 2. Obtener las subastas que acaban de finalizar y aún no han sido procesadas
                string selectFinalizadas = @"
                SELECT s.id AS SubastaId, s.idCamiseta, s.PrecioActual, c.talla, p.idUsuario
                FROM Subasta s
                JOIN Camiseta c ON s.idCamiseta = c.id
                JOIN (
                    SELECT p1.idSubasta, p1.idUsuario
                    FROM Puja p1
                    WHERE p1.FechaPuja = (
                        SELECT MAX(p2.FechaPuja)
                        FROM Puja p2
                        WHERE p2.idSubasta = p1.idSubasta
                    )
                ) p ON s.id = p.idSubasta
                WHERE s.Estado = 'Finalizada'
                AND NOT EXISTS (
                    SELECT 1
                    FROM PedidoProducto pp
                    JOIN Pedido ped ON ped.id = pp.pedidoId
                    WHERE ped.Usuario = p.idUsuario AND pp.camisetaId = s.idCamiseta
                )";

                SqlCommand cmd = new SqlCommand(selectFinalizadas, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                // Lista para procesar después
                var subastasFinalizadas = new List<(int idUsuario, int idCamiseta, string talla, decimal precio)>();

                while (reader.Read())
                {
                    subastasFinalizadas.Add((
                        Convert.ToInt32(reader["idUsuario"]),
                        Convert.ToInt32(reader["idCamiseta"]),
                        reader["talla"].ToString(),
                        Convert.ToDecimal(reader["PrecioActual"])
                    ));
                }
                reader.Close();

                // Procesar cada subasta finalizada: crear Pedido + PedidoProducto
                foreach (var (idUsuario, idCamiseta, talla, precio) in subastasFinalizadas)
                {
                    // 1. Insertar nuevo Pedido
                    string insertPedido = @"
                    INSERT INTO Pedido (precioTotal, Usuario, FechaPedido)
                    VALUES (@precioTotal, @usuario, GETDATE());
                    SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdPedido = new SqlCommand(insertPedido, conn);
                    cmdPedido.Parameters.AddWithValue("@precioTotal", precio);
                    cmdPedido.Parameters.AddWithValue("@usuario", idUsuario);

                    int idPedido = Convert.ToInt32(cmdPedido.ExecuteScalar());

                    // 2. Insertar el producto dentro del pedido
                    string insertProducto = @"
                    INSERT INTO PedidoProducto (pedidoId, camisetaId, talla, cantidad, precioUnitario)
                    VALUES (@pedidoId, @camisetaId, @talla, 1, @precio)";

                    SqlCommand cmdProducto = new SqlCommand(insertProducto, conn);
                    cmdProducto.Parameters.AddWithValue("@pedidoId", idPedido);
                    cmdProducto.Parameters.AddWithValue("@camisetaId", idCamiseta);
                    cmdProducto.Parameters.AddWithValue("@talla", talla);
                    cmdProducto.Parameters.AddWithValue("@precio", precio);

                    cmdProducto.ExecuteNonQuery();
                }
            }
        }


        /*
         * Obtiene la lista de camisetas con su ID y nombre para el desplegable.
         * Usado en Subasta.aspx.cs para poblar el dropdown.
         * Pasará a la web de Admin para crear las subastas
         */
        public List<ENSubasta_BuscarCamiseta> ObtenerCamisetas()
        {
            List<ENSubasta_BuscarCamiseta> lista = new List<ENSubasta_BuscarCamiseta>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT id, nombre, talla FROM Camiseta";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new ENSubasta_BuscarCamiseta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = $"{reader["nombre"]} ({reader["talla"]})"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener camisetas: " + ex.Message);
            }

            return lista;
        }

        /*
         * Inserta una nueva subasta con fecha de inicio actual y duración definida.
         * Usado en Subasta.aspx.cs al crear una subasta.
         * Pasará a la web de Admin para crear las subastas
         */
        public void InsertarSubasta(int idCamiseta, decimal precioInicial, int duracionDias)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    DateTime inicio = DateTime.Now;
                    DateTime fin = inicio.AddDays(duracionDias);

                    string query = @"
                        INSERT INTO Subasta (Inicio, Fin, PrecioInicial, PrecioActual, Estado, idCamiseta)
                        VALUES (@inicio, @fin, @precio, @precio, 'Activa', @idCamiseta)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@inicio", inicio);
                    cmd.Parameters.AddWithValue("@fin", fin);
                    cmd.Parameters.AddWithValue("@precio", precioInicial);
                    cmd.Parameters.AddWithValue("@idCamiseta", idCamiseta);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar subasta: " + ex.Message);
            }
        }

        /*
         * Cancela una subasta activa cambiando su estado a 'Cancelada'.
         * Usado desde Subasta.aspx cuando se pulsa el botón cancelar.
         * Pasará a la web de Admin para cancelas las subastas manualmente
         */
        public void CancelarSubasta(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "UPDATE Subasta SET Estado = 'Cancelada' WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cancelar subasta: " + ex.Message);
            }
        }

        /*
         * Recupera todas las subastas incluyendo detalles de camiseta.
         * Usado en Subasta.aspx.cs para mostrar activas y cerradas.
         */
        public List<ENSubasta> ObtenerSubastasConCamiseta()
        {
            List<ENSubasta> lista = new List<ENSubasta>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            S.id,
                            S.idCamiseta,
                            S.Inicio,
                            S.Fin,
                            S.PrecioInicial,
                            S.PrecioActual,
                            S.Estado,
                            C.nombre AS NombreCamiseta,
                            C.talla,
                            C.imagen_url AS Imagen
                        FROM Subasta S
                        JOIN Camiseta C ON S.idCamiseta = C.id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ENSubasta s = new ENSubasta
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            CamisetaId = Convert.ToInt32(reader["idCamiseta"]),
                            FechaInicio = Convert.ToDateTime(reader["Inicio"]),
                            FechaFin = Convert.ToDateTime(reader["Fin"]),
                            PrecioInicial = Convert.ToDecimal(reader["PrecioInicial"]),
                            PrecioActual = Convert.ToDecimal(reader["PrecioActual"]),
                            Estado = reader["Estado"].ToString(),
                            NombreCamiseta = reader["NombreCamiseta"].ToString(),
                            Talla = reader["talla"].ToString(),
                            Imagen = reader["Imagen"].ToString()
                        };
                        lista.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener subastas con camiseta: " + ex.Message);
            }

            return lista;
        }

        /*
         * Obtiene una subasta específica por ID (para Puja.aspx).
         */
        public ENSubasta ObtenerSubastaPorId(int id)
        {
            ENSubasta subasta = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(_constring))
                {
                    conn.Open();
                    string query = "SELECT s.*, c.nombre AS NombreCamiseta, c.talla, c.imagen_url " +
                                   "FROM Subasta s JOIN Camiseta c ON s.idCamiseta = c.id " +
                                   "WHERE s.id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            subasta = new ENSubasta
                            {
                                Id = (int)reader["id"],
                                CamisetaId = (int)reader["idCamiseta"],
                                FechaInicio = (DateTime)reader["Inicio"],
                                FechaFin = (DateTime)reader["Fin"],
                                PrecioInicial = (decimal)reader["PrecioInicial"],
                                PrecioActual = (decimal)reader["PrecioActual"],
                                Estado = reader["Estado"].ToString(),
                                NombreCamiseta = reader["NombreCamiseta"].ToString(),
                                Talla = reader["talla"].ToString(),
                                Imagen = reader["imagen_url"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener subasta por ID: " + ex.Message);
            }
            return subasta;
        }

        /*
         * Actualiza el precio actual de una subasta.
         * Usado desde Puja.aspx.cs después de insertar una nueva puja.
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
                throw new Exception("Error al actualizar precio de subasta: " + ex.Message);
            }
        }

        /*
         * Selecciona los ranking de los mayores ganadores de subastas
         * Se usa en subasta aspx para mostrar los ganadores ordenados
         */
        public List<(string Nombre, int TotalGanadas)> ObtenerRankingGanadores()
        {
            var ranking = new List<(string, int)>();
            using (SqlConnection conn = new SqlConnection(_constring))
            {
                string query = @"
                SELECT ur.nombre, COUNT(*) AS Ganadas
                FROM (
                    SELECT s.id AS SubastaId, p.idUsuario
                    FROM Subasta s
                    JOIN (
                        SELECT p1.idSubasta, p1.idUsuario
                        FROM Puja p1
                        WHERE p1.FechaPuja = (
                            SELECT MAX(p2.FechaPuja)
                            FROM Puja p2
                            WHERE p2.idSubasta = p1.idSubasta
                        )
                    ) p ON s.id = p.idSubasta
                    WHERE s.Estado = 'Finalizada'
                ) ganadores
                JOIN UsuarioRegistrado ur ON ur.id = ganadores.idUsuario
                GROUP BY ur.nombre
                ORDER BY Ganadas DESC";


                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string nombre = reader["nombre"].ToString();
                    int total = Convert.ToInt32(reader["Ganadas"]);
                    ranking.Add((nombre, total));
                }
            }
            return ranking;
        }

    }
}
