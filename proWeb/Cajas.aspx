<%@ Page Title="Cajas Sorpresa" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Cajas.aspx.cs" Inherits="proWeb.Cajas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; }
        .caja-card { margin-bottom: 30px; transition: transform 0.3s; }
        .caja-card:hover { transform: translateY(-5px); }
        .card-img-top { height: 250px; object-fit: cover; }
        .precio-caja { font-weight: bold; color: #007bff; font-size: 1.2rem; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h2 class="mb-4 text-center">Nuestras Cajas Sorpresa</h2>

        <div class="row" id="listaCajas" runat="server">
    
</div>
    </div>
 
   
</asp:Content>
