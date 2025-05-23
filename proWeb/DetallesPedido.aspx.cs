using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using library;
using System.Web.UI.WebControls;

namespace proWeb
{
    public partial class DetallesPedido : Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario es administrador
            if (Session["EsAdmin"] == null || !(bool)Session["EsAdmin"])
            {
                Response.Redirect("~/AdminLogin.aspx");
                return; // Para evitar que se ejecute el resto del código
            }

            if (!IsPostBack)
            {
                string pedidoId = Request.QueryString["pedidoId"];
                if (!string.IsNullOrEmpty(pedidoId))
                {
                    lblPedidoId.Text = "Pedido #" + pedidoId;
                    CargarDetallePedido(pedidoId);
                }
                else
                {
                    lblPedidoId.Text = "Pedido no especificado";
                    lblTotalPedido.Text = "0,00 €";
                }
            }
        }
        private void CargarDetallePedido(string pedidoId)
        {
            CADPedido cadPedido = new CADPedido();

            DataTable dtDetalle = cadPedido.ObtenerDetallePedido(Convert.ToInt32(pedidoId));
            gridDetallePedido.DataSource = dtDetalle;
            gridDetallePedido.DataBind();

            decimal total = cadPedido.ObtenerTotalPedido(pedidoId);
            lblTotalPedido.Text = total.ToString("C");
        }

        protected void btnCompletar_Click(object sender, EventArgs e)
        {
            string pedidoId = Request.QueryString["pedidoId"];

            if (!string.IsNullOrEmpty(pedidoId))
            {
                CADPedido cadPedido = new CADPedido();
                bool completado = cadPedido.MarcarPedidoComoCompletado(pedidoId);

                if (completado)
                {
                    // Redirigir a la página principal de administrador
                    Response.Redirect("~/AdminHome.aspx");
                }
            }
        }

    }
}