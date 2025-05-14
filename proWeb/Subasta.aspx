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
        .admin-buttons { position: absolute; top: 20px; right: 30px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4 position-relative">
        <h2 class="mb-4 text-center">Gestión de Subastas</h2>

        <!-- Botones admin -->
        <div class="admin-buttons">
            <button type="button" class="btn btn-success btn-sm me-2" onclick="mostrarForm()">Crear Subasta</button>
            <button type="button" class="btn btn-danger btn-sm" onclick="toggleCancelar()">Cancelar Subasta</button>
        </div>

        <!-- Botones de vista -->
        <div class="text-center mb-4">
            <button type="button" class="btn btn-primary me-2" onclick="mostrarActivas()">Subastas Activas</button>
            <button type="button" class="btn btn-secondary" onclick="mostrarCerradas()">Subastas Cerradas</button>
        </div>

        <!-- Formulario Crear Subasta -->
        <div id="formSubasta" class="card p-3 mb-4" style="display:none;">
            <asp:DropDownList ID="ddlCamisetas" runat="server" CssClass="form-select mb-3" AppendDataBoundItems="true">
                <asp:ListItem Text="-- Selecciona una camiseta --" Value="" />
            </asp:DropDownList>
            <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control mb-2" TextMode="Number" placeholder="Precio (€)" />
            <asp:TextBox ID="txtDias" runat="server" CssClass="form-control mb-2" TextMode="Number" placeholder="Días restantes" />
            <asp:Button ID="btnGuardarSubasta" runat="server" CssClass="btn btn-primary w-100" Text="Guardar Subasta" OnClick="btnGuardarSubasta_Click" />

        </div>

<<<<<<< HEAD
=======
        <!-- Mis pujas -->
        <asp:PlaceHolder ID="phMisPujas" runat="server" Visible="false">
            <h4>Mis Pujas</h4>
            <div class="row">
                <asp:Literal ID="LiteralMisPujas" runat="server" />
            </div>
        </asp:PlaceHolder>


>>>>>>> 48798645M
        <!-- Subastas activas -->
        <div id="activas">
            <h4>Subastas Activas</h4>
            <div class="row">
                <asp:Literal ID="LiteralSubastasActivas" runat="server" />
            </div>
        </div>

        <!-- Subastas cerradas -->
        <div id="cerradas" style="display:none;">
            <h4>Subastas Cerradas</h4>
            <div class="row">
                <asp:Literal ID="LiteralSubastasCerradas" runat="server" />
            </div>
        </div>
    </div>

    <script>
        function mostrarForm() {
            const form = document.getElementById('formSubasta');
            form.style.display = form.style.display === 'none' ? 'block' : 'none';
        }

        function cancelarSubasta(id) {
            if (confirm("¿Seguro que quieres cancelar esta subasta?")) {
                    window.location.href = "Subasta.aspx?cancelar=" + id;
            }
        }

        function toggleCancelar() {
            const botones = document.querySelectorAll('.cancelar-btn');
            botones.forEach(btn => {
                btn.style.display = btn.style.display === 'none' ? 'inline-block' : 'none';
            });
        }

        function mostrarActivas() {
            document.getElementById('activas').style.display = 'block';
            document.getElementById('cerradas').style.display = 'none';
        }

        function mostrarCerradas() {
            document.getElementById('activas').style.display = 'none';
            document.getElementById('cerradas').style.display = 'block';
        }

        // Mostrar activas al cargar
        window.onload = mostrarActivas;
    </script>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>
