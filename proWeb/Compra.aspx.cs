using System;
using System.Collections.Generic;
using System.Web.UI;
using Library;
using library;
using System.Web.UI.WebControls;

namespace proWeb
{
    public partial class Compra : System.Web.UI.Page
    {
        private ENCamiseta camiseta;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                int idCamiseta;
                if (!int.TryParse(Request.QueryString["id"], out idCamiseta))
                {
                    Response.Redirect("Default.aspx");
                    return;
                }

                camiseta = new ENCamiseta { Id = idCamiseta };

                if (camiseta.Read())
                {
                    lblNombre.Text = camiseta.Nombre;
                    lblPrecio.Text = camiseta.Precio.ToString("0.00") + " €";
                    imgMain.ImageUrl = camiseta.Imagen;
                }
                else
                {
                    MostrarError("Producto no encontrado.");
                }
            }
        }


        private void CargarDatosProducto()
        {
            lblNombre.Text = camiseta.Nombre;
            lblPrecio.Text = camiseta.Precio.ToString("0.00") + " €";
            imgMain.ImageUrl = camiseta.Imagen;
        }

        protected void btnAnadirCarrito_Click(object sender, EventArgs e)
        {
            int idCamiseta;
            if (!int.TryParse(Request.QueryString["id"], out idCamiseta))
            {
                MostrarError("Producto inválido.");
                return;
            }

            ENCamiseta camiseta = new ENCamiseta { Id = idCamiseta };

            if (!camiseta.Read())
            {
                MostrarError("Producto no encontrado.");
                return;
            }

            try
            {


                int cantidad = 1;
                if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad) || cantidad < 1)
                {
                    MostrarError("Cantidad inválida.");
                    return;
                }

                string talla = ddlTalla.SelectedValue;

                if (cantidad > camiseta.Stock)
                {
                    MostrarError($"No hay suficiente stock. Solo quedan {camiseta.Stock} unidades.");
                    return;
                }

                ENCarrito itemCarrito = null;

                if (Session["Usuario"] != null)
                {
                    ENUsuarioRegistrado usuario = (ENUsuarioRegistrado)Session["Usuario"];
                    CADCarrito cadCarrito = new CADCarrito();

                    // Buscar si el producto ya está en carrito del usuario con la misma talla
                    List<ENCarrito> carritoUsuario = cadCarrito.ObtenerCarritoPorUsuario(usuario.Id);
                    itemCarrito = carritoUsuario.Find(c => c.Camiseta.Id == camiseta.Id && c.Talla == talla);

                    if (itemCarrito == null)
                    {
                        // Nuevo item
                        itemCarrito = new ENCarrito
                        {
                            Id = usuario.Id,
                            Camiseta = camiseta,
                            Cantidad = cantidad,
                            Talla = talla
                        };
                        cadCarrito.AgregarItem(itemCarrito);
                    }
                    else
                    {
                        // Actualizar cantidad, controlando stock
                        int nuevaCantidad = itemCarrito.Cantidad + cantidad;
                        itemCarrito.Cantidad = (nuevaCantidad > camiseta.Stock) ? camiseta.Stock : nuevaCantidad;
                        cadCarrito.ActualizarCantidad(itemCarrito);
                    }
                }
                else
                {
                    // Usuario anónimo: carrito en sesión
                    List<ENCarrito> carritoSesion = (List<ENCarrito>)Session["Carrito"] ?? new List<ENCarrito>();

                    itemCarrito = carritoSesion.Find(c => c.Camiseta.Id == camiseta.Id && c.Talla == talla);

                    if (itemCarrito == null)
                    {
                        itemCarrito = new ENCarrito
                        {
                            Id = GenerarIdTemporal(carritoSesion), // Generar id temporal para sesión
                            Camiseta = camiseta,
                            Cantidad = cantidad,
                            Talla = talla
                        };
                        carritoSesion.Add(itemCarrito);
                    }
                    else
                    {
                        int nuevaCantidad = itemCarrito.Cantidad + cantidad;
                        itemCarrito.Cantidad = (nuevaCantidad > camiseta.Stock) ? camiseta.Stock : nuevaCantidad;
                    }

                    Session["Carrito"] = carritoSesion;
                }

                Response.Redirect("Carrito.aspx");
            }
            catch (Exception ex)
            {
                MostrarError("Error al añadir al carrito: " + ex.Message);
            }
        }

        private int GenerarIdTemporal(List<ENCarrito> carritoSesion)
        {
            // Para generar un ID único temporal para el item en sesión
            if (carritoSesion.Count == 0) return 1;
            return carritoSesion[carritoSesion.Count - 1].Id + 1;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Visible = true;
            lblError.Text = mensaje;
        }
    }
}
