<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CheckOutCaja.aspx.cs" Inherits="proWeb.CheckOutCaja" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .checkout-container {
            max-width: 600px;
            margin: 40px auto;
            background: #f9f9f9;
            padding: 20px;
            border-radius: 12px;
            box-shadow: 0 0 8px rgba(0,0,0,0.1);
            text-align: center;
        }
        .checkout-img {
            max-width: 300px;
            margin-bottom: 20px;
        }
        .btn-pagar {
            background-color: #dc3545;
            color: white;
            padding: 10px 20px;
            font-size: 16px;
            border: none;
            border-radius: 8px;
            cursor: pointer;
        }
        .btn-pagar:hover {
            background-color: #b02a37;
        }
        .advertencia {
            margin-top: 20px;
            padding: 15px;
            background-color: #fff3cd;
            border: 1px solid #ffeeba;
            border-radius: 8px;
            color: #856404;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="checkout-container">
        <asp:Image ID="imgCaja" runat="server" CssClass="checkout-img" />

        <h2><asp:Label ID="lblNombre" runat="server" Text="Nombre de la caja"></asp:Label></h2>
        <p><strong>Precio:</strong> <asp:Label ID="lblPrecio" runat="server" Text=""></asp:Label></p>

        <div class="advertencia">
            
            🔒 Esta caja sorpresa debe pagarse inmediatamente para revelar el contenido y la empresa no se hace cargo de que no sea el tamaño adecuado.
        </div>

        <br />

        <asp:Button ID="btnPagar" runat="server" Text="Tramitar Pago" CssClass="btn-pagar" OnClick="btnPagar_Click" />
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
        * Devolución gratuita hasta 14 días después de la recepción, solo en caso de mal estado
    </p>
</div>
    </div>
</asp:Content>
