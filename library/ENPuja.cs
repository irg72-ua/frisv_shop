using System;

namespace library
{
    public class ENPuja
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdSubasta { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPuja { get; set; }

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
