<%@ Page Title="Subastas" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Subasta.aspx.cs" Inherits="proWeb.Subasta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; }
        .subasta-card { margin-bottom: 30px; transition: transform 0.3s; }
        .subasta-card:hover { transform: translateY(-5px); }
        .card-img-top { height: 250px; object-fit: cover; }
        .badge-activa { background-color: #28a745; }
        .badge-cerrada { background-color: #6c757d; }
        .badge-cancelada { background-color: #dc3545; } 
        .precio-actual { font-weight: bold; color: #dc3545; font-size: 1.2rem; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div class="container mt-4">
        <h2 class="mb-4 text-center">Subastas disponibles</h2>

        <asp:PlaceHolder ID="phMisPujas" runat="server" Visible="false">
            <h4>Mis Pujas</h4>
            <div class="row">
                <asp:Literal ID="LiteralMisPujas" runat="server" />
            </div>
        </asp:PlaceHolder>

        <div id="activas">
            <h4>Subastas Activas</h4>
            <div class="row">
                <asp:Literal ID="LiteralSubastasActivas" runat="server" />
            </div>
        </div>

        <div id="cerradas" style="margin-top: 40px;">
            <h4>Subastas Cerradas</h4>
            <div class="row">
                <asp:Literal ID="LiteralSubastasCerradas" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>