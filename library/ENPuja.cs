using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class ENPuja
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdSubasta { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPuja { get; set; }

        public ENPuja();
        public ENPuja(int id, int idUsuario, int idSubasta, decimal monto, DateTime fechaPuja);

        public void LeerPuja(int idPuja);
        public void InsertarPuja();
        public void ActualizarPuja();
        public void EliminarPuja();
    }
}
