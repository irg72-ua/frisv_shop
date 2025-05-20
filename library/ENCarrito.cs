using library;
using System;

namespace Library
{
    public class ENCarrito
    {
        private int id;
        private int idUsuario;
        private int idCamiseta;
        private string talla;
        private int cantidad;
        private DateTime fechaAgregado;
        private ENCamiseta camiseta;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        public int IdCamiseta
        {
            get { return idCamiseta; }
            set { idCamiseta = value; }
        }

        public string Talla
        {
            get { return talla; }
            set { talla = value; }
        }

        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        public DateTime FechaAgregado
        {
            get { return fechaAgregado; }
            set { fechaAgregado = value; }
        }

        public ENCamiseta Camiseta
        {
            get { return camiseta; }
            set { camiseta = value; }
        }

    }
}