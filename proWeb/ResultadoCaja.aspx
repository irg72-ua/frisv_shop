<%@ Page Title="Camiseta Sorpresa" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ResultadoCaja.aspx.cs" Inherits="proWeb.ResultadoCaja" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container text-center mt-5">
        <h2>¡Esta es tu camiseta sorpresa!</h2>

        <asp:Image ID="imgCamiseta" runat="server" CssClass="img-fluid my-3" Width="300px" />

        <h4><asp:Label ID="lblEquipo" runat="server" /></h4>
        <p><asp:Label ID="lblTemporada" runat="server" /></p>

        <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar Compra"
            CssClass="btn btn-success mt-3" OnClick="btnConfirmar_Click" />
    </div>
</asp:Content>
