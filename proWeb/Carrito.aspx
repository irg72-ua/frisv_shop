<%@ Page Title="Carrito" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="Carrito.aspx.cs" Inherits="proWeb.Carrito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Estilos generales del contenedor del carrito */
        .cart-container {
            max-width: 1200px;
            margin: 30px auto;
            padding: 20px;
        }

        .cart-title {
            text-align: center;
            margin-bottom: 40px;
        }

        .cart-item {
            display: flex;
            align-items: center;
            padding: 15px;
            border-bottom: 1px solid #eee;
        }

        .cart-item-image {
            width: 150px;
            height: auto;
            object-fit: contain;
            margin-right: 30px;
        }

        .cart-item-details {
            flex-grow: 1;
        }

        .quantity-control {
            display: flex;
            align-items: center;
            gap: 5px;
            margin-top: 10px;
        }

        .remove-item {
            color: #dc3545;
            cursor: pointer;
            font-size: 1.5em;
        }

        .cart-summary {
            background: #f8f9fa;
            padding: 25px;
            border-radius: 8px;
            margin-top: 30px;
        }

        .price-summary {
            text-align: right;
            font-size: 1.1em;
        }

        .text-center {
            text-align: center;
        }

        .stock-warning {
            color: #dc3545;
            font-size: 0.9em;
            margin-top: 5px;
            display: block;
        }

        .max-stock-alert {
            color: #ffc107;
            font-weight: bold;
            margin-top: 5px;
        }

        .ajax-message {
            position: fixed;
            top: 20px;
            right: 20px;
            padding: 10px 15px;
            border-radius: 5px;
            z-index: 1000;
            display: none;
        }

        .ajax-message.success {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }

        .ajax-message.error {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />

    <div class="cart-container">
        <!-- Título del carrito -->
        <div class="cart-title">
            <h1>Tu Carrito de Compras</h1>
            <asp:Label ID="lblEmptyCart" runat="server" Text="Tu carrito está vacío" 
                Visible="false" CssClass="text-muted"></asp:Label>
        </div>

        <!-- Mensajes informativos -->
        <asp:Label ID="lblConfirmacion" runat="server" CssClass="alert alert-success" Visible="false" />
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" Visible="false" />

        <!-- Mensaje flotante AJAX -->
        <div id="ajaxMessage" class="ajax-message"></div>

        <!-- Lista de productos -->
        <asp:GridView ID="gridCarrito" runat="server" AutoGenerateColumns="false" 
            CssClass="table" GridLines="None" Width="100%" ShowHeaderWhenEmpty="true"
            DataKeyNames="Id">
            <Columns>
                <!-- Columna: producto -->
                <asp:TemplateField HeaderText="Producto">
                    <ItemTemplate>
                        <div class="cart-item" id="item_<%# Eval("Id") %>">
                            <asp:Image ID="imgProducto" runat="server" 
                                ImageUrl='<%# Eval("Camiseta.Imagen") %>' 
                                CssClass="cart-item-image"/>
                            <div class="cart-item-details">
                                <h4><%# Eval("Camiseta.Nombre") %></h4>
                                <p>Talla: <%# Eval("Talla") %></p>
                                <p>Stock disponible: <%# Eval("Camiseta.Stock") %></p>

                                <!-- Control de cantidad -->
                                <div class="quantity-control">
                                    <button type="button" class="btn btn-outline-secondary btn-sm" 
                                        onclick="actualizarCantidad(<%# Eval("Id") %>, false)">-</button>
                                    <input type="text" id="cantidad_<%# Eval("Id") %>" 
                                        value="<%# Eval("Cantidad") %>" 
                                        style="width: 50px;" class="text-center" readonly />
                                    <button type="button" class="btn btn-outline-secondary btn-sm" 
                                        onclick="actualizarCantidad(<%# Eval("Id") %>, true)">+</button>
                                </div>

                                <!-- Aviso de stock bajo -->
                                <asp:Label ID="lblStockWarning" runat="server" 
                                    CssClass="stock-warning" 
                                    Visible='<%# (int)Eval("Camiseta.Stock") < (int)Eval("Cantidad") %>'
                                    Text='<%# "¡Stock insuficiente! Máximo disponible: " + Eval("Camiseta.Stock") %>'/>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <!-- Columna: precio unitario -->
                <asp:TemplateField HeaderText="Precio Unitario" ItemStyle-CssClass="text-right">
                    <ItemTemplate>
                        <%# Convert.ToDecimal(Eval("Camiseta.Precio")).ToString("C") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <!-- Columna: total por producto -->
                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="text-right">
                    <ItemTemplate>
                        <span id="total_<%# Eval("Id") %>">
                            <%# (Convert.ToDecimal(Eval("Camiseta.Precio")) * Convert.ToInt32(Eval("Cantidad"))).ToString("C") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <!-- Columna: eliminar -->
                <asp:TemplateField ItemStyle-Width="50px">
                    <ItemTemplate>
                        <a href="javascript:void(0)" class="remove-item" 
                           onclick="eliminarItem(<%# Eval("Id") %>)" 
                           title="Eliminar artículo">×</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <!-- Resumen del carrito -->
        <div class="cart-summary">
            <div class="price-summary">
                <h4>Subtotal: <asp:Label ID="lblSubtotal" runat="server" Text="0,00 €"/></h4>
                <p>Envío: <asp:Label ID="lblEnvio" runat="server" Text="Gratis"/></p>
                <h3>Total: <asp:Label ID="lblTotal" runat="server" Text="0,00 €" CssClass="text-danger"/></h3>
            </div>

            <!-- Botones de acción -->
            <div class="mt-4">
                <asp:Button ID="btnContinuar" runat="server" 
                    Text="Seguir Comprando" CssClass="btn btn-outline-dark"
                    PostBackUrl="~/Default.aspx" />

                <asp:Button ID="btnPagar" runat="server" 
                    Text="Tramitar Pedido" CssClass="btn btn-danger btn-lg float-right"
                    OnClick="btnPagar_Click"/>
            </div>

            <!-- Información de pago -->
            <div class="mt-4">
                <div class="alert alert-info mt-3">
                    <h5>Opciones de pago seguro</h5>
                    <div class="d-flex gap-2">
                        <i class="fab fa-cc-visa fa-2x"></i>
                        <i class="fab fa-cc-mastercard fa-2x"></i>
                        <i class="fab fa-cc-paypal fa-2x"></i>
                    </div>
                    <p class="mt-2 mb-0"><small>Compra protegida con cifrado SSL</small></p>
                </div>

                <p class="text-muted small mt-3">
                    * Devolución gratuita hasta 14 días después de la recepción
                </p>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        /*
         * Actualiza la cantidad de un item del carrito vía AJAX
         */
        function actualizarCantidad(idItem, incrementar) {
            PageMethods.ActualizarCantidad(idItem, incrementar, function(response) {
                if (response.startsWith("ERROR:")) {
                    mostrarMensajeAjax(response.replace("ERROR:", ""), true);
                } else {
                    // Respuesta exitosa formato: "OK|nuevaCantidad|subtotalItem|subtotalGeneral"
                    var partes = response.split('|');
                    var nuevaCantidad = partes[1];
                    var subtotalItem = partes[2];
                    var subtotalGeneral = partes[3];
                    
                    // Actualizar cantidad en la interfaz
                    document.getElementById('cantidad_' + idItem).value = nuevaCantidad;
                    
                    // Actualizar subtotal del item
                    document.getElementById('total_' + idItem).innerHTML = subtotalItem + ' €';
                    
                    // Actualizar totales generales
                    document.getElementById('<%= lblSubtotal.ClientID %>').innerHTML = subtotalGeneral + ' €';
                    document.getElementById('<%= lblTotal.ClientID %>').innerHTML = subtotalGeneral + ' €';
                    
                    mostrarMensajeAjax("Cantidad actualizada", false);
                }
            }, function(err) {
                mostrarMensajeAjax("Error inesperado al actualizar cantidad", true);
            });
        }

        /*
         * Elimina un item del carrito vía AJAX
         */
        function eliminarItem(idItem) {
            if (!confirm('¿Seguro que quieres eliminar este artículo?')) {
                return;
            }
            
            PageMethods.EliminarItem(idItem, function(response) {
                if (response.startsWith("ERROR:")) {
                    mostrarMensajeAjax(response.replace("ERROR:", ""), true);
                } else {
                    // Respuesta exitosa formato: "OK|subtotalGeneral|carritoVacio"
                    var partes = response.split('|');
                    var subtotalGeneral = partes[1];
                    var carritoVacio = partes[2] === 'True';
                    
                    // Remover el elemento de la interfaz con animación
                    var elemento = document.getElementById('item_' + idItem);
                    if (elemento) {
                        elemento.style.transition = 'opacity 0.3s ease-out';
                        elemento.style.opacity = '0';
                        setTimeout(function() {
                            elemento.closest('tr').remove();
                        }, 300);
                    }
                    
                    // Actualizar totales
                    document.getElementById('<%= lblSubtotal.ClientID %>').innerHTML = subtotalGeneral + ' €';
                    document.getElementById('<%= lblTotal.ClientID %>').innerHTML = subtotalGeneral + ' €';
                    
                    // Mostrar mensaje de carrito vacío si corresponde
                    if (carritoVacio) {
                        setTimeout(function() {
                            document.getElementById('<%= lblEmptyCart.ClientID %>').style.display = 'block';
                        }, 500);
                    }
                    
                    mostrarMensajeAjax("Artículo eliminado del carrito", false);
                }
            }, function(err) {
                mostrarMensajeAjax("Error inesperado al eliminar el artículo", true);
            });
        }

        /*
         * Muestra un mensaje flotante temporal
         */
        function mostrarMensajeAjax(texto, esError) {
            var mensaje = document.getElementById('ajaxMessage');
            mensaje.textContent = texto;
            mensaje.className = 'ajax-message ' + (esError ? 'error' : 'success');
            mensaje.style.display = 'block';
            
            // Ocultar el mensaje después de 3 segundos
            setTimeout(function() {
                mensaje.style.display = 'none';
            }, 3000);
        }
    </script>
</asp:Content>