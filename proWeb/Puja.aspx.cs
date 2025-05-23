using System;
using System.Web.UI;
using library;
using System.Web.Services;
using System.Web;

namespace proWeb
{
    public partial class Puja : Page
    {
        private ENSubasta subasta;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Usuario"] == null)
            {
                Response.Redirect("Sesion.aspx");
                return;
            }

            /*
             * En la primera carga de página, se obtiene el ID de subasta.
             * Con ese ID se recupera la subasta y se rellenan los datos visuales.
             */

            if (!IsPostBack)
            {
                try
                {
                    if (Request.QueryString["id"] != null)
                    {
                        int id = int.Parse(Request.QueryString["id"]);
                        subasta = ENSubasta.ObtenerPorId(id);

                        if (subasta != null)
                        {
                            lblNombre.Text = subasta.NombreCamiseta;
                            lblTalla.Text = subasta.Talla;
                            lblPrecio.Text = subasta.PrecioActual.ToString("0");
                            lblTiempo.Text = ObtenerTiempoRestante(subasta.FechaFin);
                            lblUltimoPujador.Text = "Última puja por: " + ENPuja.ObtenerUltimoPujador(subasta.Id);
                            imgCamiseta.ImageUrl = subasta.Imagen;

                            ViewState["subastaId"] = subasta.Id;
                            Session["SubastaID"] = subasta.Id;
                            ViewState["precioActual"] = subasta.PrecioActual;
                        }
                        else
                        {
                            MostrarError("Subasta no encontrada.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarError("Error al cargar la subasta: " + ex.Message);
                }
            }
        }

        /*
         * Calcula el tiempo restante hasta que finaliza la subasta.
         * Devuelve un string según si faltan segundos, minutos, horas o días.
         */
        private string ObtenerTiempoRestante(DateTime fechaFin)
        {
            TimeSpan restante = fechaFin - DateTime.Now;
            if (restante.TotalSeconds <= 0) return "Finalizada";
            else if (restante.TotalMinutes < 1) return $"{(int)restante.TotalSeconds} segundos";
            else if (restante.TotalHours < 1) return $"{(int)restante.TotalMinutes} minutos";
            else if (restante.TotalDays < 1) return $"{(int)restante.TotalHours} horas";
            else return $"{(int)restante.TotalDays} días";
        }

        /*
         * Muestra un mensaje de error en el label visible de la interfaz.
         */
        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        /*
         * Método estático que se llama mediante AJAX para procesar una nueva puja.
         * - Valida si hay sesión
         * - Verifica que el monto sea válido y mayor al precio actual
         * - Inserta la nueva puja en la base de datos
         * - Actualiza el precio actual de la subasta (sin actualizar toda la página)
         * Devuelve: "OK", "ERROR: mensaje", o "REDIRECT" si no hay sesión.
         */
        [WebMethod(EnableSession = true)]
        public static string EnviarPuja(string montoTexto)
        {
            try
            {
                if (HttpContext.Current.Session["Usuario"] == null)
                    return "REDIRECT";

                if (!int.TryParse(montoTexto, out int montoInt))
                    return "ERROR: Introduce una cantidad válida (Debe ser un entero).";

                decimal monto = montoInt;

                int idUsuario = ((ENUsuarioRegistrado)HttpContext.Current.Session["Usuario"]).Id;

                if (HttpContext.Current.Session["SubastaID"] == null)
                    return "ERROR: Subasta no encontrada.";

                int idSubasta = (int)HttpContext.Current.Session["SubastaID"];
                decimal precioActual = ENSubasta.ObtenerPorId(idSubasta).PrecioActual;

                if (monto <= precioActual)
                    return "ERROR: La puja debe ser mayor que el precio actual.";

                ENPuja nuevaPuja = new ENPuja
                {
                    IdUsuario = idUsuario,
                    IdSubasta = idSubasta,
                    Monto = monto,
                    FechaPuja = DateTime.Now
                };

                nuevaPuja.InsertarPuja();
                ENSubasta.ActualizarPrecio(idSubasta, monto);

                return "OK";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}