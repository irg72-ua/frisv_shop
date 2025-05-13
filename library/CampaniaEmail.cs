using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class CampaniaEmail
    {
        public void EnviarCampania()
        {
            // Obtener la lista de correos electrónicos
            CADEmail cadEmail = new CADEmail();
            List<ENEmail> listaCorreos = cadEmail.ObtenerCorreos(); // Llamamos a la clase CADEmail

            // Crear el asunto y el mensaje del correo
            string asunto = "OBTEN UN 10% DE DESCUENTO EN TU PRÓXIMA COMPRA!";
            string mensaje = "<h1>Bienvenido a nuestra tienda</h1><p>Disfruta de un 10% de descuento en tu próxima compra.</p>";

            // Enviar el correo a todos los usuarios
            EmailService emailService = new EmailService();
            emailService.EnviarCorreo(listaCorreos, asunto, mensaje);
        }
    }
}

