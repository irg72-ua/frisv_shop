using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    class ENEnvio
    {
        private int idEnvio;
        private string nombreEnvio;
        private string direccionEnvio;
        private string ciudadEnvio;
        private string paisEnvio;
        private DateTime fechaEnvio;

        public int IdEnvio
        {
            get { return idEnvio; }
            set { idEnvio = value; }
        }
        public string NombreEnvio
        {
            get { return nombreEnvio; }
            set { nombreEnvio = value; }
        }
        public string DireccionEnvio
        {
            get { return direccionEnvio; }
            set { direccionEnvio = value; }
        }
        public string CiudadEnvio
        {
            get { return ciudadEnvio; }
            set { ciudadEnvio = value; }
        }
        public string PaisEnvio
        {
            get { return paisEnvio; }
            set { paisEnvio = value; }
        }
        public DateTime FechaEnvio
        {
            get { return fechaEnvio; }
            set { fechaEnvio = value; }
        }

        /*
         * Crear envio
         */
        public bool Create()
        {
            return new CADEnvio().CreateEnvio(this);
        }
        /*
         * Actualizar envio
         */
        public bool Update()
        {
            return new CADEnvio().UpdateEnvio(this);
        }
        public bool Delete()
        {
            return new CADEnvio().DeleteEnvio(this.idEnvio);
        }
        public bool Read()
        {
            return new CADEnvio().ReadEnvio(this);
        }

    }
}
