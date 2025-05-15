using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using library;

namespace proWeb
{
    public partial class Default : Page
    {
        private readonly CADCategoria cadCat = new CADCategoria();
        private readonly CADCamiseta cadCam = new CADCamiseta();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Poblamos el dropdown con ligas
                ddlCategory.AppendDataBoundItems = true;
                ddlCategory.Items.Add(new ListItem("Todas las ligas", ""));
                ddlCategory.DataSource = cadCat.ReadAll();
                ddlCategory.DataTextField = "Liga";
                ddlCategory.DataValueField = "Id";
                ddlCategory.DataBind();

                // Mostramos todas las camisetas al cargar
                BindProductos(cadCam.ReadAll());
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Leemos término de búsqueda y categoría seleccionada
            string termino = txtSearch.Text.Trim();
            int? ligaId = null;
            if (int.TryParse(ddlCategory.SelectedValue, out int selectedId))
            {
                ligaId = selectedId;
            }

            // Partimos de todas las camisetas
            List<ENCamiseta> lista = cadCam.ReadAll();

            // Filtrar por texto si se ha introducido
            if (!string.IsNullOrWhiteSpace(termino))
            {
                lista = cadCam.ReadSimilar(termino);
            }

            // Filtrar por liga (categoría) si se ha seleccionado
            if (ligaId.HasValue)
            {
                lista = lista
                    .Where(c => c.Categoria == ligaId.Value)
                    .ToList();
            }

            // Enlazamos al repeater
            BindProductos(lista);
        }

        /// <summary>
        /// Método auxiliar para enlazar lista de camisetas al repeater
        /// </summary>
        private void BindProductos(List<ENCamiseta> productos)
        {
            rptProductos.DataSource = productos;
            rptProductos.DataBind();
        }
    }
}
