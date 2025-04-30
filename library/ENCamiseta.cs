using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCamiseta
    {
        private int id;
        private string nombre;
        private string talla;
        private float precio;
        private int stock;
        private int categoria; // --> Categoria

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Talla
        {
            get { return talla; }
            set { talla = value; }
        }

        public float Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public int Stock
        {
            get { return stock; }
            set {  stock = value; }
        }

        public int Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public ENCamiseta(int id, string nombre, string talla, float precio, int stock, int categoria)
        {
            Id = id;
            Nombre = nombre;
            Talla = talla; 
            Precio = precio;
            Stock = stock;
            Categoria = categoria;
        }

        public bool Create()
        {
            return new CADCamiseta().Create(this);
        }

        public bool Update()
        {
            return new CADCamiseta().Delete(this);
        }
        public bool Delete()
        {
            return new CADCamiseta().Delete(this);
        }
        public bool Read()
        {
            return new CADCamiseta().Read(this);
        }
        //public bool AddToCart();
        //public bool DeleteFromCart();
    }
}
