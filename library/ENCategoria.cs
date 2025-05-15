using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCategoria
    {
        public int Id { get; set; }
        public string Liga { get; set; }

        public bool Create()
        {
            return new CADCategoria().CreateCategoria(this);
        }

        public bool Update()
        {
            return new CADCategoria().UpdateCategoria(this);
        }

        public bool Delete()
        {
            return new CADCategoria().DeleteCategoria(this.Id);
        }
    }

}
