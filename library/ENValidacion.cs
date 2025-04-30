using System;

namespace library
{
    public class ENValidacion
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string CodigoValidacion { get; set; }
        public bool Validado { get; set; }
        public DateTime FechaEnvio { get; set; }

        public ENValidacion() { }

        public ENValidacion(int id, int idUsuario, string codigoValidacion, bool validado, DateTime fechaEnvio)
        {
            Id = id;
            IdUsuario = idUsuario;
            CodigoValidacion = codigoValidacion;
            Validado = validado;
            FechaEnvio = fechaEnvio;
        }

        public void LeerValidacion(int idUsuario)
        {
            CADValidacion cad = new CADValidacion();
            ENValidacion validacion = cad.ObtenerValidacionPorUsuario(idUsuario);

            if (validacion != null)
            {
                Id = validacion.Id;
                IdUsuario = validacion.IdUsuario;
                CodigoValidacion = validacion.CodigoValidacion;
                Validado = validacion.Validado;
                FechaEnvio = validacion.FechaEnvio;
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
            cad.EliminarValidacion(this.Id);
        }
    }
}