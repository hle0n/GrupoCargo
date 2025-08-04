<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmNotasCRDB.aspx.cs" Inherits="GrupoCargo.ModFact.frmNotasCRDB" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Notas Credito - Debito" llave="DOCUMENTO,NUMERO_CPB" selectquery="DOCUMENTO,NUMERO_CPB,TERCERO" CodigosGen="036" FechaProceso="FECHA_CREA;DOCUMENTO" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Factura USD ?:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="XcboDOLARES" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px"  Font-Size="8pt"   AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDOCUMENTO_ItemsRequested"  Font-Size ="8pt" AutoPostBack="true" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_CPB" MaxLength="8" runat="server" Width="270px" ReadOnly="true" Font-Size ="8pt" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Tercero:" runat="server" Width="100px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size ="8pt" AutoPostBack="true" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Linea Maritima:" runat="server" Width="100px" Font-Size="9pt" TabIndex="15">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" TabIndex="16">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Concepto:" runat="server" Width="100px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMGE_CONCPB" MaxLength="40" runat="server" Width="270px" Font-Size ="8pt" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Obligacion:" runat="server" Width="100px" Font-Size ="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="XcboObligacion" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboObligacion_SelectedIndexChanged" Font-Size ="8pt" AutoPostBack="true" >
            </telerik:RadComboBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Moneda:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCURRENCY" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..."  AutoPostBack="true">
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Tasa:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboTASA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." >
            </telerik:RadComboBox>
        </div>
    </div>
    <div>
        <fam:GeneralGrid runat="server" ID="UcGeneralGrid" llave="DOCUMENTO,NUMERO_CPB,NUM_ITEM" CodigosGen="036" TipoDocument="DOCUMENTO:NUMERO_CPB" CampXDefect="BLOQUEAR=0;ANULADO=0;FECHA=?D;MES=?M;YEAR=?Y;BL_ORIG=;DOLARES=0;COMISION=0;VALOR_DR=0;NUMDCTO=;FLETES=0;VAL_DOCF=0;ESQ_PESOS=;GEN_COMIS=0;HABIL_BL=;FAC_LNA=;RTEFTE=;DCTO_COMIS=" CampXDefectcab="BLOQUEAR=0;APLICA_CRE=0;OPER_CREA=;OPER_UACT=;MGE_LOTE=0;FRAUDE=;ANULADO=0;DCTO_REF=;FECHA_UACT=?D;MES=?M;YEAR=?Y" FechaProceso="FECHA_CREA;DOCUMENTO" Imprirmir="true" NombreReport="ModFact.Rp_NotasFE" Stiker="PDF_ModFact.Rp_NotasFE" />
    </div>
</asp:Content>


