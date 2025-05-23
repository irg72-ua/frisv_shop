<%@ Page Title="Detalle Pedido" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="DetallesPedido.aspx.cs" Inherits="proWeb.DetallesPedido" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .detail-container {
            max-width: 900px;
            margin: 30px auto;
            padding: 20px;
        }

        .detail-title {
            text-align: center;
            margin-bottom: 40px;
        }

        .detail-item {
            display: flex;
            align-items: center;
            padding: 15px;
            border-bottom: 1px solid #eee;
        }

        .detail-item-image {
            width: 150px;
            height: auto;
            object-fit: contain;
            margin-right: 30px;
        }

        .detail-item-info {
            flex-grow: 1;
        }

        .price-summary {
            text-align: right;
            font-size: 1.2em;
            margin-top: 30px;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="detail-container">

        <div class="detail-title">
            <h1>Detalle del Pedido</h1>
            <asp:Label ID="lblPedidoId" runat="server" Text="" CssClass="text-muted"></asp:Label>
        </div>

        <asp:GridView ID="gridDetallePedido" runat="server" AutoGenerateColumns="false" CssClass="table"
            ShowHeader="true" EmptyDataText="No hay productos en este pedido.">
            <Columns>
                <asp:TemplateField HeaderText="Producto">
                    <ItemTemplate>
                        <div class="detail-item">
                            <asp:Image ID="imgProducto" runat="server" ImageUrl='<%# Eval("Imagen") %>' CssClass="detail-item-image" />
                            <div class="detail-item-info">
                                <h4><%# Eval("Nombre") %></h4>
                                <p>Talla: <%# Eval("Talla") %></p>
                                <p>Cantidad: <%# Eval("Cantidad") %></p>
                                <p>Precio Unitario: <%# String.Format("{0:C}", Eval("PrecioUnitario")) %></p>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <div class="price-summary">
            Total Pedido: <asp:Label ID="lblTotalPedido" runat="server" Text="0,00 €" />
        </div>

        <asp:Button ID="btnCompletar" runat="server" Text="Completar Pedido" CssClass="btn btn-success mt-4" OnClick="btnCompletar_Click" />
    </div>
</asp:Content>
