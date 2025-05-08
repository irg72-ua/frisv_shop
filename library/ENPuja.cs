// ENPuja.cs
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

        public void LeerPuja(int idPuja)
        {
            CADPuja cad = new CADPuja();
            ENPuja puja = cad.ObtenerPuja(idPuja);

            if (puja != null)
            {
                Id = puja.Id;
                IdUsuario = puja.IdUsuario;
                IdSubasta = puja.IdSubasta;
                Monto = puja.Monto;
                FechaPuja = puja.FechaPuja;
            }
        }

        public void InsertarPuja()
        {
            CADPuja cad = new CADPuja();
            cad.InsertarPuja(this);
        }

        public void ActualizarPuja()
        {
            CADPuja cad = new CADPuja();
            cad.ActualizarPuja(this);
        }

        public void EliminarPuja()
        {
            CADPuja cad = new CADPuja();
            cad.EliminarPuja(this.Id);
        }

        public static void ActualizarPrecio(int idSubasta, decimal nuevoPrecio)
        {
            CADSubasta cad = new CADSubasta();
            cad.ActualizarPrecioSubasta(idSubasta, nuevoPrecio);
        }


        public static ENSubasta ObtenerPorId(int id)
        {
            CADSubasta cad = new CADSubasta();
            return cad.ObtenerSubastaPorId(id);
        }

    }
}
