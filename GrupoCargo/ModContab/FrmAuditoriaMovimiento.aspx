<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmAuditoriaMovimiento.aspx.cs" Inherits="GrupoCargo.ModContab.FrmAuditoriaMovimiento" %>
<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500px">
    </telerik:RadNotification>
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Auditoria de Documentos" CodigosGen="" />
    </div>
    <h6 class="text-danger" id="hRuta">
        <asp:Label ID="lblLeyenda" runat="server"></asp:Label></h6>
    <telerik:RadTicker ID="RadTickerAudi" runat="server" AutoStart="true" Loop="true" Width="100%"
        LineDuration="8000" TickSpeed="10" Font-Italic="True" Font-Names="Arial, verdana" Font-Size="Large" ForeColor="#003366">
    </telerik:RadTicker>
    <asp:HiddenField ID="hdfempresa" runat="server" />
    <asp:HiddenField ID="hdfusuario" runat="server" />

    <div class="row">
        <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Horizontal">
            <asp:ListItem Value="1">Auditoria de Movimientos</asp:ListItem>
            <asp:ListItem Value="2">Auditoria de Consecutivos</asp:ListItem>
        </asp:RadioButtonList>
    </div>

    <div class="row">
        <div class="col-md-3 campoImportante">
            <div>
                <asp:Label ID="lblfechproc" Text="Fecha Proceso" runat="server" Width="250px" CssClass="text-left">
                </asp:Label>
            </div>
            <div class="col-md-3">
                <telerik:RadDatePicker ID="rdpFechaProceso" DateInput-DateFormat="dd/MM/yyyy" runat="server"
                    SkipMinMaxDateValidationOnServer="true" Width="250px" DateInput-EmptyMessage="DD/MM/YYYY">
                </telerik:RadDatePicker>
            </div>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbldocumento" Text="Documento Desde" runat="server" Width="100%">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cbodocumento" Width="100%" EnableLoadOnDemand="true" MarkFirstMatch="true" AutoPostBack="false"
                EmptyMessage="Seleccione el código de ítem" OnItemsRequested="cbodocumento_ItemsRequested">
            </telerik:RadComboBox>
            <asp:HiddenField ID="hdfdocdesde" runat="server" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbldocuhasta" Text="Documento Hasta" runat="server" Width="100%">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cbodocuHasta" Width="100%" EnableLoadOnDemand="true" MarkFirstMatch="true" AutoPostBack="false"
                EmptyMessage="Seleccione el código de ítem" OnItemsRequested="cbodocuHasta_ItemsRequested" >
            </telerik:RadComboBox>
            <asp:HiddenField ID="hdfdocuhasta" runat="server" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblOrden" Text="Filtrar por" runat="server" Width="100%">
            </asp:Label>
            <telerik:RadButton ID="rbtMes" runat="server" GroupName="StandardButton" ToggleType="Radio" ButtonType="ToggleButton" Text="Mensual" Checked="true" AutoPostBack="false">
            </telerik:RadButton>
            <telerik:RadButton ID="rbtAnual" runat="server" GroupName="StandardButton" ToggleType="Radio" ButtonType="ToggleButton" Text="Anual" Checked="false" AutoPostBack="false">
            </telerik:RadButton>
        </div>
    </div>
    <%--SEGUNDO RENGLON--%>
    <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-3" style="margin-top: 20px">
            <asp:Button ID="btnGuardar" runat="server" Text="Generar Auditoria" CssClass="btn btn-primary" Width="100%" OnClick="btnGuardar_Click"/>
        </div>
        <div class="col-md-3" style="margin-top: 20px">
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-primary" Width="100%" OnClick="btnCancelar_Click"/>
        </div>
    </div>

    <div>
        <asp:Panel ID="Panel2" runat="server" Height="15pt"></asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="true" AllowSorting="true" OnNeedDataSource="RdDetalle_NeedDataSource">
             <ExportSettings>
                <Excel/>
            </ExportSettings>
            <MasterTableView CommandItemDisplay="Top" Font-Names="verdana" Font-Size="9px">
                <CommandItemSettings ShowExportToExcelButton="true" ShowAddNewRecordButton="false" ShowRefreshButton="false" />
            </MasterTableView>
        </telerik:RadGrid>
    </div>
</asp:Content>
