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
        .nav-tabs .nav-link { color: black !important; }
        .nav-tabs .nav-link.active { color: black !important; background-color: #fff; border-color: #dee2e6 #dee2e6 #fff; }

    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="container mt-4">
        <div class="row">

            <!-- COLUMNA PRINCIPAL: SUBASTAS -->
            <div class="col-md-9">

                <h2 class="mb-4 text-center">Subastas</h2>

                <!-- Menú de pestañas -->
                <ul class="nav nav-tabs mb-4">
                    <li class="nav-item">
                        <asp:LinkButton ID="btnTabActivas" runat="server" CssClass="nav-link text-dark active" OnClick="btnTabActivas_Click">Subastas Abiertas</asp:LinkButton>
                    </li>
                    <li class="nav-item" runat="server" id="liMisPujas">
                        <asp:LinkButton ID="btnTabMisPujas" runat="server" CssClass="nav-link text-dark" OnClick="btnTabMisPujas_Click">Mis Pujas</asp:LinkButton>
                    </li>
                    <li class="nav-item" runat="server" id="liIniciarSesion" visible="false">
                        <a class="nav-link text-dark" href="Sesion.aspx">Inicia sesión para ver tus pujas</a>
                    </li>
                    <li class="nav-item">
                        <asp:LinkButton ID="btnTabCerradas" runat="server" CssClass="nav-link text-dark" OnClick="btnTabCerradas_Click">Subastas Cerradas</asp:LinkButton>
                    </li>
                </ul>

                <!-- Subastas Abiertas -->
                <div id="activas" runat="server" class="tab-section">
                    <div class="row">
                        <asp:Literal ID="LiteralSubastasActivas" runat="server" />
                    </div>
                </div>

                <!-- Mis Pujas -->
                <div id="mispujas" runat="server" class="tab-section" style="display:none;">
                    <asp:PlaceHolder ID="phMisPujas" runat="server" Visible="false">
                        <div class="row">
                            <asp:Literal ID="LiteralMisPujas" runat="server" />
                        </div>
                    </asp:PlaceHolder>
                </div>

                <!-- Subastas Cerradas -->
                <div id="cerradas" runat="server" class="tab-section" style="display:none;">
                    <div class="row">
                        <asp:Literal ID="LiteralSubastasCerradas" runat="server" />
                    </div>
                </div>

            </div>

            <!-- COLUMNA LATERAL: RANKING -->
            <div class="col-md-3">
                <asp:Literal ID="LiteralRanking" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>



