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
            // Lógica del botón buscar
        }
    }
}
