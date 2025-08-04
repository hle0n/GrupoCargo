<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmDIAN660.aspx.cs" Inherits="GrupoCargo.ModDocu.frmDIAN660" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="DOCUMENTO OTM DIAN 660" CodigosGen="" />
    </div>
    <div class="row">
        <div class="col-md-4">
            <asp:Table runat="server">
                
                <asp:TableRow>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label14" Text="Bill of Lading:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboBL" runat="server" AppendDataBoundItems="true" DropDownWidth="250px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboBL_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label3" Text="Transportador:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboTransport" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label4" Text="Codiigo 1165:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:TextBox ID="Txt1165" Text="1165" runat="server" Width="200px" Font-Size="9pt"></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label1" Text="Deposito/Z.Franca:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboDeposito" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label2" Text=" FOB:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadNumericTextBox ID="rdnFOB" runat="server" Value="0" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label5" Text="Fecha 1165:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadDatePicker ID="Rdfecha" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label6" Text="Aduana Origen:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboAduanOrg" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label7" Text="Aduana Destino:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboAduanDst" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label8" Text="Consecutivo Agen.:" runat="server" Width="130px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:TextBox ID="txtConsecAge" runat="server" Width="200px" Font-Size="9pt"></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label10" Text="Oper. Multimodal:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboOperadorTran" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <asp:Label ID="Label9" Text="UsuarioDIAN:" runat="server" Width="100px" Font-Size="9pt"></asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                        <telerik:RadComboBox ID="XcboUsuarioDIAN" runat="server" AppendDataBoundItems="true" DropDownWidth="450px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="22pt">
                        <asp:Button ID="btnGenerar" runat="server" Text="Generar Documento..." OnClick="btnGenerar_Click" />
                    </asp:TableCell>
                    <asp:TableCell Height="22pt">
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </div>
    </div>
</asp:Content>
