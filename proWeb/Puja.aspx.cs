using System;
using System.Web.UI;
using library;
<<<<<<< HEAD
=======
using Library;
>>>>>>> 48798645M

namespace proWeb
{
    public partial class Puja : Page
    {
        private ENSubasta subasta;

        protected void Page_Load(object sender, EventArgs e)
        {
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
                            lblPrecio.Text = subasta.PrecioActual.ToString("0.00");
                            lblTiempo.Text = ObtenerTiempoRestante(subasta.FechaFin);
<<<<<<< HEAD
=======
                            lblUltimoPujador.Text = "Última puja por: " + ENPuja.ObtenerUltimoPujador(subasta.Id);
>>>>>>> 48798645M
                            imgCamiseta.ImageUrl = subasta.Imagen;

                            ViewState["subastaId"] = subasta.Id;
                            ViewState["precioActual"] = subasta.PrecioActual;
                        }
                        else
                        {
                            MostrarError("Subasta no encontrada.");
                            btnConfirmar.Enabled = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarError("Error al cargar la subasta: " + ex.Message);
                    btnConfirmar.Enabled = false;
                }
            }
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["subastaId"] == null) return;

                int idSubasta = (int)ViewState["subastaId"];
                decimal precioActual = (decimal)ViewState["precioActual"];

                if (!decimal.TryParse(txtPuja.Text, out decimal monto))
                {
                    MostrarError("Introduce una cantidad válida.");
                    return;
                }

                if (monto <= precioActual)
                {
                    MostrarError("La puja debe ser mayor que el precio actual.");
                    return;
                }

<<<<<<< HEAD
                int idUsuario = 1;
=======
                if (Session["Usuario"] == null)
                {
                    MostrarError("Debes iniciar sesión para pujar.");
                    return;
                }

                int idUsuario = ((ENUsuarioRegistrado)Session["Usuario"]).Id;
>>>>>>> 48798645M

                ENPuja nuevaPuja = new ENPuja
                {
                    IdUsuario = idUsuario,
                    IdSubasta = idSubasta,
                    Monto = monto,
                    FechaPuja = DateTime.Now
                };

                nuevaPuja.InsertarPuja();

                ENSubasta.ActualizarPrecio(idSubasta, monto);

                Response.Redirect("Subasta.aspx");
            }
            catch (Exception ex)
            {
                MostrarError("Error al realizar la puja: " + ex.Message);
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
    }
}
