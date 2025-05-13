<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true"  CodeBehind="Default.aspx.cs" Inherits="proWeb.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .welcome-message {
            text-align: center;
            margin: 30px 0;
            color: #1a3e72;
        }
        .welcome-message h1 {
            font-size: 2.5em;
            margin-bottom: 10px;
        }
        .welcome-message p {
            font-size: 1.2em;
            color: #666;
        }

        .search-container {
            text-align: center;
            margin: 20px 0;
        }

        .btn-buy {
            background-color: #007bff;
            color: white;
            padding: 10px 15px;
            text-decoration: none;
            border-radius: 5px;
            display: inline-block;
            margin-top: 10px;
        }

        .product-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 20px;
        }

        .product {
            border: 1px solid #ddd;
            padding: 15px;
            text-align: center;
            width: 250px;
            border-radius: 8px;
            box-shadow: 2px 2px 10px rgba(0, 0, 0, 0.05);
        }

        .product img {
            max-width: 100%;
            height: auto;
        }

        .price {
            font-weight: bold;
            color: #28a745;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="welcome-message">
        <h1>Bienvenido a FRISV</h1>
        <p>Tu tienda especializada en camisetas de fútbol actuales y retro</p>
    </div>

    <div class="search-container">
        <asp:TextBox ID="txtSearch" runat="server" placeholder="Buscar camisetas..." Width="300px"></asp:TextBox>
        <asp:DropDownList ID="ddlCategory" runat="server">
            <asp:ListItem Text="Todas las categorías" Value="all"></asp:ListItem>
            <asp:ListItem Text="Equipos" Value="teams"></asp:ListItem>
            <asp:ListItem Text="Selecciones" Value="national"></asp:ListItem>
            <asp:ListItem Text="Retro" Value="retro"></asp:ListItem>
            <asp:ListItem Text="Actuales" Value="current"></asp:ListItem>
        </asp:DropDownList>
        <asp:Button ID="btnSearch" runat="server" Text="Buscar" CssClass="btn-buy" OnClick="btnSearch_Click"/>
    </div>

    <div class="product-container">
        <asp:Repeater ID="rptProductos" runat="server">
            <ItemTemplate>
                <div class="product">
                    <img src='<%# Eval("Imagen") %>' alt='<%# Eval("Nombre") %>' />
                    <h3><%# Eval("Nombre") %></h3>
                    <p>Talla: <%# Eval("Talla") %></p>
                    <p class="price"><%# String.Format("{0:0.00} €", Eval("Precio")) %></p>
                    <a href='Compra.aspx?id=<%# Eval("Id") %>' class="btn-buy">Comprar</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
