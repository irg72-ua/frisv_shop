<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs" Inherits="proWeb.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .perfil-container {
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
    </style>
<div class="perfil-container">
    <asp:Panel ID="Panel1" runat="server" CssClass="register-box">
      <h1>Perfil de Usuario</h1>

      <div class="form-group">
        <label for="txtEmail">Correo electrónico:</label>
        <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Email"></asp:TextBox>
      </div>

      <div class="form-group">
        <label for="txtUsername">Nombre de usuario:</label>
        <asp:TextBox ID="txtUsername" runat="server" ClientIDMode="Static" CssClass="form-control"></asp:TextBox>
      </div>

      <div class="form-group">
        <label for="txtDireccion">Dirección:</label>
        <asp:TextBox ID="txtDireccion" runat="server" ClientIDMode="Static" CssClass="form-control"></asp:TextBox>
      </div>

      <div class="form-group" style="position:relative;">
        <label for="txtPassword">Nueva Contraseña:</label>
        <asp:TextBox ID="txtPassword" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Password" Placeholder="Dejar vacío para conservar"></asp:TextBox>
        <button type="button" id="btnTogglePassword" class="toggle-password" style="position:absolute; right:10px; top:32px; background:none; border:none; cursor:pointer;">Mostrar</button>
      </div>

      <div class="form-group" style="position:relative;">
        <label for="txtConfirmPassword">Confirmar Contraseña:</label>
        <asp:TextBox ID="txtConfirmPassword" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Password" Placeholder="Repite nueva contraseña"></asp:TextBox>
        <button type="button" id="btnToggleConfirm" class="toggle-password" style="position:absolute; right:10px; top:32px; background:none; border:none; cursor:pointer;">Mostrar</button>
      </div>

      <asp:Button ID="Button1" runat="server" Text="Actualizar Perfil" CssClass="btn-primary" OnClick="btnActualizar_Click" />
      <asp:Label ID="lblStatus" runat="server" CssClass="status-message" Visible="false" ForeColor="Green" />
      <asp:Label ID="lblError" runat="server" CssClass="error-message" Visible="false" ForeColor="Red" />
    </asp:Panel>
  </div>

   <script type="text/javascript">
       // Esperar a que el DOM esté completamente cargado
       document.addEventListener('DOMContentLoaded', function () {
           /**
            * toggleVisibility:
            *  - btnId: ID del botón que hará toggle
            *  - inputId: ID del campo input de contraseña
            *  Esta función alterna el tipo del input entre 'password' y 'text',
            *  y actualiza el texto del botón.
            */
           function toggleVisibility(btnId, inputId) {
               var btn = document.getElementById(btnId);
               var input = document.getElementById(inputId);
               btn.addEventListener('click', function () {
                   if (input.type === 'password') {
                       // Si está oculto, mostrarlo
                       input.type = 'text';
                       btn.textContent = 'Ocultar';
                   } else {
                       // Si está visible, ocultarlo
                       input.type = 'password';
                       btn.textContent = 'Mostrar';
                   }
               });
           }

           // Inicializar toggle para ambos campos de contraseña
           toggleVisibility('btnTogglePassword', 'txtPassword');
           toggleVisibility('btnToggleConfirm', 'txtConfirmPassword');
       });
  </script>
</asp:Content>
