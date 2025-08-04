<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmConsultaCntrs.aspx.cs" Inherits="GrupoCargo.ModLogi.frmConsultaCntrs" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Programar pago a proveedores" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div class="form-group col-md-12">
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label2" Text="Fecha inicial:" runat="server" Width="60px" Font-Size="8pt" ></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadDatePicker ID="RdFechaIni" runat="server" Width="130px" TabIndex="3"></telerik:RadDatePicker>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label5" Text="Fecha final:" runat="server" Width="50px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadDatePicker ID="RdFechaFin" runat="server" Width="130px" TabIndex="3"></telerik:RadDatePicker>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label14" Text="Movimiento:" runat="server" Width="80px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadComboBox ID="cboMovimiento" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="8pt" DropDownWidth="300pt" TabIndex="6">
                    </telerik:RadComboBox>
                </asp:TableCell>
            </asp:TableRow>
         </asp:Table>
    </div>
    <div>
        <asp:Button ID="btnGenerar" runat="server" Text="Consultar ..." BackColor="#0066CC" ForeColor="White" OnClick="btnGenerar_Click" Width="200px"/>
    </div>
    <div>
       <%-- <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>--%>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server"></rsweb:ReportViewer>
    </div>
</asp:Content>
