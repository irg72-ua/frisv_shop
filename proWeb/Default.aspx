<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true"  CodeBehind="Default.aspx.cs" Inherits="proWeb.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>

        
       
        /* --- MENSAJE DE BIENVENIDA --- */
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

        /* --- BARRA DE BÚSQUEDA --- */
        .search-container {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 10px;
            margin: 20px 0;
            padding: 0 20px;
        }
        .search-input {
            padding: 8px 12px;
            font-size: 1rem;
            border: 1px solid #333;
            border-radius: 4px;
            background-color: #222;
            color: #fff;
            outline: none;
            width: 280px;
            transition: border-color .2s, background-color .2s;
        }
        .search-input::placeholder {
            color: #bbb;
        }
        .search-input:focus {
            border-color: #007bff;
            background-color: #1a1a1a;
        }
        .search-select {
            padding: 8px 12px;
            font-size: 1rem;
            border: 1px solid #333;
            border-radius: 4px;
            background-color: #222;
            color: #fff;
            outline: none;
            transition: border-color .2s, background-color .2s;
        }
        .search-select:focus {
            border-color: #007bff;
            background-color: #1a1a1a;
        }
        .btn-search {
            padding: 8px 16px;
            font-size: 1rem;
            border: none;
            border-radius: 4px;
            background-color: #007bff;
            color: #fff;
            cursor: pointer;
            transition: background-color .2s;
        }
        .btn-search:hover {
            background-color: #0056b3;
        }

        /* --- GRID DE PRODUCTOS --- */
        .product-container {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(240px, 1fr));
            gap: 24px;
            padding: 0 20px;
            margin-bottom: 40px;
        }

        /* --- TARJETA DE PRODUCTO --- */
        .product {
            background-color: #ffffff;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
            display: flex;
            flex-direction: column;
            transition: transform 0.2s, box-shadow 0.2s;
        }
        .product:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.12);
        }
        .product img {
            width: 100%;
            height: 200px;
            object-fit: cover;
            border-bottom: 1px solid #f0f0f0;
        }

        /* --- CONTENIDO DE LA TARJETA --- */
        .product-body {
            padding: 16px;
            flex: 1;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }
        .product-body h3 {
            font-size: 1.1rem;
            margin: 0 0 8px;
            color: #1a1a1a;
            line-height: 1.3;
        }
        .product-body p {
            margin: 4px 0;
            font-size: 0.9rem;
            color: #555;
        }
        .price {
            font-size: 1.2rem;
            font-weight: 600;
            color: #28a745;
            margin-bottom: 12px;
        }

        /* --- BOTÓN COMPRAR --- */
        .btn-buy {
            display: block;
            text-align: center;
            padding: 10px 0;
            background-color: #007bff;
            color: #fff;
            font-weight: 500;
            border: none;
            border-radius: 6px;
            text-decoration: none;
            transition: background-color 0.2s;
        }
        .btn-buy:hover {
            background-color: #0056b3;
        }

        /* --- RESPONSIVE --- */
        @media (max-width: 576px) {
            .search-container {
                flex-direction: column;
                gap: 8px;
            }
            .search-input, .search-select, .btn-search {
                width: 100%;
            }
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="welcome-message">
        <h1>Bienvenido a FRISV</h1>
        <p>Tu tienda especializada en camisetas de fútbol actuales y retro</p>
    </div>

    <div class="search-container">
        <asp:TextBox 
            ID="txtSearch" runat="server" 
            CssClass="search-input" 
            placeholder="Buscar camisetas..." 
            AppendDataBoundItems="true" />
        <asp:DropDownList 
            ID="ddlCategory" runat="server" 
            CssClass="search-select">
            <asp:ListItem Text="Todas las categorías" Value="all" />
           
        </asp:DropDownList>
        <asp:Button 
            ID="btnSearch" runat="server" 
            Text="Buscar" CssClass="btn-search" 
            OnClick="btnSearch_Click" />
    </div>

    <div class="product-container">
        <asp:Repeater ID="rptProductos" runat="server">
            <ItemTemplate>
                <div class="product">
                    <img src='<%# Eval("Imagen") %>' alt='<%# Eval("Nombre") %>' />
                    <div class="product-body">
                        <div>
                            <h3><%# Eval("Nombre") %></h3>
                            <p>Talla: <%# Eval("Talla") %></p>
                        </div>
                        <div>
                            <p class="price">
                                <%# String.Format("{0:0.00} €", Eval("Precio")) %>
                            </p>
                            <a href='Compra.aspx?id=<%# Eval("Id") %>' class="btn-buy">
                                Comprar
                            </a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>