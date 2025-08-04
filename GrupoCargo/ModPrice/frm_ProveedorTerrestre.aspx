<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_ProveedorTerrestre.aspx.cs" Inherits="GrupoCargo.ModPrice.frm_ProveedorTerrestre" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
    </telerik:RadNotification>
    <h3 class="encabezado">
        <asp:Label ID="lblTitulo" runat="server" Text="Recaudo Recibos de Caja"></asp:Label>
    </h3>
    <asp:Panel runat="server" Height="15px"></asp:Panel> 
    <div class="row">
        <div class="col-md-3">
            <telerik:RadLabel ID="RadLabel47" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
            <asp:Button ID="btnAdicionaReg" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Adicionar Registro..." OnClick="btnAdicionaReg_Click"  Width ="250px" />
        </div>
    </div>
</asp:Content>

