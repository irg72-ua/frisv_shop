using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Mail;
using System.Collections.Generic;

namespace Library
{
    public class EmailService
    {
        private string smtpHost = "smtp.gmail.com"; // Servidor SMTP de Gmail
        private int smtpPort = 587; // Puerto de Gmail
        private string smtpUser = "elprime402@gmail.com"; // Correo de Gmail
        private string smtpPassword = "a123456789A"; // Contraseña de Gmail

        // Método para enviar correo a todos los usuarios
        public void EnviarCorreo(List<ENEmail> destinatarios, string asunto, string mensaje)
        {
            // Crear el objeto MailMessage
            MailMessage mail = new MailMessage
            {
                From = new MailAddress(smtpUser),
                Subject = asunto,
                Body = mensaje,
                IsBodyHtml = true // Enviar el correo en formato HTML
            };

            // Añadir todos los destinatarios
            foreach (var email in destinatarios)
            {
                mail.To.Add(email.Email); 
            }

            // Configurar el servidor SMTP
            SmtpClient smtp = new SmtpClient(smtpHost)
            {
                Port = smtpPort,
                Credentials = new NetworkCredential(smtpUser, smtpPassword),
                EnableSsl = true // Usamos SSL para seguridad
            };

            try
            {
                // Enviar el correo
                smtp.Send(mail);
                Console.WriteLine("Correo enviado exitosamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
            }
        }
    }
}

