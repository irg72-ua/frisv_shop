<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Puja.aspx.cs" Inherits="proWeb.Puja" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <title>Pujar</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f0f2f5; }
        .container { max-width: 600px; margin-top: 50px; }
        .card-img-top { height: 300px; object-fit: cover; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="card shadow">
                <img src="Camiseta Real Madrid" class="card-img-top" alt="Camiseta Real Madrid">
                <div class="card-body">
                    <h4 id="lblNombre" class="card-title">Camiseta Real Madrid 2022/23</h4>
                    <p><strong>Talla:</strong> M</p>
                    <p><strong>Precio actual:</strong> <span id="lblPrecio">85</span>€</p>
                    <p><strong>Tiempo restante:</strong> <span id="lblTiempo">3 días</span></p>

                    <hr />

                    <div class="mb-3">
                        <label for="puja" class="form-label">Tu puja (€)</label>
                        <input type="number" class="form-control" id="puja" min="1" placeholder="Introduce tu oferta" required />
                    </div>

                    <button type="button" class="btn btn-success w-100" onclick="realizarPuja()">Confirmar Puja</button>
                    <a href="Subasta.aspx" class="btn btn-secondary mt-2 w-100">Volver a Subastas</a>
                </div>
            </div>
        </div>
    </form>

    <script>
        function realizarPuja() {
            const puja = parseFloat(document.getElementById('puja').value);
            const precioActual = parseFloat(document.getElementById('lblPrecio').innerText);

            if (isNaN(puja) || puja <= 0) {
                alert("Por favor, introduce una puja válida.");
                return;
            }

            if (puja > precioActual) {
                alert("¡Puja realizada correctamente por " + puja.toFixed(2) + "€!");
                window.location.href = "Subasta.aspx";
            } else {
                alert("La puja debe ser mayor que el precio actual (" + precioActual.toFixed(2) + "€).");
            }
        }
    </script>
</body>
</html>
