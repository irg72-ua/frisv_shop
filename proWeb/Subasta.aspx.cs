using System;
using library;

namespace proWeb
{
    public partial class Subasta : System.Web.UI.Page
    {
        /*
        * Al cargar la página por primera vez:
        * - Se determina si el usuario está logueado.
        * - Se actualizan las subastas caducadas.
        * - Se muestran las subastas activas.
        * - Se genera el ranking de ganadores.
        * - Si hay sesión, se muestran las pujas del usuario.
        */
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    bool logueado = Session["Usuario"] != null;

                    // Mostrar u ocultar los elementos del menú según login
                    liMisPujas.Visible = logueado;
                    liIniciarSesion.Visible = !logueado;

                    // Mostrar por defecto la pestaña de subastas activas
                    MostrarSolo("activas");

                    var cad = new CADSubasta();
                    cad.MarcarSubastasComoFinalizadas();
                    MostrarSubastas(cad);
                    LiteralRanking.Text = GenerarRankingGanadores();

                    // Mostrar Mis Pujas si está logueado
                    if (logueado)
                    {
                        phMisPujas.Visible = true;
                        var usuario = (ENUsuarioRegistrado)Session["Usuario"];
                        int idUsuario = usuario.Id;

                        var cadPuja = new CADPuja();
                        var misPujas = cadPuja.ObtenerPujasUsuario(idUsuario);

                        foreach (var (subasta, monto, vaGanando) in misPujas)
                        {
                            string clase, estado, botonVer = "", tiempoRestante = "";

                            if (subasta.Estado == "Activa")
                            {
                                botonVer = $"<a href='Puja.aspx?id={subasta.Id}' class='btn btn-outline-primary btn-sm'>Ver subasta</a>";
                                clase = vaGanando ? "text-success" : "text-danger";
                                estado = vaGanando ? "Vas ganando" : "Otra persona va ganando";

                                TimeSpan restante = subasta.FechaFin - DateTime.Now;
                                tiempoRestante =
                                    restante.TotalSeconds <= 0 ? "Finalizada" :
                                    restante.TotalMinutes < 1 ? $"{(int)restante.TotalSeconds} segundos" :
                                    restante.TotalHours < 1 ? $"{(int)restante.TotalMinutes} minutos" :
                                    restante.TotalDays < 1 ? $"{(int)restante.TotalHours} horas" :
                                    $"{(int)restante.TotalDays} días";
                            }
                            else
                            {
                                clase = subasta.Estado == "Finalizada"
                                    ? (vaGanando ? "text-success" : "text-danger")
                                    : "text-muted";
                                estado = subasta.Estado == "Finalizada"
                                    ? (vaGanando ? "¡Has ganado la subasta!" : "Has perdido la subasta")
                                    : "Subasta cancelada";
                            }

                            string card = $@"
                            <div class='col-md-4 subasta-card'>
                                <div class='card h-100'>
                                    <img src='{subasta.Imagen}' class='card-img-top'>
                                    <div class='card-body'>
                                        <h5 class='card-title'>{subasta.NombreCamiseta}</h5>
                                        <p><strong>Talla:</strong> {subasta.Talla}</p>
                                        {(subasta.Estado == "Activa" ? $"<p><i class='far fa-clock'></i> Tiempo restante: {tiempoRestante}</p>" : "")}
                                        <p><strong>Tu puja:</strong> {(int)monto}€</p>
                                        <p><strong>Precio actual:</strong> {(int)subasta.PrecioActual}€</p>
                                        <p class='{clase}'><strong>{estado}</strong></p>
                                        {botonVer}
                                    </div>
                                </div>
                            </div>";
                            LiteralMisPujas.Text += card;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('Error en la carga de la página: {ex.Message}');</script>");
            }
        }

