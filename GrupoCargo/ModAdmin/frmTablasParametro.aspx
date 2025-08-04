<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmTablasParametro.aspx.cs" Inherits="GrupoCargo.ModAdmin.frmTablasParametro" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

      <link href="Content/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
                  <telerik:RadScriptManager runat="server" ID="RadScriptManager1">
            <Scripts>
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js" />
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js" />
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js" />
            </Scripts>
        </telerik:RadScriptManager>
    <div>
       <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" VisibleTitlebar="false">
    </telerik:RadNotification>
<%--    <h6 class="text-danger" id="hRuta" >ADMINISTRACIÓN / TABLAS ADMINISTRABLES / CONTROL DINÁMICO</h6>--%>
    <div class="container">
        <h3 class="encabezado">
            <asp:Label ID="lblTitle" runat="server"></asp:Label>
            <img src="../Images/Editar.png" /></h3>
        <div class="">
            <asp:ValidationSummary
                ID="vsAllFields"                
                runat="server"
                HeaderText=""
                CssClass="validationSummary"
                ShowSummary="false"
                ShowMessageBox="true"></asp:ValidationSummary>
        </div>
        <asp:PlaceHolder ID="placeHolderControl" runat="server"></asp:PlaceHolder>
        <div class="btn-block text-center" style="margin-top:20px">
            <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-lg btn-primary btn-block" Text="Guardar" OnClick="btnGuardar_Click"></asp:Button>            
        </div>
    </div>
    </div>
    </form>
</body>
</html>
