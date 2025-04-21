using System;
using System.Collections.Generic;
using library; // Asegúrate que esté bien el namespace

namespace proWeb
{
    public partial class Subasta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarSubastas("tiempo");
            }
        }

        protected void ddlFiltros_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filtro = ddlFiltros.SelectedValue;
            CargarSubastas(filtro);
        }

        private void CargarSubastas(string filtro)
        {
            List<ENSubasta> subastas = ENSubasta.ObtenerSubastasFiltradas(filtro);
            rptSubastas.DataSource = subastas;
            rptSubastas.DataBind();
        }
    }
}
