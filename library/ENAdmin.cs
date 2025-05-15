using System;

namespace library
{
    public class ENAdmin
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Contrasenya { get; set; }
        public DateTime FechaRegistro { get; set; }

        public ENAdmin()
        {
            FechaRegistro = DateTime.Now;
        }
    }
}
