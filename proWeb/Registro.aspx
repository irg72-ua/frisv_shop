<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="proWeb.Registro" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .register-container {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            font-family: Arial, sans-serif;
            background-color: #f2f2f2;
            padding: 20px;
        }
        .register-box {
            background-color: white;
            padding: 30px 40px;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0, 0, 0, 0.1);
            width: 500px;
            text-align: center;
        }
        .register-box h1 {
            margin-bottom: 25px;
            color: #333;
        }
        .form-group {
            margin-bottom: 15px;
            text-align: left;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            color: #666;
        }
        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-sizing: border-box;
        }
        .btn-primary {
            width: 100%;
            padding: 12px;
            background-color: #007acc;
            border: none;
            border-radius: 4px;
            color: white;
            font-size: 16px;
            cursor: pointer;
            margin-top: 15px;
        }
        .btn-primary:hover {
            background-color: #005c99;
        }
        .login-link {
            margin-top: 20px;
            display: block;
            color: #666;
        }
        .error-message {
            color: red;
            margin-top: 10px;
            display: block;
        }
        .success-message {
            color: #28a745;
            margin-top: 10px;
            display: block;
            font-weight: bold;
        }
        
        /* Estilos para el modal de éxito */
        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5);
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 1000;
        }
        .modal-content {
            background-color: white;
            padding: 30px;
            border-radius: 10px;
            text-align: center;
            box-shadow: 0 0 20px rgba(0, 0, 0, 0.3);
            max-width: 400px;
            width: 90%;
        }
        .modal-icon {
            font-size: 48px;
            color: #28a745;
            margin-bottom: 15px;
        }
        .modal-title {
            color: #333;
            margin-bottom: 10px;
            font-size: 24px;
        }
        .modal-message {
            color: #666;
            margin-bottom: 20px;
            font-size: 16px;
        }
        .btn-continue {
            background-color: #28a745;
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-size: 16px;
            cursor: pointer;
            transition: background-color 0.3s;
        }
        .btn-continue:hover {
            background-color: #218838;
        }
    </style>
    
    <script type="text/javascript">
        function mostrarModalExito() {
            document.getElementById('modalExito').style.display = 'flex';
        }

        function continuarASesion() {
            window.location.href = 'Sesion.aspx?registroExitoso=true';
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="register-container">
        <asp:Panel ID="pnlRegister" runat="server" CssClass="register-box">
            <h1>Registro de Usuario</h1>
            
            <div class="form-group">
                <label>Correo electrónico:</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Contraseña:</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Confirmar Contraseña:</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Nombre de usuario:</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Dirección:</label>
                <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <asp:Button ID="btnRegistrar" runat="server" Text="Registrarse" 
                CssClass="btn-primary" OnClick="btnRegistrar_Click" />
            
            <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="~/Sesion.aspx" CssClass="login-link">
                ¿Ya tienes cuenta? Inicia Sesión
            </asp:HyperLink>
            
            <asp:Label ID="lblError" runat="server" CssClass="error-message" 
                Visible="false" ForeColor="Red" />
        </asp:Panel>
    </div>
    
    <!-- Modal de éxito -->
    <div id="modalExito" class="modal-overlay" style="display: none;">
        <div class="modal-content">
            <div class="modal-icon">✓</div>
            <h2 class="modal-title">¡Registro Exitoso!</h2>
            <p class="modal-message">Tu cuenta ha sido creada correctamente.</p>
            <p class="modal-message">Ya puedes iniciar sesión con tus credenciales.</p>
            <button type="button" class="btn-continue" onclick="continuarASesion()">
                Continuar al Login
            </button>
        </div>
    </div>
</asp:Content>