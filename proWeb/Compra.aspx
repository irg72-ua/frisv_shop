<%@ Page Title="Detalle Producto" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Compra.aspx.cs" Inherits="proWeb.Compra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .product-detail-container {
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 40px;
        }
        .product-images {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 10px;
            width: 100%;
            height: auto;
            max-height: 1000px;
            object-fit: contain;
        }
        .product-info {
            padding: 20px;
            background: #f8f9fa;
            border-radius: 8px;
        }
        .price-tag {
            color: #d32f2f;
            font-size: 2em;
            margin: 15px 0;
            font-weight: 700;
        }
        .size-selector, .quantity-selector {
            margin: 20px 0;
        }
        .quantity-value {
            width: 50px;
            text-align: center;
            padding: 5px;
            border: 1px solid #ddd;
        }
        .details-section {
            margin: 30px 0;
            border-top: 1px solid #eee;
            padding-top: 20px;
        }
        .benefit-item {
            margin: 15px 0;
            padding: 10px;
            background: #fff;
            border-radius: 4px;
        }
        .payment-info {
            background: #fff3e0;
            padding: 15px;
            border-radius: 4px;
            margin: 20px 0;
        }
        .error-message {
            color: #dc3545;
            padding: 10px;
            margin: 15px 0;
            border: 1px solid #f5c6cb;
            background-color: #f8d7da;
            border-radius: 4px;
            grid-column: 1 / -1; /* Ocupa ambas columnas */
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-detail-container">
        <!-- Mensaje de error -->
        <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" />

        <!-- Galería de imágenes -->
        <div class="product-images">
            <asp:Image ID="imgMain" runat="server" Width="100%" CssClass="main-image" />
        </div>

        <!-- Información del producto -->
        <div class="product-info">
            <h1><asp:Label ID="lblNombre" runat="server" Text=""></asp:Label></h1>
            <div class="price-tag">
                <asp:Label ID="lblPrecio" runat="server" Text=""></asp:Label>
            </div>

            <!-- Selector de talla -->
            <div class="size-selector">
                <h3>Talla</h3>
                <asp:DropDownList ID="ddlTalla" runat="server" CssClass="form-control">
                    <asp:ListItem Text="S" Value="S" />
                    <asp:ListItem Text="M" Value="M" />
                    <asp:ListItem Text="L" Value="L" />
                    <asp:ListItem Text="XL" Value="XL" />
                </asp:DropDownList>
            </div>

            <!-- Selector de cantidad -->
            <div class="quantity-selector">
                <h3>Cantidad</h3>
                <asp:TextBox ID="txtCantidad" runat="server" 
                    CssClass="form-control quantity-value" 
                    Text="1" TextMode="Number" min="1" />
            </div>

            <!-- Botón de compra -->
            <asp:Button ID="btnAnadirCarrito" runat="server" Text="Añadir a la cesta"
                CssClass="btn btn-primary"
                style="width: 100%; padding: 15px; font-size: 1.2em;"
                OnClick="btnAnadirCarrito_Click" />

            <!-- Detalles destacados -->
            <div class="details-section">
                <div class="benefit-item"><strong>Canjear hasta 330 Member Points</strong></div>
                <div class="benefit-item"><strong>Producto excluido de promociones</strong></div>
                <div class="benefit-item"><strong>Envío gratis a España Peninsular</strong></div>
                <div class="benefit-item"><strong>Disponibilidad en tienda</strong></div>
                <div class="benefit-item"><strong>Devolución gratuita</strong></div>
            </div>

            <div class="payment-info">
                <strong>Paga en 3 plazos de 6,35 € sin intereses (0% TAE)</strong><br />
                <a href="#">Más información</a>
            </div>
        </div>
    </div>
</asp:Content>