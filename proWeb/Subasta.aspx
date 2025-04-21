<%@ Page Title="Subastas" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Subasta.aspx.cs" Inherits="proWeb.Subasta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Si quieres agregar CSS o scripts adicionales -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h2 class="mb-4">Subastas disponibles</h2>

        <!-- Filtro desplegable -->
        <div class="mb-3 w-25">
            <asp:DropDownList ID="ddlFiltros" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltros_SelectedIndexChanged">
                <asp:ListItem Text="Ordenar por..." Value="" />
                <asp:ListItem Text="Precio actual" Value="precio" />
                <asp:ListItem Text="Estado" Value="estado" />
                <asp:ListItem Text="Tiempo restante" Value="tiempo" />
            </asp:DropDownList>
        </div>

        <!-- Listado de subastas -->
        <asp:Repeater ID="rptSubastas" runat="server">
            <ItemTemplate>
                <div class="card mb-3">
                    <div class="card-body">
                        <h5 class="card-title">Subasta ID: <%# Eval("Id") %></h5>
                        <p class="card-text">Estado: <%# Eval("Estado") %></p>
                        <p class="card-text">Precio actual: <%# Eval("PrecioActual") %> €</p>
                        <p class="card-text">Finaliza: <%# Eval("FechaFin") %></p>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
