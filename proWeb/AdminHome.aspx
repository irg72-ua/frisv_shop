<%@ Page Title="Panel de Administración" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="proWeb.AdminHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Estilo general del panel de administración */
        .admin-container {
            max-width: 800px;
            margin: 30px auto;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 5px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }
        .email-form {
            margin-bottom: 20px;
        }
        .email-textarea {
            width: 100%;
            height: 200px;
            padding: 10px;
            margin-bottom: 10px;
            border: 1px solid #ddd;
            border-radius: 4px;
        }
        .btn-send {
            background-color: #28a745;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }
        .status-message {
            margin-top: 15px;
            padding: 10px;
            border-radius: 4px;
        }
        .success {
            background-color: #d4edda;
            color: #155724;
        }
        .error {
            background-color: #f8d7da;
            color: #721c24;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="admin-container">
        <h2>Envío Masivo de Emails</h2>
        
        <!-- Área para redactar el mensaje -->
        <div class="email-form">
            <h3>Redactar Mensaje:</h3>
            <asp:TextBox ID="txtEmailContent" runat="server" TextMode="MultiLine" CssClass="email-textarea" 
                placeholder="Escribe aquí el mensaje que se enviará a todos los clientes..."></asp:TextBox>
            <asp:Button ID="btnSendEmails" runat="server" Text="Enviar a todos los clientes" CssClass="btn-send" OnClick="btnSendEmails_Click" />
        </div>

        <!-- Panel para mostrar mensajes de estado -->
        <asp:Panel ID="pnlStatus" runat="server" Visible="false" CssClass="status-message">
            <asp:Label ID="lblStatus" runat="server"></asp:Label>
        </asp:Panel>
        
        <!-- Estadísticas informativas -->
        <div class="stats">
            <h3>Estadísticas:</h3>
            <p>Total de clientes registrados: <asp:Label ID="lblTotalUsers" runat="server" Font-Bold="true"></asp:Label></p>
            <p>El mensaje se enviará a: <asp:Label ID="lblEmailsToSend" runat="server" Font-Bold="true"></asp:Label> direcciones de email</p>
        </div>
    </div>
</asp:Content>
