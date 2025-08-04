<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_AnulaDctos.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_AnulaDctos" %>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="PROCESO DE ANULACION DE DOCUMENTOS" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">
        <div class="col-md-4">
            <asp:RadioButtonList ID="RdOperacion" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Vertical">
                <asp:ListItem Selected="True" Value="1">Anular Documento</asp:ListItem>
                <asp:ListItem Value="2">Eliminar Documento</asp:ListItem>
            </asp:RadioButtonList>
        </div>
    </div>
    <div class="row">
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
                        <asp:Label ID="TxtNumero" Text="Consecutivo:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="RtxtNumero" runat="server"></telerik:RadTextBox>
                    </asp:TableCell>
                 </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label3" Text="Fecha Dcto:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaInicial" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label1" Text="Observacion:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="txtCausal" runat="server" Width="250px"></telerik:RadTextBox>
                    </asp:TableCell>
                 </asp:TableRow>
            </asp:Table>
            <asp:Button ID="BtnGenerar" runat="server" Text="Ejecutar Proceso " CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGenerar_Click" />
        </div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>

    <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>
</asp:Content>
