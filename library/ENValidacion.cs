using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class ENValidacion
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string CodigoValidacion { get; set; }
        public bool Validado { get; set; }

        public ENValidacion();
        public ENValidacion(int id, int idUsuario, string codigoValidacion, bool estaValidado, DateTime fechaEnvio);

        public void LeerValidacion(int idUsuario);
        public void InsertarValidacion();
        public void ActualizarValidacion();
        public void EliminarValidacion();
    }
}
