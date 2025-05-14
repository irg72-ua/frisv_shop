
<%@ Page Title="Sesion" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="Sesion.aspx.cs" Inherits="proWeb.Sesion" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
    margin: 0;
    padding: 0;
    height: 100vh;
    font-family: Arial, sans-serif;
    background-color: #f2f2f2;
}

.login-container {
    display: flex;
    justify-content: center;
    align-items: center;
    height: 110vh;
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
    margin-bottom: 20px;
}

.login-box input[type="text"],
.login-box input[type="password"] {
    width: 100%;
    padding: 10px;
    margin-top: 8px;
    margin-bottom: 16px;
    border: 1px solid #ccc;
    border-radius: 5px;
}

.login-box input[type="submit"],
.login-box button {
    width: 100%;
    padding: 10px;
    background-color: #007acc;
    color: white;
    border: none;
    border-radius: 5px;
    cursor: pointer;
}

.login-box input[type="submit"]:hover {
    background-color: #005a99;
}
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container">
        <asp:Panel ID="pnlLogin" runat="server" CssClass="login-box">
            <h1>Iniciar Sesión</h1>

            <!-- ValidationSummary opcional -->
            <asp:ValidationSummary
                ID="valSummary"
                runat="server"
                ForeColor="Red"
                HeaderText="Corrige estos errores:"
                DisplayMode="BulletList" />

            <asp:Label ID="Label1" runat="server" Text="Correo:"></asp:Label>
            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator
                ID="UserNameReq"
                runat="server"
                ControlToValidate="txtCorreo"
                ErrorMessage="Introduce el usuario!!"
                ForeColor="Red"
                Display="Dynamic" />
            <br />

            <asp:Label ID="Label2" runat="server" Text="Contraseña:"></asp:Label>
            <asp:TextBox
                ID="txtContrasena"
                runat="server"
                TextMode="Password"
                CssClass="form-control" />
            <asp:RequiredFieldValidator
                ID="PasswordReq"
                runat="server"
                ControlToValidate="txtContrasena"
                ErrorMessage="Introduce el password!!"
                ForeColor="Red"
                Display="Dynamic" />
            <br />

            <asp:Button
                ID="btnIniciarSesion"
                runat="server"
                Text="Iniciar Sesión"
                CssClass="btn btn-primary"
                OnClick="btnIniciarSesion_Click" />

            <div class="error-message">
                <!-- Lo dejamos Visible=true pero con Text vacío -->
                <asp:Label
                    ID="lblError"
                    runat="server"
                    ForeColor="Red"
                    Text=""
                    Visible="true"></asp:Label>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
