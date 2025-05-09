using System;

namespace library
{
    public class ENPuja
    {
        private int _id;
        private int _idUsuario;
        private int _idSubasta;
        private decimal _monto;
        private DateTime _fechaPuja;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public int IdUsuario
        {
            get => _idUsuario;
            set => _idUsuario = value;
        }

        public int IdSubasta
        {
            get => _idSubasta;
            set => _idSubasta = value;
        }

        public decimal Monto
        {
            get => _monto;
            set => _monto = value;
        }

        public DateTime FechaPuja
        {
            get => _fechaPuja;
            set => _fechaPuja = value;
        }

        public ENPuja() { }

        public ENPuja(int id, int idUsuario, int idSubasta, decimal monto, DateTime fechaPuja)
        {
            _id = id;
            _idUsuario = idUsuario;
            _idSubasta = idSubasta;
            _monto = monto;
            _fechaPuja = fechaPuja;
        }

        public void LeerPuja(int idPuja)
        {
            CADPuja cad = new CADPuja();
            ENPuja puja = cad.ObtenerPuja(idPuja);

            if (puja != null)
            {
                _id = puja.Id;
                _idUsuario = puja.IdUsuario;
                _idSubasta = puja.IdSubasta;
                _monto = puja.Monto;
                _fechaPuja = puja.FechaPuja;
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
            cad.EliminarPuja(this._id);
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
