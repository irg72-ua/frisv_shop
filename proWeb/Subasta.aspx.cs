using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using library;
<<<<<<< HEAD
=======
using Library;
>>>>>>> 48798645M

namespace proWeb
{
    public partial class Subasta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["cancelar"] != null)
                {
                    int id = int.Parse(Request.QueryString["cancelar"]);
<<<<<<< HEAD
                    library.CADSubasta cadd = new library.CADSubasta();
                    cadd.CancelarSubasta(id);
=======
                    new CADSubasta().CancelarSubasta(id);
>>>>>>> 48798645M
                    Response.Redirect("Subasta.aspx");
                }

                if (!IsPostBack)
                {
                    CADSubasta cad = new CADSubasta();
<<<<<<< HEAD

=======
>>>>>>> 48798645M
                    cad.MarcarSubastasComoFinalizadas();

                    ddlCamisetas.DataSource = cad.ObtenerCamisetas();
                    ddlCamisetas.DataTextField = "Nombre";
                    ddlCamisetas.DataValueField = "Id";
                    ddlCamisetas.DataBind();

                    MostrarSubastas(cad);
<<<<<<< HEAD
=======


                    // Mostrar "Mis Pujas" SOLO en primera carga
                    if (Session["Usuario"] != null)
                    {
                        var usuario = (ENUsuarioRegistrado)Session["Usuario"];
                        int idUsuario = usuario.Id;
                        phMisPujas.Visible = true;

                        CADPuja cadPuja = new CADPuja();
                        var misPujas = cadPuja.ObtenerPujasUsuario(idUsuario);

                        foreach (var (subasta, monto, vaGanando) in misPujas)
                        {
                            string clase;
                            string estado;
                            string botonVer = "";
                            string tiempoRestante = "";

                            if (subasta.Estado == "Activa")
                            {
                                botonVer = $"<a href='Puja.aspx?id={subasta.Id}' class='btn btn-outline-primary btn-sm'>Ver subasta</a>";
                                clase = vaGanando ? "text-success" : "text-danger";
                                estado = vaGanando ? "Vas ganando" : "Otra persona va ganando";

                                TimeSpan restante = subasta.FechaFin - DateTime.Now;

                                if (restante.TotalSeconds <= 0)
                                    tiempoRestante = "Finalizada";
                                else if (restante.TotalMinutes < 1)
                                    tiempoRestante = $"{(int)restante.TotalSeconds} segundos";
                                else if (restante.TotalHours < 1)
                                    tiempoRestante = $"{(int)restante.TotalMinutes} minutos";
                                else if (restante.TotalDays < 1)
                                    tiempoRestante = $"{(int)restante.TotalHours} horas";
                                else
                                    tiempoRestante = $"{(int)restante.TotalDays} días";
                            }
                            else if (subasta.Estado == "Finalizada")
                            {
                                clase = vaGanando ? "text-success" : "text-danger";
                                estado = vaGanando ? "¡Has ganado la subasta!" : "Has perdido la subasta";
                            }
                            else
                            {
                                clase = "text-muted";
                                estado = "Subasta cancelada";
                            }

                            string card = $@"
                            <div class='col-md-4 subasta-card'>
                                <div class='card h-100'>
                                    <img src='{subasta.Imagen}' class='card-img-top'>
                                    <div class='card-body'>
                                        <h5 class='card-title'>{subasta.NombreCamiseta}</h5>
                                        <p><strong>Talla:</strong> {subasta.Talla}</p>
                                        {(subasta.Estado == "Activa" ? $"<p><i class='far fa-clock'></i> Tiempo restante: {tiempoRestante}</p>" : "")}
                                        <p><strong>Tu puja:</strong> {monto}€</p>
                                        <p><strong>Precio actual:</strong> {subasta.PrecioActual}€</p>
                                        <p class='{clase}'><strong>{estado}</strong></p>
                                        {botonVer}
                                    </div>
                                </div>
                            </div>";
                            LiteralMisPujas.Text += card;
                        }
                    }
>>>>>>> 48798645M
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error en la carga de la página: {ex.Message}');</script>");
            }
        }

<<<<<<< HEAD
=======

>>>>>>> 48798645M
        private void MostrarSubastas(CADSubasta cad)
        {
            try
            {
                var subastas = cad.ObtenerSubastasConCamiseta();
                LiteralSubastasActivas.Text = "";
                LiteralSubastasCerradas.Text = "";

                foreach (var s in subastas)
                {
                    string badgeClass = "badge-cerrada";
                    string estadoTexto = "Finalizada";

                    if (s.Estado == "Activa")
                    {
                        badgeClass = "badge-activa";
                        estadoTexto = "Activa";
                    }
                    else if (s.Estado == "Cancelada")
                    {
                        badgeClass = "badge-cancelada";
                        estadoTexto = "Cancelada";
                    }

                    string btnPujar = s.Estado == "Activa"
                        ? $"<a href='Puja.aspx?id={s.Id}' class='btn btn-primary btn-sm'>Pujar</a>"
                        : "";

                    string botonCancelar = $@"
                        <a href='Subasta.aspx?cancelar={s.Id}' 
                           class='btn btn-danger btn-sm cancelar-btn' 
                           style='display:none;'
                           onclick='return confirm(""¿Seguro que quieres cancelar esta subasta?"")'>
                           Cancelar
                        </a>";

                    TimeSpan restante = s.FechaFin - DateTime.Now;
                    string tiempoTexto;

                    if (restante.TotalSeconds <= 0)
                        tiempoTexto = "Finalizada";
                    else if (restante.TotalMinutes < 1)
                        tiempoTexto = $"{(int)restante.TotalSeconds} segundos";
                    else if (restante.TotalHours < 1)
                        tiempoTexto = $"{(int)restante.TotalMinutes} minutos";
                    else if (restante.TotalDays < 1)
                        tiempoTexto = $"{(int)restante.TotalHours} horas";
                    else
                        tiempoTexto = $"{(int)restante.TotalDays} días";

                    string card = $@"
                        <div class='col-md-4 subasta-card'>
                            <div class='card h-100'>
                                <img src='{s.Imagen}' class='card-img-top' alt='{s.NombreCamiseta}'>
                                <div class='card-body'>
                                    <span class='badge {badgeClass} text-white mb-2'>{estadoTexto}</span>
                                    <h5 class='card-title'>{s.NombreCamiseta}</h5>
                                    <p class='card-text'><strong>Talla:</strong> {s.Talla}</p>
                                    <p class='card-text precio-actual'>Precio actual: {s.PrecioActual}€</p>
                                    <p class='card-text'><i class='far fa-clock'></i> Tiempo restante: {tiempoTexto}</p>
                                    {btnPujar}
                                    {botonCancelar}
                                </div>
                            </div>
                        </div>";

                    if (s.Estado == "Activa")
                        LiteralSubastasActivas.Text += card;
                    else
                        LiteralSubastasCerradas.Text += card;
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error al mostrar subastas: {ex.Message}');</script>");
            }
        }

        protected void btnGuardarSubasta_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlCamisetas.SelectedValue))
                {
                    Response.Write("<script>alert('Debes seleccionar una camiseta.');</script>");
                    return;
                }

                int idCamiseta = int.Parse(ddlCamisetas.SelectedValue);
                decimal precio = decimal.Parse(txtPrecio.Text);
                int dias = int.Parse(txtDias.Text);

                CADSubasta cad = new CADSubasta();
                cad.InsertarSubasta(idCamiseta, precio, dias);

                Response.Redirect("Subasta.aspx");
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error al guardar la subasta: {ex.Message}');</script>");
            }
        }
    }
}
