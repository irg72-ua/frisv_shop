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

        <div class="row" id="listaCajas">
            <!-- Las cajas se cargan aquí -->
        </div>
    </div>

    <script>
        const cajas = [
            {
                nombre: "Caja Pequeña",
                precio: 10,
                imagen: "https://via.placeholder.com/300x250?text=Caja+Pequeña"
            },
            {
                nombre: "Caja Mediana",
                precio: 25,
                imagen: "https://via.placeholder.com/300x250?text=Caja+Mediana"
            },
            {
                nombre: "Caja Grande",
                precio: 50,
                imagen: "https://via.placeholder.com/300x250?text=Caja+Grande"
            },
            {
                nombre: "Super Caja",
                precio: 100,
                imagen: "https://via.placeholder.com/300x250?text=Super+Caja"
            }
        ];

        function cargarCajas() {
            cajas.forEach((caja, index) => {
                const card = `
                    <div class="col-md-3 caja-card">
                        <div class="card h-100">
                            <img src="${caja.imagen}" class="card-img-top" alt="${caja.nombre}">
                            <div class="card-body text-center">
                                <h5 class="card-title">${caja.nombre}</h5>
                                <p class="precio-caja">${caja.precio}€</p>
                                <button class="btn btn-primary" onclick="comprarCaja('${caja.nombre}')">Comprar Caja</button>
                            </div>
                        </div>
                    </div>
                `;
                document.getElementById('listaCajas').insertAdjacentHTML('beforeend', card);
            });
        }

        function comprarCaja(nombre) {
            alert("Has comprado la " + nombre + " 🎁");
            
        }

        window.onload = cargarCajas;
    </script>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>
