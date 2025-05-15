using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;

namespace proWeb
{
    public partial class AdminHome : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar si el usuario es admin
                if (Session["EsAdmin"] == null || !(bool)Session["EsAdmin"])
                {
                    Response.Redirect("~/AdminLogin.aspx");
                }

                // Mostrar estadísticas
                MostrarEstadisticas();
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
            lblEmailsToSend.Text = totalUsers.ToString(); // Asumimos que todos tienen email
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

                // Configurar el cliente SMTP (ejemplo para Gmail)
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("victonespain@gmail.com", "tucontraseña"),
                    EnableSsl = true
                };

                // Crear y enviar el email
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress("victonespain@gmail.com", "FRISV Tienda"),
                    Subject = "Mensaje importante de FRISV",
                    Body = txtEmailContent.Text,
                    IsBodyHtml = false
                };

                // Agregar destinatarios (en BCC para privacidad)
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
                    {
                        emails.Add(reader.GetString(0));
                    }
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
    }
}