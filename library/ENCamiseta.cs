using System;
using System.Collections.Generic;

namespace library
{
    public class ENCamiseta
    {
        private int id;
        private string nombre;
        private string talla;
        private decimal precio;
        private int stock;
        private int categoria;
        private int idProveedor;
        private string imagen;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Talla { get => talla; set => talla = value; }
        public decimal Precio { get => precio; set => precio = value; }
        public int Stock { get => stock; set => stock = value; }
        public int Categoria { get => categoria; set => categoria = value; }
        public int IdProveedor { get => idProveedor; set => idProveedor = value; }
        public string Imagen { get => imagen; set => imagen = value; }

        public ENCamiseta() { }

        public ENCamiseta(int id, string nombre, string talla, decimal precio,
                         int stock, int categoria, int idProveedor, string imagen)
        {
            Id = id;
            Nombre = nombre;
            Talla = talla;
            Precio = precio;
            Stock = stock;
            Categoria = categoria;
            IdProveedor = idProveedor;
            Imagen = imagen;
        }

        public bool Create() => new CADCamiseta().Create(this);
        public bool Update() => new CADCamiseta().Update(this);
        public bool Delete() => new CADCamiseta().Delete(this);
        public bool Read() => new CADCamiseta().Read(this);
        public static ENCamiseta ObtenerCamisetaAleatoria()
        {
            return new CADCamiseta().ObtenerCamisetaAleatoria();
        }
        public static bool ActualizarStock(int camisetaId, int cantidadVendida)
        {
            return new CADCamiseta().ActualizarStock(camisetaId, cantidadVendida);
        }
        public static List<ENCamiseta> ObtenerCamisetasFiltradasPorPrecio(decimal min, decimal max)
        {
            CADCamiseta cad = new CADCamiseta();
            return cad.ObtenerCamisetasFiltradasPorPrecio(min, max);
        }

    }
}