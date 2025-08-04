<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmDocumentoContableCierre.aspx.cs" Inherits="GrupoCargo.ModContab.frmDocumentoContableCierre" %>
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
    <telerik:RadTicker ID="RadTicker" runat="server" AutoStart="true" Loop="true" Width="100%"
        LineDuration="8000" TickSpeed="10" Font-Italic="True" Font-Names="Arial, verdana" Font-Size="Large" ForeColor="#003366">
    </telerik:RadTicker>
    <div class="container">
        <%--PRIMER RENGLON--%>
        <div class="row">
            <div class="col-md-3 campoImportante">
                <asp:Label ID="lblFechaProceso" Text="Fecha proceso" runat="server" CssClass="text-left"></asp:Label>
                <telerik:RadDatePicker ID="rdpFechaProceso" SkipMinMaxDateValidationOnServer="true" Width="250px" Culture="English (United States)" runat="server"
                    DateInput-DateFormat="dd/MM/yyyy">
                </telerik:RadDatePicker>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblDocumento" Text="Documento" runat="server" Width="100%">
                </asp:Label>
                <telerik:RadComboBox ID="cboDocumento" runat="server" AppendDataBoundItems="true" Width="100%" AutoPostBack="true"
                    EnableLoadOnDemand="true" OnItemsRequested="cboDocumento_ItemsRequested"
                    OnSelectedIndexChanged="cboDocumento_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Numero" Text="Numero" runat="server" Width="100%">
                </asp:Label>
                <asp:TextBox ID="txtNumero" runat="server" CssClass="form-control" Width="100%">
                </asp:TextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblCuenta" Text="Cta inicial" runat="server" Width="100%">
                </asp:Label>
                <telerik:RadComboBox ID="cboCuentaIni" runat="server" AppendDataBoundItems="true" Width="100%" EnableLoadOnDemand="true" OnItemsRequested="cboCuentaIni_ItemsRequested">
                </telerik:RadComboBox>
            </div>
        </div>
        <%--SEGUNDO RENGLON--%>
        <div class="row">
            <div class="col-md-6">
                <asp:Label ID="lblCueFinal" Text="Cta final" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboCuentaFin" runat="server" AppendDataBoundItems="true" Width="100%" EnableLoadOnDemand="true" OnItemsRequested="cboCuentaFin_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-6">
                <asp:Label ID="lblCueCierre" Text="Cta cierre" runat="server" Width="100%">
                </asp:Label>
                <telerik:RadComboBox ID="cboCuentaCie" runat="server" AppendDataBoundItems="true" Width="100%" EnableLoadOnDemand="true" OnItemsRequested="cboCuentaCie_ItemsRequested">
                </telerik:RadComboBox>
            </div>
        </div>
        <%--BOTÓN GUARDAR--%>
        <div style="padding-top: 20px">
            <div class="col-md-4" style="align-content: center">
            </div>
            <div class="col-md-4" style="align-content: center">
                <asp:Button ID="btnAceptar" runat="server" CssClass="btn btn-primary" Text="Guardar" Width="100%" OnClick="btnAceptar_Click" />
            </div>
            <div class="col-md-4" style="align-content: center">
            </div>
        </div>
    </div>
</asp:Content>
