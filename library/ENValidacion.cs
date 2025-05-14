using System;

namespace library
{
    public class ENValidacion
    {
        private int _id;
        private int _idUsuario;
        private string _codigoValidacion;
        private bool _validado;
        private DateTime _fechaEnvio;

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

        public string CodigoValidacion
        {
            get => _codigoValidacion;
            set => _codigoValidacion = value;
        }

        public bool Validado
        {
            get => _validado;
            set => _validado = value;
        }

        public DateTime FechaEnvio
        {
            get => _fechaEnvio;
            set => _fechaEnvio = value;
        }

        public ENValidacion() { }

        public ENValidacion(int id, int idUsuario, string codigoValidacion, bool validado, DateTime fechaEnvio)
        {
            _id = id;
            _idUsuario = idUsuario;
            _codigoValidacion = codigoValidacion;
            _validado = validado;
            _fechaEnvio = fechaEnvio;
        }

        public void LeerValidacion(int idUsuario)
        {
            CADValidacion cad = new CADValidacion();
            ENValidacion validacion = cad.ObtenerValidacionPorUsuario(idUsuario);

            if (validacion != null)
            {
                _id = validacion.Id;
                _idUsuario = validacion.IdUsuario;
                _codigoValidacion = validacion.CodigoValidacion;
                _validado = validacion.Validado;
                _fechaEnvio = validacion.FechaEnvio;
            }
        }

        public void InsertarValidacion()
        {
            CADValidacion cad = new CADValidacion();
            cad.InsertarValidacion(this);
        }

        public void ActualizarValidacion()
        {
            CADValidacion cad = new CADValidacion();
            cad.ActualizarValidacion(this);
        }

        public void EliminarValidacion()
        {
            CADValidacion cad = new CADValidacion();
            cad.EliminarValidacion(this._id);
        }
    }
}
