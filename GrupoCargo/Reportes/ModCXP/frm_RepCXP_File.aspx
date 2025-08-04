<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_RepCXP_File.aspx.cs" Inherits="GrupoCargo.Reportes.ModCXP.frm_RepCXP_File" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       <%-- <rsweb:ReportViewer ID="ReportViewer2" runat="server"  BackColor="#E5F2F8" BorderColor="#A7D2E5" BorderWidth="1px" InternalBorderColor="167, 210, 229"  ></rsweb:ReportViewer>--%>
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
                <asp:ListItem Value="1">Movimiento de Obligaciones por Tercero</asp:ListItem>
                <asp:ListItem Selected="True" Value="2">Obligaciones por Cuenta y Linea</asp:ListItem>
                <%--<asp:ListItem Value="3">Movimiento de Obligaciones</asp:ListItem>--%>
            </asp:RadioButtonList>
        </div>
        <div class="col-md-4">
            <asp:Table CssClass="table table-striped" runat="server">
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label4" Text="Tercero:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboTercero" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label1" Text="Fecha de Corte:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaInicial" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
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
                        <asp:Label ID="Label3" Text="Cuenta Inical:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboCtaInicial" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label7" Text="Cuenta Final:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboctaFinal" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Button ID="BtnGenerar" runat="server" Text="Generar Reporte" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGenerar_Click" />
        </div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>
</asp:Content>
