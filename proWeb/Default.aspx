<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" %>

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
        <asp:Button ID="btnSearch" runat="server" Text="Buscar" CssClass="btn-buy" />
    </div>

    <div class="product-container">
        <!-- Producto 1 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Real+Madrid+23/24" alt="Camiseta Real Madrid"/>
            <h3>Real Madrid 2023/24</h3>
            <p>Camiseta local - Temporada actual</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=1" class="btn-buy">Comprar</a>
        </div>

        <!-- Producto 2 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Barcelona+Retro" alt="Camiseta Barcelona Retro"/>
            <h3>Barcelona Retro 1992</h3>
            <p>Edición Dream Team - Talla L</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=2" class="btn-buy">Comprar</a>
        </div>

        <!-- Producto 3 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Argentina+2022" alt="Camiseta Argentina"/>
            <h3>Argentina 2022</h3>
            <p>Campeona del Mundo - Talla M</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=3" class="btn-buy">Comprar</a>
        </div>

        <!-- Producto 4 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Manchester+United" alt="Camiseta Man Utd"/>
            <h3>Manchester United 2023/24</h3>
            <p>Camiseta visitante - Talla XL</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=4" class="btn-buy">Comprar</a>
        </div>

        <!-- Producto 5 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Brasil+Retro" alt="Camiseta Brasil Retro"/>
            <h3>Brasil 1970</h3>
            <p>Edición retro - Talla M</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=5" class="btn-buy">Comprar</a>
        </div>

        <!-- Producto 6 -->
        <div class="product">
            <img src="https://via.placeholder.com/250x300?text=Liverpool+23/24" alt="Camiseta Liverpool"/>
            <h3>Liverpool 2023/24</h3>
            <p>Camiseta local - Talla S</p>
            <p class="price">85.00 €</p>
            <a href="Compra.aspx?id=6" class="btn-buy">Comprar</a>
        </div>
    </div>
</asp:Content>
