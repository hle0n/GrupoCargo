<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_InterCompany.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_InterCompany" %>


<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="DOCUMENTO INTEREMPRESAS Y PRESTAMOS" CodigosGen="" />
    </div>
    <div class="row">
        <div class="col-md-3">
        <asp:Label ID="Label1" Text="Operacion:" runat="server" Width="130px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboOPERACION" MaxLength="2" runat="server" AppendDataBoundItems="true" DropDownWidth="300px" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." 
                OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboOPERACION_SelectedIndexChanged" Font-Size ="8pt" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" TabIndex="14" Width="200px"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Empresa Origen:" runat="server" Width="130px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboORIGEN" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="200px" DropDownWidth="300px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboORIGEN_ItemsRequested" Font-Size ="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Empresa Destino:" runat="server" Width="130px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDESTINO" runat="server" AppendDataBoundItems="true" Width="200px" DropDownWidth="300px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDESTINO_ItemsRequested"
                OnSelectedIndexChanged="cboDESTINO_SelectedIndexChanged" Font-Size ="8pt" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Banco Origen:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboBANCOORG" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="300pt" TabIndex="6">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Banco Destino:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboBANCODEST" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboBANCODEST_ItemsRequested" Font-Size="8pt" DropDownWidth="300pt" TabIndex="6">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Transaccion:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cboDolar" DropDownWidth="300px" Width="200px" Font-Size="8pt" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" AppendDataBoundItems="true">
                <Items>
                    <telerik:RadComboBoxItem runat="server" Text="Compra USD" Value="CU" />
                    <telerik:RadComboBoxItem runat="server" Text="Venta USD" Value="VU" />
                    <telerik:RadComboBoxItem runat="server" Text="Compra EUROS" Value="CE" />
                    <telerik:RadComboBoxItem runat="server" Text="Venta EUROS" Value="VE" />
                </Items>
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbltasa" Text="Moneda:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCURRENCY" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true" TabIndex="10">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbltasaneg" Text="Tasa Negociacion:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTASANEGOCIACION" runat="server" Value="0" Width="200px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbltasacump" Text="Tasa Cumplimiento" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTASACUMPLIMIENTO" runat="server" Value="0" Width="200px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Linea Maritima:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true"  Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Tercero:" runat="server" Width="130px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true"  Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="300pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblusd" Text="Valor USD" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnUSD" runat="server" Value="0" Width="200px" OnTextChanged="RtxnUSD_TextChanged" AutoPostBack="true"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Valor PESOS" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnPESOS" runat="server" Value="0" Width="200px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbldifer" Text="Diferencia" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnDIFERENCIA" runat="server" Value="0" Width="200px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="RTEFTE:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadComboBox ID="cboRTEFTE" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true"  EmptyMessage="Seleccione..." AutoPostBack="true" ItemType="input" DropDownWidth="350" Font-Size="8pt" TabIndex="22">
            </telerik:RadComboBox>
        </div>
   </div>
    <div>
        <asp:panel runat="server" Height="25pt"></asp:panel>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo Registro" CssClass="btn btn-primary" BackColor="#00869E" Width="250px" OnClick="btnNuevo_Click"/>
        </div>
        <div class="col-md-3">
            <asp:Button ID="btnSalvar" runat="server" Text="Salvar - Grabar" CssClass="btn btn-primary" Width="250px" BackColor="#00869E" OnClick="btnSalvar_Click"/>
        </div>
    </div>
    <div>
        <asp:panel runat="server" Height="25pt"></asp:panel>
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="false"></telerik:ReportViewer>
    </div>
    <div>
        <asp:panel runat="server" Height="25pt"></asp:panel>
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer2" runat="server" Visible="false"></telerik:ReportViewer>
    </div>
</asp:Content>
