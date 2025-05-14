using System;
using System.Collections.Generic;
using System.Web.UI;
using library;

namespace proWeb
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CADCamiseta cad = new CADCamiseta();
                List<ENCamiseta> camisetas = cad.ReadAll();
                rptProductos.DataSource = camisetas;
                rptProductos.DataBind();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CADCamiseta cad = new CADCamiseta();
            string termino = txtSearch.Text.Trim();  // Elimina espacios extra
            List<ENCamiseta> camisetas;

            if (string.IsNullOrEmpty(termino))
            {
                camisetas = cad.ReadAll(); // Mostrar todas si el término está vacío
            }
            else
            {
                camisetas = cad.ReadSimilar(termino); // Buscar por nombre o talla
            }

            rptProductos.DataSource = camisetas;
            rptProductos.DataBind();
        }

    }
}
