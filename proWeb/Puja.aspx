<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Puja.aspx.cs" Inherits="proWeb.Puja" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Pujar</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f0f2f5; }
        .container { max-width: 600px; margin-top: 50px; }
        .card-img-top { height: 300px; object-fit: cover; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
    
    <div class="container">
        <div class="card shadow">
            <asp:Image ID="imgCamiseta" runat="server" CssClass="card-img-top" />
            <div class="card-body">
                <h4 class="card-title">
                    <asp:Label ID="lblNombre" runat="server" />
                </h4>
                <asp:Label ID="lblUltimoPujador" runat="server" CssClass="h5 text-primary fw-bold mb-3 d-block" />
                <p><strong>Talla:</strong> <asp:Label ID="lblTalla" runat="server" /></p>
                <p><strong>Precio actual:</strong> <asp:Label ID="lblPrecio" runat="server" /> €</p>
                <p><strong>Tiempo restante:</strong> <asp:Label ID="lblTiempo" runat="server" /></p>

                <hr />

                <div class="mb-3">
                    <label for="txtPuja" class="form-label">Tu puja (€)</label>
                    <asp:TextBox ID="txtPuja" runat="server" CssClass="form-control" TextMode="Number" />
                </div>

                <asp:Label ID="lblError" runat="server" ForeColor="Red" CssClass="d-block mb-2" Visible="false" />

                <div id="lblAjaxMensaje" class="fw-bold mt-2" style="display: none;"></div>
                <button type="button" class="btn btn-success w-100" onclick="enviarPuja()">Confirmar Puja</button>
                <a href="Subasta.aspx" class="btn btn-secondary mt-2 w-100">Volver a Subastas</a>
            </div>
        </div>
    </div>

<script type="text/javascript">
    /*
    * Función llamada al hacer clic en el botón "Confirmar Puja".
    * Llama a PageMethods.EnviarPuja y gestiona la respuesta.
    */
    function enviarPuja() {
        const monto = document.getElementById('<%= txtPuja.ClientID %>').value;

        PageMethods.EnviarPuja(monto, function (response) {
            if (response.startsWith("ERROR:")) {
                mostrarMensaje(response.replace("ERROR:", ""), true);
            } else {
                mostrarMensaje("✅ Puja realizada correctamente", false);
                setTimeout(() => location.reload(), 1500);
            }
        }, function (err) {
            mostrarMensaje("❌ Error inesperado", true);
        });
    }

    /*
    * Muestra un mensaje al usuario dentro del div "lblAjaxMensaje".
    * Si es un error se muestra en rojo, si no, en verde.
    */
    function mostrarMensaje(texto, esError) {
        const lbl = document.getElementById('lblAjaxMensaje');
        lbl.textContent = texto;
        lbl.style.color = esError ? "red" : "green";
        lbl.style.display = "block";
    }
</script>

</asp:Content>
