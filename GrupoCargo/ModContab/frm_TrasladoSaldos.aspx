<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_TrasladoSaldos.aspx.cs" Inherits="GrupoCargo.ModContab.frm_TrasladoSaldos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server">
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
    </telerik:RadNotification>
    <h6 class="text-danger" id="hRuta">
        <asp:Label ID="lblLeyenda" runat="server"> </asp:Label>CONTABILIDAD / DOCUMENTO CIERRE CONTABLE</h6>
    <h3 class="encabezado" style="text-align: left">
        <asp:Label ID="lblTituloBandeja" runat="server">DOCUMENTO CIERRE CONTABLE</asp:Label>
    </h3>

     <div class="col-md-3 campoImportante">
        <div>
            <asp:Label ID="lblfechproc" Text="Fecha Proceso" runat="server" Width="250px" CssClass="text-left">
            </asp:Label>
        </div>
        <div class="col-md-3">
            <telerik:RadDatePicker ID="rdpFechaProceso" DateInput-DateFormat="dd/MM/yyyy" runat="server" 
                SkipMinMaxDateValidationOnServer="true" Width="250px" DateInput-EmptyMessage="DD/MM/YYYY"></telerik:RadDatePicker>
        </div>
    </div>
    <div style="padding-top: 20px">
        <div class="col-md-4" style="align-content: center">
        </div>
        <div class="col-md-4" style="align-content: center">
            <asp:Button ID="btnAceptar" runat="server" CssClass="btn btn-primary" Text="Realizar Traslado de Saldos" Width="100%" OnClick="btnAceptar_Click"/>
        </div>
        <div class="col-md-4" style="align-content: center">
        </div>
    </div>

</asp:Content>
