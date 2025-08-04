<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_ReimputarPeriodo.aspx.cs" Inherits="GrupoCargo.ModContab.frm_ReimputarPeriodo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500px">
    </telerik:RadNotification>
    <h6 class="text-danger" id="hRuta">
        <asp:Label ID="lblLeyenda" runat="server"></asp:Label></h6>
    <h3 class="encabezado">
        <asp:Label ID="lblTitulo" runat="server" Text=""></asp:Label></h3>
    <telerik:RadTicker ID="RadTickerBlo_Des" runat="server" AutoStart="true" Loop="true" Width="100%"
        LineDuration="8000" TickSpeed="10" Font-Italic="True" Font-Names="Arial, verdana" Font-Size="Large" ForeColor="#003366">
    </telerik:RadTicker>

    <div class="row">
            <div class="col-md-4">
            <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Horizontal">
                <asp:ListItem Value="1">Por Periodo</asp:ListItem>
                <asp:ListItem Value="2">Por año</asp:ListItem>
            </asp:RadioButtonList>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="lblfechproc" Text="Fecha Proceso" runat="server" Width="250px" CssClass="text-left">
            </asp:Label>
            <telerik:RadDatePicker ID="rdpFechaProceso" DateInput-DateFormat="dd/MM/yyyy" runat="server" 
                SkipMinMaxDateValidationOnServer="true" Width="250px" DateInput-EmptyMessage="DD/MM/YYYY">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Cta Contable:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCuenta" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCuenta_ItemsRequested" Font-Size ="8pt">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3" style="margin-top: 16px">
            <asp:Button ID="btnGuardar" runat="server" Text="Reimputar..." CssClass="btn btn-primary" Width="100%" OnClick="btnGuardar_Click"/>
        </div>
    </div>

    <div class="progress" style="height:30px">
        <div class="progress-bar progress-bar-striped bg-info" id="barra" role="progressbar" style="width: 0%" aria-valuenow="50" valuenow="50" aria-valuemin="0" aria-valuemax="100"></div>
    </div>

    <script>
        $("#btnGuardar").click(function(){
            var progreso = 0;
            var intervalo = setInterval(function () {
                progreso = progreso + 50;
                $("#barra").css("width", progreso + "%").attr("aria-valuenow", progreso).text(progreso + "%");
                if (progreso >= 100){
                    clearInterval(intervalo);
                }
            }, 100);
        });
    </script>
 </asp:Content>
