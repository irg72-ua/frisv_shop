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
    public partial class AdminHome : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EsAdmin"] == null || !(bool)Session["EsAdmin"])
                {
                    Response.Redirect("~/AdminLogin.aspx");
                }

                CargarDatosIniciales();
                CargarGrafica();
                CargarPedidos();
            }

            GestionarCancelacionSubasta();
        }

        private void CargarDatosIniciales()
        {
            MostrarEstadisticas();
            CargarCamisetas();
            MostrarSubastasActivas();
        }

        private void MostrarEstadisticas()
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM UsuarioRegistrado", con);
                lblTotalUsers.Text = cmd.ExecuteScalar().ToString();
                lblEmailsToSend.Text = lblTotalUsers.Text;
            }
        }

        private void CargarCamisetas()
        {
            ddlCamisetas.DataSource = new CADSubasta().ObtenerCamisetas();
            ddlCamisetas.DataTextField = "Nombre";
            ddlCamisetas.DataValueField = "Id";
            ddlCamisetas.DataBind();
            ddlCamisetas.Items.Insert(0, new ListItem("-- Selecciona una camiseta --", ""));
        }

        private void MostrarSubastasActivas()
        {
            var subastas = new CADSubasta().ObtenerSubastasConCamiseta();
            LiteralSubastasActivas.Text = "";

            foreach (var s in subastas)
            {
                if (s.Estado == "Activa")
                {
                    LiteralSubastasActivas.Text += $@"
                    <div class='card mb-3'>
                        <div class='card-body'>
                            <h5 class='card-title'>{s.NombreCamiseta} - {s.Talla}</h5>
                            <p class='card-text'>Precio actual: {s.PrecioActual:C}</p>
                            <p class='card-text'>Finaliza: {s.FechaFin:g}</p>
                            <a href='?cancelar={s.Id}' class='btn btn-danger btn-sm' 
                               onclick='return confirm(""¿Seguro que deseas cancelar esta subasta?"")'>Cancelar</a>
                        </div>
                    </div>";
                }
            }
        }

        private void GestionarCancelacionSubasta()
        {
            if (Request.QueryString["cancelar"] != null)
            {
                int id = int.Parse(Request.QueryString["cancelar"]);
                new CADSubasta().CancelarSubasta(id);
                Response.Redirect("AdminHome.aspx");
            }
        }

        private void CargarGrafica()
        {
            DataTable dt = new CADPedido().ObtenerIngresosParaGrafica();
            string etiquetas = "";
            string valores = "";

            foreach (DataRow row in dt.Rows)
            {
                etiquetas += $"'{row["Mes"]}/{row["Año"]}',";
                valores += $"{row["Total"]},";
            }

            ViewState["ChartLabels"] = etiquetas.TrimEnd(',');
            ViewState["ChartData"] = valores.TrimEnd(',');
        }

        protected void btnSendEmails_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmailContent.Text))
            {
                MostrarMensaje("Escribe un mensaje antes de enviar.", false);
                return;
            }

            try
            {
                var emails = ObtenerEmailsClientes();
                if (emails.Count == 0)
                {
                    MostrarMensaje("No hay emails registrados.", false);
                    return;
                }

                EnviarEmails(emails);
                MostrarMensaje($"Email enviado a {emails.Count} clientes.", true);
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error: {ex.Message}", false);
            }
        }

        private List<string> ObtenerEmailsClientes()
        {
            var emails = new List<string>();
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT email FROM UsuarioRegistrado WHERE email IS NOT NULL", con);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        emails.Add(reader.GetString(0));
                    }
                }
            }
            return emails;
        }

        private void EnviarEmails(List<string> emails)
        {
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential("victonespain@gmail.com", "lnsl sixr bcro yxxz"); // contraseña de aplicación
                smtp.EnableSsl = true;

                var mail = new MailMessage
                {
                    From = new MailAddress("victonespain@gmail.com", "Tienda"),
                    Subject = "Comunicado importante",
                    Body = txtEmailContent.Text,
                    IsBodyHtml = false
                };

                foreach (var email in emails)
                {
                    if (IsValidEmail(email))
                    {
                        mail.Bcc.Add(email);
                    }
                }

                try
                {
                    smtp.Send(mail);
                }
                catch (SmtpException ex)
                {
                    throw new Exception($"Error SMTP: {ex.StatusCode} - {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error general al enviar emails: {ex.Message}");
                }
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }


        protected void btnGuardarSubasta_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCamposSubasta();

                int idCamiseta = int.Parse(ddlCamisetas.SelectedValue);
                decimal precioInicial = decimal.Parse(txtPrecio.Text);
                int diasDuracion = int.Parse(txtDias.Text);

                new CADSubasta().InsertarSubasta(idCamiseta, precioInicial, diasDuracion);
                Response.Redirect("AdminHome.aspx");
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, false);
            }
        }

        private void ValidarCamposSubasta()
        {
            if (string.IsNullOrEmpty(ddlCamisetas.SelectedValue))
                throw new Exception("Selecciona una camiseta");

            if (!decimal.TryParse(txtPrecio.Text, out _))
                throw new Exception("Precio inválido");

            if (!int.TryParse(txtDias.Text, out _))
                throw new Exception("Días inválidos");
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            pnlStatus.Visible = true;
            lblStatus.Text = mensaje;
            pnlStatus.CssClass = exito ? "alert alert-success" : "alert alert-danger";
        }

        private void CargarPedidos()
        {
            CADPedido cadPedido = new CADPedido();
            gvPedidos.DataSource = cadPedido.ObtenerTodosLosPedidosNoCompletados();
            gvPedidos.DataBind();
        }

        protected void btnDetalles_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string pedidoId = btn.CommandArgument;
            Response.Redirect("DetallesPedido.aspx?pedidoId=" + pedidoId);
        }
    }
}