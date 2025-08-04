<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_ClonarCotizacion.aspx.cs" Inherits="GrupoCargo.ModFact.frm_ClonarCotizacion" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Panel3" runat="server" Height="35px" BackColor="#006699" HorizontalAlign="Center">
        <asp:Label ID="lblTitulo" runat="server" Text="       CLONAR COTIZACION" ForeColor="White" Font-Bold="true" Font-Size="18px"></asp:Label>
    </asp:Panel>
    <div class="row">
        <div class="col-md-3" runat="server">
            <asp:Label ID="label1" runat="server" Text="Numero de cotizacion"></asp:Label>
            <asp:TextBox ID="txtNumero" runat="server" CssClass="form-control">
            </asp:TextBox>
        </div>
        <div class="col-md-3">
            <asp:Panel ID="Panel1" runat="server" Height="20px"></asp:Panel>
            <asp:Button ID="BtnBuscar" runat="server" CssClass="btn btn-info" Text="Buscar cotizacion..." OnClick="BtnBuscar_Click"/>
        </div>
        <div class="col-md-3">
        </div>
        <div class="col-md-3">
        </div>
    </div>

    <div class="row">
        <div class="col-md-3">
            <telerik:RadLabel ID="RadLabel29" runat="server" Text="Buscar Cliente" Font-Size="10pt" Width="135px"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboCuentaCrm" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCuentaCrm_ItemsRequested"
                OnSelectedIndexChanged="cboCuentaCrm_SelectedIndexChanged" Font-Size="11px" Width="250px" AutoPostBack="true"  CssClass="form-control">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <telerik:RadLabel ID="RadLabel33" runat="server" Text="Contacto" Font-Size="10pt" ></telerik:RadLabel>
            <asp:TextBox ID="txtContacto" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-3">
            <telerik:RadLabel ID="RadLabel34" runat="server" Text="Email Cliente" Font-Size="10pt"></telerik:RadLabel>
            <asp:TextBox ID="txtEmailCli" runat="server" Width="250px" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="col-md-3" runat="server">
            <asp:Panel ID="Panel2" runat="server" Height="20px"></asp:Panel>
            <asp:Button ID="btnClonar" runat="server" CssClass="btn btn-info"  Text="Realizar la Clonacion..." OnClick="btnClonar_Click"/>
        </div>
    </div>

    <div>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" ShowParameterPrompts="false"></rsweb:ReportViewer>
    </div>
    <div>
        <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
            EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
        </telerik:RadNotification>
    </div>
</asp:Content>
