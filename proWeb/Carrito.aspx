<%@ Page Title="Carrito" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="Carrito.aspx.cs" Inherits="proWeb.Carrito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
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
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="cart-container">

        <div class="cart-title">
            <h1>Tu Carrito de Compras</h1>
            <asp:Label ID="lblEmptyCart" runat="server" Text="Tu carrito está vacío" 
                Visible="false" CssClass="text-muted"></asp:Label>
        </div>
        
        <asp:Label ID="lblConfirmacion" runat="server" CssClass="alert alert-success" 
            Visible="false" />
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger" 
            Visible="false" />

        <asp:GridView ID="gridCarrito" runat="server" AutoGenerateColumns="false" 
            CssClass="table" GridLines="None" Width="100%" ShowHeaderWhenEmpty="true"
            OnRowCommand="gridCarrito_RowCommand" DataKeyNames="Id">
            <Columns>
                <asp:TemplateField HeaderText="Producto">
                    <ItemTemplate>
                        <div class="cart-item">
                            <asp:Image ID="imgProducto" runat="server" 
                                ImageUrl='<%# Eval("Camiseta.Imagen") %>' 
                                CssClass="cart-item-image"/>
                            <div class="cart-item-details">
                                <h4><%# Eval("Camiseta.Nombre") %></h4>
                                <p>Talla: <%# Eval("Talla") %></p>
                                <p class="text-muted">SKU: <%# Eval("Camiseta.Id") %></p>
                                
                                <div class="quantity-control">
                                    <asp:Button runat="server" Text="-" 
                                        CssClass="btn btn-outline-secondary btn-sm" 
                                        CommandName="Decrement" 
                                        CommandArgument='<%# Eval("Id") %>' />
                                    
                                    <asp:TextBox runat="server" Text='<%# Eval("Cantidad") %>' 
                                        Width="40px" CssClass="text-center" ReadOnly="true" />
                                    
                                    <asp:Button runat="server" Text="+" 
                                        CssClass="btn btn-outline-secondary btn-sm" 
                                        CommandName="Increment" 
                                        CommandArgument='<%# Eval("Id") %>' />
                                </div>
                                
                                <asp:Label ID="lblStock" runat="server" 
                                    CssClass="stock-warning" 
                                    Visible='<%# (int)Eval("Camiseta.Stock") < (int)Eval("Cantidad") %>'
                                    Text='<%# "Solo quedan " + Eval("Camiseta.Stock") + " unidades" %>'/>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Precio Unitario" ItemStyle-CssClass="text-right">
                    <ItemTemplate>
                        <%# Convert.ToDecimal(Eval("Camiseta.Precio")).ToString("C") %>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="text-right">
                    <ItemTemplate>
                        <%# (Convert.ToDecimal(Eval("Camiseta.Precio")) * Convert.ToInt32(Eval("Cantidad"))).ToString("C") %>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField ItemStyle-Width="50px">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEliminar" runat="server" 
                            CssClass="remove-item" Text="×" Font-Size="1.5em"
                            CommandName="Remove" 
                            CommandArgument='<%# Eval("Id") %>'
                            OnClientClick="return confirm('¿Seguro que quieres eliminar este artículo?');"/>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <div class="cart-summary">
            <div class="price-summary">
                <h4>Subtotal: <asp:Label ID="lblSubtotal" runat="server" Text="0,00 €"/></h4>
                <p>Envío: <asp:Label ID="lblEnvio" runat="server" Text="Gratis"/></p>
                <h3>Total: <asp:Label ID="lblTotal" runat="server" Text="0,00 €" CssClass="text-danger"/></h3>
            </div>

            <div class="mt-4">
                <div class="input-group mb-3">
                    <asp:TextBox ID="txtCodigoPromo" runat="server" 
                        CssClass="form-control" placeholder="Código promocional"/>
                </div>

                <asp:Button ID="btnContinuar" runat="server" 
                    Text="Seguir Comprando" CssClass="btn btn-outline-dark"
                    PostBackUrl="~/Default.aspx" />

                <asp:Button ID="btnPagar" runat="server" 
                    Text="Tramitar Pedido" CssClass="btn btn-danger btn-lg float-right"
                    OnClick="btnPagar_Click"/>
            </div>

            <div class="mt-4">
                <p><small>
                    <asp:CheckBox ID="chkMemberPoints" runat="server"/> 
                    Canjear Member Points (Descuento de 3,30 €)
                </small></p>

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
</asp:Content>