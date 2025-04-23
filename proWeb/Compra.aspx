<%@ Page Title="Detalle Producto" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .product-detail-container {
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 40px;
        }
        .product-images {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 10px;
        }
        .product-info {
            padding: 20px;
            background: #f8f9fa;
            border-radius: 8px;
        }
        .price-tag {
            color: #d32f2f;
            font-size: 2em;
            margin: 15px 0;
            font-weight: 700;
        }
        .size-selector {
            margin: 20px 0;
        }
        .size-option {
            display: inline-block;
            padding: 10px 15px;
            margin: 5px;
            border: 1px solid #ccc;
            cursor: pointer;
            border-radius: 4px;
            transition: all 0.3s ease;
        }
        .size-option.selected {
            background: #007bff;
            color: white;
            border-color: #007bff;
        }
        .quantity-selector {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 20px 0;
        }
        .quantity-btn {
            width: 35px;
            height: 35px;
            border: 1px solid #ddd;
            background: #f8f9fa;
            cursor: pointer;
            border-radius: 4px;
            font-size: 1.2em;
        }
        .quantity-value {
            width: 50px;
            text-align: center;
            padding: 5px;
            border: 1px solid #ddd;
        }
        .details-section {
            margin: 30px 0;
            border-top: 1px solid #eee;
            padding-top: 20px;
        }
        .benefit-item {
            margin: 15px 0;
            padding: 10px;
            background: #fff;
            border-radius: 4px;
        }
        .payment-info {
            background: #fff3e0;
            padding: 15px;
            border-radius: 4px;
            margin: 20px 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-detail-container">
        <!-- Galería de imágenes -->
        <div class="product-images">
            <asp:Image ID="imgMain" runat="server" ImageUrl="~/images/camiseta-front.jpg" 
                Width="100%" CssClass="main-image"/>
            <asp:Image ID="imgBack" runat="server" ImageUrl="~/images/camiseta-back.jpg" 
                Width="100%"/>
            <asp:Image ID="imgDetail" runat="server" ImageUrl="~/images/camiseta-detail.jpg" 
                Width="100%"/>
        </div>

        <!-- Información del producto -->
        <div class="product-info">
            <h1>CAMISETA ADIDAS REAL MADRID TEKA EDICIÓN ESPECIAL 1999-2000</h1>
            <div class="price-tag">109,99 €</div>

            <!-- Selector de talla -->
            <div class="size-selector">
                <h3>Talla</h3>
                <div>
                    <span class="size-option">S</span>
                    <span class="size-option">M</span>
                    <span class="size-option">L</span>
                    <span class="size-option">XL</span>
                </div>
            </div>

            <!-- Selector de cantidad -->
            <div class="quantity-selector">
                <h3>Cantidad</h3>
                <div class="quantity-controls">
                    <button type="button" class="quantity-btn">-</button>
                    <input type="text" class="quantity-value" value="1" readonly>
                    <button type="button" class="quantity-btn">+</button>
                </div>
            </div>

            <!-- Botón de compra -->
            <asp:Button runat="server" Text="Añadir a la cesta" 
                CssClass="btn btn-primary" style="width: 100%; padding: 15px; font-size: 1.2em;"/>

            <!-- Detalles destacados -->
            <div class="details-section">
                <div class="benefit-item">
                    <strong>Canjear hasta 330 Member Points</strong><br>
                    <small>¿Qué es esto de member?</small>
                </div>
                <div class="benefit-item">
                    <strong>Producto excluido de promociones</strong><br>
                    <small>No se aplican promociones adicionales</small>
                </div>
                <div class="benefit-item">
                    <strong>Envío gratis a España Peninsular</strong><br>
                    <small>Recíbelo sin gastos de envío</small>
                </div>
                <div class="benefit-item">
                    <strong>Disponibilidad en tienda</strong><br>
                    <small>Consulta disponibilidad en tu tienda</small>
                </div>
                <div class="benefit-item">
                    <strong>Devolución gratuita</strong><br>
                    <small>14 días para devolución o cambio</small>
                </div>
            </div>

            <!-- Información de pago -->
            <div class="payment-info">
                <strong>Paga en 3 plazos de 6,35 € sin intereses (0% TAE)</strong><br>
                <a href="#">Más información</a>
            </div>
        </div>
    </div>

    <script>
        // JavaScript para interactividad básica
        document.querySelectorAll('.size-option').forEach(option => {
            option.addEventListener('click', function() {
                document.querySelectorAll('.size-option').forEach(opt => opt.classList.remove('selected'));
                this.classList.add('selected');
            });
        });

        document.querySelectorAll('.quantity-btn').forEach(btn => {
            btn.addEventListener('click', function() {
                const input = document.querySelector('.quantity-value');
                let value = parseInt(input.value);
                
                if(this.textContent === '+' && value < 5) {
                    input.value = value + 1;
                } else if(this.textContent === '-' && value > 1) {
                    input.value = value - 1;
                }
            });
        });
    </script>
</asp:Content>