using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    class ENCategoria
    {
        private int id;
        private string marca;
        private string equipo;


        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string Equipo
        {
            get { return equipo; }
            set { equipo = value; }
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
            return new CADCategoria().DeleteCategoria(this.id);
        }

    }
       
}
