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
        private int idProveedor; // --> Proveedor
        private string imagen;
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

        public int IdProveedor
        {
            get { return idProveedor; }
            set { idProveedor = value; }
        }

        public string Imagen
        {
            get { return imagen; }
            set { imagen = value; }
        }

        public ENCamiseta() { }
        public ENCamiseta(int id, string nombre, string talla, float precio, int stock, int categoria, int idPorveedor, string image)
        {
            Id = id;
            Nombre = nombre;
            Talla = talla; 
            Precio = precio;
            Stock = stock;
            Categoria = categoria;
            IdProveedor = idPorveedor;
            Imagen = image;
        }

        public bool Create()
        {
            return new CADCamiseta().Create(this);
        }

        public bool Update()
        {
            return new CADCamiseta().Update(this);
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
