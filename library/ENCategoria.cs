using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCategoria
    {
        private int id;
        private string liga;

        public int Id {
            get { return id; }
            set { id = value; }
        }
        public string Liga {
            get { return liga; }
            set { liga = value; }
        }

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
