<%@ Page Title="Pago Realizado" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="proWeb.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="max-width: 700px; margin: 50px auto; text-align: center; padding: 30px; border: 1px solid #ddd; border-radius: 10px; background-color: #f8f9fa;">
        <asp:Image ID="imgCheck" runat="server" ImageUrl="~/images/ok.png" Width="100px" />
        <h1 class="mt-4">¡Gracias por tu compra!</h1>
        <p class="lead mt-3">Tu pedido ha sido procesado correctamente.</p>
        <p>Recibirás un correo de confirmación con los detalles de la transacción.</p>

        <asp:Button ID="btnVolverInicio" runat="server" Text="Volver al inicio" 
            CssClass="btn btn-primary mt-4" PostBackUrl="~/Default.aspx" />
    </div>
</asp:Content>
