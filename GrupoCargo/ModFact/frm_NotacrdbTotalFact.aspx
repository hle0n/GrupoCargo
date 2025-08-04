<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_NotacrdbTotalFact.aspx.cs" Inherits="GrupoCargo.ModFact.frm_NotacrdbTotalFact" %>



<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Nota credito para reversar toda la factura" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">
        <div class="col-md-4">
            <asp:Table CssClass="table table-striped" runat="server">
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label4" Text="Dcto Nota:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboDOCNota" runat="server" AppendDataBoundItems="true" Width="200px" AutoPostBack="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350" OnSelectedIndexChanged="cboDOCNota_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label6" Text="Nro Nota:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="Num_Nota" MaxLength="8" runat="server" Width="200px" Font-Size="8pt">
                        </telerik:RadTextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label1" Text="Dcto Factura:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboDOCFact" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="Num_Factura" MaxLength="8" runat="server" Width="200px" Font-Size="8pt">
                        </telerik:RadTextBox>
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
                        <asp:Label ID="Label5" Text="Observacion:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="txtCausal" runat="server" Width="250px"></telerik:RadTextBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="lblRefac" Text="Factura DIAN > 3 dias" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:CheckBox ID="chkRefactura" runat="server" />
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label7" Text="Cruza Factura:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboCruza" runat="server" Width="200px" Font-Size="8pt" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" AppendDataBoundItems="true">
                            <Items>
                                <telerik:RadComboBoxItem runat="server" Text="NO" Value="N" />
                                <telerik:RadComboBoxItem runat="server" Text="SI" Value="S" />
                            </Items>
                        </telerik:RadComboBox>
                    </asp:TableCell>
                 </asp:TableRow>
            </asp:Table>
            
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Button ID="BtnGenerar" runat="server" Text="Generar Docuemnto" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGenerar_Click" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblseparador" runat="server" Text="" Width="15pt"></asp:Label>
        </div>
        <div class="col-md-3">
                <asp:Button ID="btnConsulta" runat="server" Text="Consultar Nota Credito - Debito" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="btnConsulta_Click" />
        </div>
    </div>
    <hr />
    <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
</asp:Content>

