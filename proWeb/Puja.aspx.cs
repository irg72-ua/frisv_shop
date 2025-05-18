using System;
using System.Web.UI;
using library;
using Library;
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


        private string ObtenerTiempoRestante(DateTime fechaFin)
        {
            TimeSpan restante = fechaFin - DateTime.Now;
            if (restante.TotalSeconds <= 0) return "Finalizada";
            else if (restante.TotalMinutes < 1) return $"{(int)restante.TotalSeconds} segundos";
            else if (restante.TotalHours < 1) return $"{(int)restante.TotalMinutes} minutos";
            else if (restante.TotalDays < 1) return $"{(int)restante.TotalHours} horas";
            else return $"{(int)restante.TotalDays} días";
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        [WebMethod(EnableSession = true)]
        public static string EnviarPuja(string montoTexto)
        {
            try
            {
                if (HttpContext.Current.Session["Usuario"] == null)
                    return "REDIRECT";

                if (!decimal.TryParse(montoTexto, out decimal monto))
                    return "ERROR: Introduce una cantidad válida.";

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