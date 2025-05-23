using library;
using System;
using System.Collections.Generic;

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
        public bool AgregarItem()
        {
            return new CADCarrito().AgregarItem(this);
        }

        public bool ActualizarCantidad()
        {
            return new CADCarrito().ActualizarCantidad(this);
        }

        public static bool EliminarItem(int idItem)
        {
            return new CADCarrito().EliminarItem(idItem);
        }

        public static ENCarrito ObtenerItemPorId(int idItem)
        {
            return new CADCarrito().ObtenerItemPorId(idItem);
        }

        public static List<ENCarrito> ObtenerCarritoPorUsuario(int idUsuario)
        {
            return new CADCarrito().ObtenerCarritoPorUsuario(idUsuario);
        }

        public static bool EliminarCarritoPorUsuario(int idUsuario)
        {
            return new CADCarrito().EliminarCarritoPorUsuario(idUsuario);
        }

    }
}