using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using library;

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

                MostrarEstadisticas();

                CADSubasta cad = new CADSubasta();
                cad.MarcarSubastasComoFinalizadas();

                ddlCamisetas.DataSource = cad.ObtenerCamisetas();
                ddlCamisetas.DataTextField = "Nombre";
                ddlCamisetas.DataValueField = "Id";
                ddlCamisetas.DataBind();

                MostrarSubastas(cad);
            }

            if (Request.QueryString["cancelar"] != null)
            {
                int id = int.Parse(Request.QueryString["cancelar"]);
                new CADSubasta().CancelarSubasta(id);
                Response.Redirect("AdminHome.aspx");
            }
        }

        protected void btnSendEmails_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmailContent.Text))
            {
                MostrarMensaje("Por favor, escribe un mensaje antes de enviar.", false);
                return;
            }

            try
            {
                List<string> emails = ObtenerEmailsClientes();
                if (emails.Count == 0)
                {
                    MostrarMensaje("No hay direcciones de email registradas.", false);
                    return;
                }

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("victonespain@gmail.com", "tucontraseña"),
                    EnableSsl = true
                };

                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress("victonespain@gmail.com", "FRISV Tienda"),
                    Subject = "Mensaje importante de FRISV",
                    Body = txtEmailContent.Text,
                    IsBodyHtml = false
                };

                foreach (string email in emails)
                {
                    mailMessage.Bcc.Add(email);
                }

                smtpClient.Send(mailMessage);
                MostrarMensaje($"Mensaje enviado correctamente a {emails.Count} clientes.", true);
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al enviar emails: {ex.Message}", false);
            }
        }

        private void MostrarEstadisticas()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;
            int totalUsers = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM UsuarioRegistrado";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                totalUsers = Convert.ToInt32(cmd.ExecuteScalar());
            }

            lblTotalUsers.Text = totalUsers.ToString();
            lblEmailsToSend.Text = totalUsers.ToString();
        }

        private List<string> ObtenerEmailsClientes()
        {
            List<string> emails = new List<string>();
            string connectionString = ConfigurationManager.ConnectionStrings["miconexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT email FROM UsuarioRegistrado WHERE email IS NOT NULL";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                        emails.Add(reader.GetString(0));
                }
            }

            return emails;
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            pnlStatus.Visible = true;
            lblStatus.Text = mensaje;
            pnlStatus.CssClass = exito ? "status-message success" : "status-message error";
        }

        protected void btnGuardarSubasta_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlCamisetas.SelectedValue))
                {
                    MostrarMensaje("Debes seleccionar una camiseta.", false);
                    return;
                }

                int idCamiseta = int.Parse(ddlCamisetas.SelectedValue);
                decimal precio = decimal.Parse(txtPrecio.Text);
                int dias = int.Parse(txtDias.Text);

                new CADSubasta().InsertarSubasta(idCamiseta, precio, dias);
                Response.Redirect("AdminHome.aspx");
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al guardar la subasta: {ex.Message}", false);
            }
        }

        private void MostrarSubastas(CADSubasta cad)
        {
            var subastas = cad.ObtenerSubastasConCamiseta();
            LiteralSubastasActivas.Text = "";

            foreach (var s in subastas)
            {
                if (s.Estado != "Activa") continue;

                string card = $@"
                <div class='card mb-3 p-3'>
                    <h5>{s.NombreCamiseta} - {s.Talla}</h5>
                    <p><strong>Precio actual:</strong> {(int)s.PrecioActual}€</p>
                    <p><strong>Fecha fin:</strong> {s.FechaFin}</p>
                    <a href='AdminHome.aspx?cancelar={s.Id}' class='btn btn-danger btn-sm' onclick='return confirm(""¿Seguro que deseas cancelar esta subasta?"")'>Cancelar</a>
                </div>";

                LiteralSubastasActivas.Text += card;
            }
        }
    }
}
