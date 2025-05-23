<%@ Page Title="Admin" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="proWeb.AdminHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .admin-container { max-width: 800px; margin: 20px auto; padding: 20px; }
        .chart-container { background: #fff; padding: 15px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); margin: 20px 0; }
        .card { margin-bottom: 15px; border: 1px solid #ddd; }
        .form-group { margin-bottom: 15px; }
        .status-message { margin: 15px 0; padding: 10px; }
        .success { background: #dff0d8; color: #3c763d; }
        .error { background: #f2dede; color: #a94442; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="admin-container">
        <h2>Panel de Administración</h2>

        <!-- Sección de Emails -->
        <div class="card">
            <div class="card-body">
                <h5>Envío masivo de emails</h5>
                <asp:TextBox ID="txtEmailContent" runat="server" TextMode="MultiLine" 
                    CssClass="form-control mb-3" Rows="5" placeholder="Escribe tu mensaje..."></asp:TextBox>
                <asp:Button ID="btnSendEmails" runat="server" Text="Enviar a todos" 
                    CssClass="btn btn-primary" OnClick="btnSendEmails_Click" />
            </div>
        </div>

        <!-- Estadísticas -->
        <div class="card mt-4">
            <div class="card-body">
                <h5>Estadísticas</h5>
                <p>Usuarios registrados: <asp:Label ID="lblTotalUsers" runat="server" CssClass="fw-bold"></asp:Label></p>
                <p>Destinatarios: <asp:Label ID="lblEmailsToSend" runat="server" CssClass="fw-bold"></asp:Label></p>
                <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="status-message">
                    <asp:Label ID="lblStatus" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <!-- Gráfica -->
        <div class="chart-container">
            <h5>Ingresos Mensuales</h5>
            <canvas id="myChart"></canvas>
        </div>

        <!-- Gestión de Subastas -->
        <div class="card mt-4">
            <div class="card-body">
                <h5>Crear Nueva Subasta</h5>
                <div class="form-group">
                    <asp:DropDownList ID="ddlCamisetas" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                <div class="form-group">
                    <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" 
                        placeholder="Precio inicial" TextMode="Number"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:TextBox ID="txtDias" runat="server" CssClass="form-control" 
                        placeholder="Días de duración" TextMode="Number"></asp:TextBox>
                </div>
                <asp:Button ID="btnGuardarSubasta" runat="server" Text="Crear Subasta" 
                    CssClass="btn btn-success" OnClick="btnGuardarSubasta_Click" />
            </div>
        </div>

        <!-- Subastas Activas -->
        <div class="mt-4">
            <h5>Subastas Activas</h5>
            <asp:Literal ID="LiteralSubastasActivas" runat="server"></asp:Literal>
        </div>

        <!-- Lista de Pedidos (Grid View) -->
        <div class="card mt-4">
            <div class="card-body">
            <h5>Pedidos a Completar</h5>
            <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="False" CssClass="table table-striped"
                        EmptyDataText="No hay pedidos aún.">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID Pedido" />
                    <asp:BoundField DataField="Usuario" HeaderText="ID Usuario" />
                    <asp:BoundField DataField="precioTotal" HeaderText="Total (€)" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="FechaPedido" HeaderText="Fecha del Pedido" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:Button ID="btnDetalles" runat="server" CommandName="Detalles" Text="Detalles" CssClass="btn btn-primary" CommandArgument='<%# Eval("Id") %>' OnClick="btnDetalles_Click" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            </div>
        </div>


    </div>

    <!-- Script para la gráfica -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const ctx = document.getElementById('myChart').getContext('2d');
            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: [<%= ViewState["ChartLabels"] %>],
                    datasets: [{
                        label: 'Ingresos (€)',
                        data: [<%= ViewState["ChartData"] %>],
                        backgroundColor: 'rgba(54, 162, 235, 0.5)',
                        borderColor: 'rgb(54, 162, 235)',
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function (value) {
                                    return '€' + value;
                                }
                            }
                        }
                    }
                }
            });
        });
    </script>
</asp:Content>