        /*
         * Carga todas las subastas de la base de datos (activas y cerradas)
         * y genera sus tarjetas HTML para mostrar en la interfaz.
         */
        private void MostrarSubastas(CADSubasta cad)
        {
            try
            {
                var subastas = cad.ObtenerSubastasConCamiseta();
                LiteralSubastasActivas.Text = "";
                LiteralSubastasCerradas.Text = "";

                foreach (var s in subastas)
                {
                    string badgeClass = s.Estado == "Activa" ? "badge-activa" :
                                        s.Estado == "Cancelada" ? "badge-cancelada" :
                                        "badge-cerrada";
                    string estadoTexto = s.Estado;

                    string btnPujar = s.Estado == "Activa"
                        ? $"<a href='Puja.aspx?id={s.Id}' class='btn btn-primary btn-sm'>Pujar</a>"
                        : "";

                    TimeSpan restante = s.FechaFin - DateTime.Now;
                    string tiempoTexto =
                        restante.TotalSeconds <= 0 ? "Finalizada" :
                        restante.TotalMinutes < 1 ? $"{(int)restante.TotalSeconds} segundos" :
                        restante.TotalHours < 1 ? $"{(int)restante.TotalMinutes} minutos" :
                        restante.TotalDays < 1 ? $"{(int)restante.TotalHours} horas" :
                        $"{(int)restante.TotalDays} días";

                    string card = $@"
                        <div class='col-md-4 subasta-card'>
                            <div class='card h-100'>
                                <img src='{s.Imagen}' class='card-img-top' alt='{s.NombreCamiseta}'>
                                <div class='card-body'>
                                    <span class='badge {badgeClass} text-white mb-2'>{estadoTexto}</span>
                                    <h5 class='card-title'>{s.NombreCamiseta}</h5>
                                    <p class='card-text'><strong>Talla:</strong> {s.Talla}</p>
                                    <p class='card-text precio-actual'>Precio actual: {(int)s.PrecioActual}€</p>
                                    <p class='card-text'>
                                        <i class='far fa-clock'></i>
                                        Tiempo restante: <span class='tiempo-restante'>{tiempoTexto}</span>
                                    </p>
                                    {btnPujar}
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

        /*
         * Oculta todas las secciones (activas, cerradas, mis pujas)
         * y muestra solo la sección que se indica por parámetro.
         */
        private void MostrarSolo(string visibleId)
        {
            activas.Attributes["style"] = "display:none";
            mispujas.Attributes["style"] = "display:none";
            cerradas.Attributes["style"] = "display:none";

            btnTabActivas.CssClass = "nav-link text-dark";
            btnTabMisPujas.CssClass = "nav-link text-dark";
            btnTabCerradas.CssClass = "nav-link text-dark";

            switch (visibleId)
            {
                case "activas":
                    activas.Attributes["style"] = "display:block";
                    btnTabActivas.CssClass += " active";
                    break;
                case "mispujas":
                    mispujas.Attributes["style"] = "display:block";
                    btnTabMisPujas.CssClass += " active";
                    break;
                case "cerradas":
                    cerradas.Attributes["style"] = "display:block";
                    btnTabCerradas.CssClass += " active";
                    break;
            }
        }

        /* Muestra la pestaña de subastas activas */
        protected void btnTabActivas_Click(object sender, EventArgs e)
        {
            MostrarSolo("activas");
        }

        /* Muestra la pestaña de mis pujas */
        protected void btnTabMisPujas_Click(object sender, EventArgs e)
        {
            MostrarSolo("mispujas");
        }

        /* Muestra la pestaña de subastas cerradas */
        protected void btnTabCerradas_Click(object sender, EventArgs e)
        {
            MostrarSolo("cerradas");
        }

        /*
        * Genera una lista con los usuarios que más subastas han ganado,
        * junto con el número de victorias. Se muestra en el lateral derecho.
        */
        private string GenerarRankingGanadores()
        {
            var cad = new CADSubasta();
            var lista = cad.ObtenerRankingGanadores();

            string html = "<h5 class='mt-4'>🏆 Usuarios con más camisetas ganadas</h5>";
            html += "<ul class='list-group'>";

            foreach (var (nombre, ganadas) in lista)
            {
                html += $"<li class='list-group-item d-flex justify-content-between align-items-center'>{nombre}<span class='badge bg-success rounded-pill'>{ganadas}</span></li>";
            }

            html += "</ul>";
            return html;
        }
    }
}
