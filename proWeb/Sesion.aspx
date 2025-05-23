<%@ Page Title="Sesion" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="Sesion.aspx.cs" Inherits="proWeb.Sesion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            background-color: #f2f2f2;
        }

        .login-container {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            padding: 20px;
        }

        .login-box {
            background-color: white;
            padding: 30px 40px;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0, 0, 0, 0.1);
            width: 500px;
            text-align: center;
        }

        .login-box h1 {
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
            background-color: #005a99;
        }

        .error-message {
            color: red;
            margin-top: 10px;
            display: block;
        }

        .password-wrapper {
            position: relative;
        }

        .toggle-password {
            position: absolute;
            top: 50%;
            right: 10px;
            transform: translateY(-50%);
            background: none;
            border: none;
            cursor: pointer;
            color: #007acc;
            font-weight: bold;
            padding: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container">
        <asp:Panel ID="pnlLogin" runat="server" CssClass="login-box">
            <h1>Iniciar Sesión</h1>

            <div class="form-group">
                <label for="txtCorreo">Correo:</label>
                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" ClientIDMode="Static" TextMode="Email" />
                <asp:RequiredFieldValidator
                    ID="UserNameReq"
                    runat="server"
                    ControlToValidate="txtCorreo"
                    ErrorMessage="Introduce el usuario"
                    ForeColor="Red"
                    Display="Dynamic" 
                    TextMode="Email"/>
            </div>

            <div class="form-group">
                <label for="txtContrasena">Contraseña:</label>
                <div class="password-wrapper">
                    <asp:TextBox
                        ID="txtContrasena"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        ClientIDMode="Static"
                        Placeholder="Introduce tu contraseña" />
                    <button type="button" id="btnTogglePassword" class="toggle-password">Mostrar</button>
                </div>
                <asp:RequiredFieldValidator
                    ID="PasswordReq"
                    runat="server"
                    ControlToValidate="txtContrasena"
                    ErrorMessage="Introduce el password"
                    ForeColor="Red"
                    Display="Dynamic" />
            </div>

            <asp:Button
                ID="btnIniciarSesion"
                runat="server"
                Text="Iniciar Sesión"
                CssClass="btn-primary"
                OnClick="btnIniciarSesion_Click" />

            <asp:Label
                ID="lblError"
                runat="server"
                CssClass="error-message"
                Text=""
                Visible="true" />
            <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="~/Registro.aspx" CssClass="login-link">
                 ¿No tienes cuenta? Regrístate
             </asp:HyperLink>
        </asp:Panel>
    </div>

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            function toggleVisibility(btnId, inputId) {
                const btn = document.getElementById(btnId);
                const input = document.getElementById(inputId);
                if (!btn || !input) return;

                btn.addEventListener('click', function () {
                    const isHidden = input.type === 'password';
                    input.type = isHidden ? 'text' : 'password';
                    btn.textContent = isHidden ? 'Ocultar' : 'Mostrar';
                });
            }

            toggleVisibility('btnTogglePassword', 'txtContrasena');
        });
    </script>
</asp:Content>
