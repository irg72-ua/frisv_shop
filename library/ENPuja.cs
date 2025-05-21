using System;

namespace library
{
    public class ENPuja
    {
        private int id;
        private int idUsuario;
        private int idSubasta;
        private decimal monto;
        private DateTime fechaPuja;

        public int Id { get => id; set => id = value; }
        public int IdUsuario { get => idUsuario; set => idUsuario = value; }
        public int IdSubasta { get => idSubasta; set => idSubasta = value; }
        public decimal Monto { get => monto; set => monto = value; }
        public DateTime FechaPuja { get => fechaPuja; set => fechaPuja = value; }

        /*
         * Constructor por defecto.
         */
        public ENPuja() { }

        /*
         * Constructor con parámetros para inicializar una puja completa.
         */
        public ENPuja(int id, int idUsuario, int idSubasta, decimal monto, DateTime fechaPuja)
        {
            Id = id;
            IdUsuario = idUsuario;
            IdSubasta = idSubasta;
            Monto = monto;
            FechaPuja = fechaPuja;
        }

        /*
         * Inserta esta instancia de puja en la base de datos.
         * Llama al método de CADPuja que realiza el INSERT.
         */
        public void InsertarPuja()
        {
            CADPuja cad = new CADPuja();
            cad.InsertarPuja(this);
        }

        /*
         * Método estático para actualizar el precio de una subasta tras una puja.
         * Llama directamente al método en CADPuja.
         */
        public static void ActualizarPrecio(int idSubasta, decimal nuevoPrecio)
        {
            CADPuja cad = new CADPuja();
            cad.ActualizarPrecioSubasta(idSubasta, nuevoPrecio);
        }

        /*
         * Devuelve el nombre del último usuario que ha pujado en una subasta.
         * Es útil para mostrarlo visualmente en la interfaz de puja.
         */
        public static string ObtenerUltimoPujador(int idSubasta)
        {
            CADPuja cad = new CADPuja();
            return cad.ObtenerNombreUltimoPujador(idSubasta);
        }

    }
}
