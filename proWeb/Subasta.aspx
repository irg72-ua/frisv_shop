<%@ Page Title="Subastas" Language="C#" AutoEventWireup="true" CodeBehind="Subasta.aspx.cs" Inherits="proWeb.Subasta" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <title>Subastas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; }
        .subasta-card { margin-bottom: 30px; transition: transform 0.3s; }
        .subasta-card:hover { transform: translateY(-5px); }
        .card-img-top { height: 250px; object-fit: cover; }
        .badge-activa { background-color: #28a745; }
        .badge-cerrada { background-color: #6c757d; }
        .precio-actual { font-weight: bold; color: #dc3545; font-size: 1.2rem; }
        .admin-buttons { position: absolute; top: 20px; right: 30px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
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
            <h5>Crear Nueva Subasta</h5>
            <input type="text" id="nombre" class="form-control mb-2" placeholder="Nombre de la Camiseta" />
            <input type="number" id="precio" class="form-control mb-2" placeholder="Precio (€)" />
            <input type="number" id="dias" class="form-control mb-2" placeholder="Días restantes" />
            <select id="talla" class="form-select mb-2">
                <option value="XS">XS</option>
                <option value="S">S</option>
                <option value="M" selected>M</option>
                <option value="L">L</option>
                <option value="XL">XL</option>
                <option value="XXL">XXL</option>
            </select>
            <input type="url" id="imagen" class="form-control mb-2" placeholder="URL Imagen (opcional)" />
            <button type="button" class="btn btn-primary" onclick="crearSubasta()">Guardar</button>
        </div>

        <!-- Subastas activas -->
        <div id="activas">
            <h4>Subastas Activas</h4>
            <div id="listaActivas" class="row"></div>
        </div>

        <!-- Subastas cerradas -->
        <div id="cerradas" style="display:none;">
            <h4>Subastas Cerradas</h4>
            <div id="listaCerradas" class="row"></div>
        </div>
    </div>

    <script>
        let cancelarVisible = false;
        let subastaId = 1;

        const subastasActivasPorDefecto = [
            {
                nombre: "Real Madrid 2022/23",
                precio: "85",
                dias: "3",
                imagen: "Camiseta Real Madrid 2022/23",
                talla: "M"
            },
            {
                nombre: "Barcelona 2010/11",
                precio: "120",
                dias: "1",
                imagen: "Barcelona 2010/11",
                talla: "L"
            },
            {
                nombre: "Argentina 2022 Mundial",
                precio: "150",
                dias: "5",
                imagen: "Argentina 2022 Mundial",
                talla: "XL"
            }
        ];

        const subastasCerradasPorDefecto = [
            {
                nombre: "Manchester United 2007/08",
                precio: "95",
                imagen: "Manchester United 2007/08",
                talla: "M"
            },
            {
                nombre: "Brasil 2002 Mundial",
                precio: "180",
                imagen: "Brasil 2002 Mundial",
                talla: "L"
            }
        ];

        function cargarCamisetas() {
            subastasActivasPorDefecto.forEach(c => {
                crearSubastaHTML(c.nombre, c.precio, c.dias, c.imagen, c.talla);
            });
            subastasCerradasPorDefecto.forEach(c => {
                crearSubastaCerradaHTML(c.nombre, c.precio, c.imagen, c.talla);
            });
        }

        function mostrarForm() {
            const form = document.getElementById('formSubasta');
            form.style.display = form.style.display === 'none' ? 'block' : 'none';
        }

        function crearSubasta() {
            const nombre = document.getElementById('nombre').value;
            const precio = document.getElementById('precio').value;
            const dias = document.getElementById('dias').value;
            const talla = document.getElementById('talla').value;
            let imagen = document.getElementById('imagen').value;

            if (!imagen) {
                imagen = 'https://via.placeholder.com/300x250?text=Camiseta';
            }

            crearSubastaHTML(nombre, precio, dias, imagen, talla);

            document.getElementById('formSubasta').reset();
            document.getElementById('formSubasta').style.display = 'none';
        }

        function crearSubastaHTML(nombre, precio, dias, imagen, talla) {
            const card = `
                <div class="col-md-4 subasta-card" id="subasta-${subastaId}">
                    <div class="card h-100">
                        <img src="${imagen}" class="card-img-top" alt="${nombre}">
                        <div class="card-body">
                            <span class="badge badge-activa text-white mb-2">Activa</span>
                            <h5 class="card-title">${nombre}</h5>
                            <p class="card-text"><strong>Talla:</strong> ${talla}</p>
                            <p class="card-text precio-actual">Precio actual: ${precio}€</p>
                            <p class="card-text"><i class="far fa-clock"></i> Finaliza en: ${dias} días</p>
                            <a href="Puja.aspx?id=${subastaId}" class="btn btn-primary btn-sm me-2">
                                Pujar
                            </a>
                            <button class="btn btn-danger btn-sm cancelar-btn" style="display:${cancelarVisible ? 'inline-block' : 'none'};" onclick="cancelarSubasta(${subastaId})">
                                Cancelar
                            </button>
                        </div>
                    </div>
                </div>
            `;
            document.getElementById('listaActivas').insertAdjacentHTML('beforeend', card);
            subastaId++;
        }

        function crearSubastaCerradaHTML(nombre, precio, imagen, talla) {
            const card = `
                <div class="col-md-4 subasta-card">
                    <div class="card h-100">
                        <img src="${imagen}" class="card-img-top" alt="${nombre}">
                        <div class="card-body">
                            <span class="badge badge-cerrada text-white mb-2">Cerrada</span>
                            <h5 class="card-title">${nombre}</h5>
                            <p class="card-text"><strong>Talla:</strong> ${talla}</p>
                            <p class="card-text precio-actual">Precio final: ${precio}€</p>
                            <p class="card-text"><i class="far fa-calendar-times"></i> Finalizada</p>
                        </div>
                    </div>
                </div>
            `;
            document.getElementById('listaCerradas').insertAdjacentHTML('beforeend', card);
        }

        function toggleCancelar() {
            cancelarVisible = !cancelarVisible;
            const botones = document.querySelectorAll('.cancelar-btn');
            botones.forEach(boton => {
                boton.style.display = cancelarVisible ? 'inline-block' : 'none';
            });
        }

        function cancelarSubasta(id) {
            const subasta = document.getElementById(`subasta-${id}`);
            const badge = subasta.querySelector('.badge-activa');
            badge.classList.remove('badge-activa');
            badge.classList.add('badge-cerrada');
            badge.innerText = 'Cerrada';
            subasta.querySelector('.cancelar-btn').remove();
            document.getElementById('listaCerradas').appendChild(subasta);
        }

        function mostrarActivas() {
            document.getElementById('activas').style.display = 'block';
            document.getElementById('cerradas').style.display = 'none';
        }

        function mostrarCerradas() {
            document.getElementById('activas').style.display = 'none';
            document.getElementById('cerradas').style.display = 'block';
        }

        window.onload = function () {
            cargarCamisetas();
        };
    </script>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</form>
</body>
</html>
