<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_ReportBancos.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_ReportBancos" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CONSULTAR E IMPRIMIR DOCUMENTOS DE PAGOS Y RECAUDOS" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">
        <div class="col-md-4">
            <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Vertical">
                <asp:ListItem Value="1">Imprimir Cheque</asp:ListItem>
                <asp:ListItem Selected="True" Value="2">Imprimir Recibo de Caja</asp:ListItem>
                <asp:ListItem Value="3">Reporte Programacion de Pagos</asp:ListItem>
                <asp:ListItem Value="4">Listado de Recaudos por periodo </asp:ListItem>
                <asp:ListItem Value="5">Documento contable </asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-md-4">
            <asp:Table CssClass="table table-striped" runat="server">
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label4" Text="Documento:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label6" Text="Consecutivo:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="RtxtNUM_FAC" MaxLength="8" runat="server" Width="200px" Font-Size="8pt">
                        </telerik:RadTextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label2" Text="Banco:" runat="server" Width="60px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboBanco" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label5" Text="Linea:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label3" Text="Fecha Inical:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaInicial" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label7" Text="Fecha Final:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaFinal" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Button ID="BtnGenerar" runat="server" Text="Generar Reporte" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGenerar_Click" />
        </div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>
</asp:Content>
