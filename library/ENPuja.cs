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

        public ENPuja() { }

        public ENPuja(int id, int idUsuario, int idSubasta, decimal monto, DateTime fechaPuja)
        {
            Id = id;
            IdUsuario = idUsuario;
            IdSubasta = idSubasta;
            Monto = monto;
            FechaPuja = fechaPuja;
        }

        public void InsertarPuja()
        {
            CADPuja cad = new CADPuja();
            cad.InsertarPuja(this);
        }

        public static void ActualizarPrecio(int idSubasta, decimal nuevoPrecio)
        {
            CADPuja cad = new CADPuja();
            cad.ActualizarPrecioSubasta(idSubasta, nuevoPrecio);
        }

        public static string ObtenerUltimoPujador(int idSubasta)
        {
            CADPuja cad = new CADPuja();
            return cad.ObtenerNombreUltimoPujador(idSubasta);
        }

    }
}
