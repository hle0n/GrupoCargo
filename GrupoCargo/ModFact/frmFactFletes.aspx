<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmFactFletes.aspx.cs" Inherits="GrupoCargo.ModFact.frmFactFletes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Facturacion de fletes" llave="DOCUMENTO,NUM_FAC" selectquery="TERCERO,FILE_NUM,DOCUMENTO,NUM_FAC" CodigosGen="028" FechaProceso="FECH_FAC;DOCUMENTO"  CamposRequerid="SUCUR_CLIE" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Factura USD ?:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOLARES" runat="server" AppendDataBoundItems="true"  Width="270px"   Font-Size="8pt"  AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Documento:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDOCUMENTO_ItemsRequested"  Font-Size="8pt" AutoPostBack="true" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Consecutivo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_FAC" runat="server"  Width="270px"  ReadOnly="true" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Tercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" AutoPostBack="true" DropDownWidth="300pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Sucursal:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUCUR_CLIE" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione...">
            </telerik:RadComboBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Moneda:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCURRENCY" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cboCURRENCY_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Tasa:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true"  >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="No. FILE" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboFILE_NUM" runat="server" AppendDataBoundItems="true"  Width="270px" DataTextField="FILECAB:CODIGO" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboFILE_NUM_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Linea Maritima:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Nave:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNAVE"  runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Viaje:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtVIAJE"  runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Impo- Expo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboEXPIMP" runat="server" AppendDataBoundItems="True"  Width="270px" EnableLoadOnDemand="True" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Transporte:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtSHIP_VIA" runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Total Pesos" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTOT_PESOS" runat="server"  Width="270px" NumberFormat-DecimalSeparator="," Font-Size="8pt" Value="0">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Total USD:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTOT_EQUIV" runat="server"  Width="270px" NumberFormat-DecimalSeparator="," Font-Size="8pt" Value="0" IncrementSettings-Step="0">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Total Costo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTOT_COSTO" runat="server"  Width="270px" NumberFormat-DecimalSeparator="," Font-Size="8pt" Value="0">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="HBL_HAWB:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtHBL_HAWB" runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="MBL_MAWB:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMBL_MAWB" runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Shipper:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtSHIPPER" runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="Consignee:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCONSIGNEE" runat="server"  Width="270px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Observaciones:" runat="server" Width="100px" Font-Size="9pt" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOBSERVAC" runat="server" Width="270px" Font-Size="8pt" TextMode= "MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Comentarios Adic:" runat="server" Width="120px" Font-Size="9pt" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOBSERVACIO" runat="server" Width="300px" Font-Size="8pt" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="028" TipoDocument="DOCUMENTO:NUM_FAC" CampXDefect="BLOQUEAR=0;ANULADO=0;CATCXC=;COMENTARIO=;FECH_FAC=?D" CampXDefectcab="BLOQUEAR=0;ANULADO=0;PUERTO=;RECALA=;AGENTEADU=;GRUPOCXC=;NROBL=;NROCNTR=;DESTINO=;LIBERADA=;BL_ORIG=;FAC_LNA=;CURRENCY=TRM" FechaProceso="FECH_FAC;DOCUMENTO" Imprirmir="true" NombreReport="ModFact.Rp_Factura_org" Stiker="PDF_ModFact.Rp_Factura_org"/>
    </div>
</asp:Content>

