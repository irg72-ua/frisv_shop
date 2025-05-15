<%@ Page Title="Detalle Producto" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Compra.aspx.cs" Inherits="proWeb.Compra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .product-detail-container {
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
            display: flex;
            gap: 40px;
        }
        
        /* Contenedor de imagen simple */
        .image-container {
            width: 50%;
            text-align: center;
        }
        
        .main-image {
            max-width: 100%;
            max-height: 500px;
            border-radius: 8px;
            box-shadow: 0 2px 5px #ccc;
        }
        
        /* Info del producto */
        .product-info {
            width: 50%;
            padding: 20px;
            background: #f8f8f8;
            border-radius: 8px;
        }
        
        .price-tag {
            color: #d32f2f;
            font-size: 2em;
            margin: 15px 0;
            font-weight: bold;
        }
        
        .form-control {
            width: 100%;
            padding: 8px;
            margin: 10px 0;
            border: 1px solid #ddd;
            border-radius: 4px;
        }
        
        .btn-primary {
            background: #d32f2f;
            color: white;
            border: none;
            padding: 12px;
            width: 100%;
            font-size: 1.1em;
            margin-top: 15px;
            cursor: pointer;
            border-radius: 4px;
        }
        
        .benefit-item {
            margin: 10px 0;
            padding: 8px;
        }
        
        @media (max-width: 768px) {
            .product-detail-container {
                flex-direction: column;
            }
            
            .image-container, .product-info {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-detail-container">
        <!-- Mensaje de error -->
        <asp:Label ID="lblError" runat="server" Visible="false" style="color:red; padding:10px; display:block;" />

        <!-- Imagen principal simple -->
        <div class="image-container">
            <asp:Image ID="imgMain" runat="server" CssClass="main-image" />
        </div>

        <!-- Información del producto -->
        <div class="product-info">
            <h1><asp:Label ID="lblNombre" runat="server" Text=""></asp:Label></h1>
            <div class="price-tag">
                <asp:Label ID="lblPrecio" runat="server" Text=""></asp:Label>
            </div>

            <!-- Selector de talla -->
            <div>
                <h3>Talla</h3>
                <asp:DropDownList ID="ddlTalla" runat="server" CssClass="form-control">
                    <asp:ListItem Text="S" Value="S" />
                    <asp:ListItem Text="M" Value="M" />
                    <asp:ListItem Text="L" Value="L" />
                    <asp:ListItem Text="XL" Value="XL" />
                </asp:DropDownList>
            </div>

            <!-- Selector de cantidad -->
            <div>
                <h3>Cantidad</h3>
                <asp:TextBox ID="txtCantidad" runat="server" 
                    CssClass="form-control" 
                    Text="1" TextMode="Number" min="1" style="width: 80px;" />
            </div>

            <!-- Botón de compra simple -->
            <asp:Button ID="btnAnadirCarrito" runat="server" Text="Añadir a la cesta"
                CssClass="btn-primary"
                OnClick="btnAnadirCarrito_Click" />

            <!-- Detalles del producto -->
            <div style="margin-top: 20px; padding-top: 15px; border-top: 1px solid #eee;">
                <div class="benefit-item">✓ Canjear hasta 330 Member Points</div>
                <div class="benefit-item">✓ Envío gratis a España Peninsular</div>
                <div class="benefit-item">✓ Devolución gratuita</div>
            </div>
        </div>
    </div>
</asp:Content>