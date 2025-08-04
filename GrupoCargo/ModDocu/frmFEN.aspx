<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmFEN.aspx.cs" Inherits="GrupoCargo.ModDocu.frmFEN" %>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%--    <asp:Panel ID="Panel1" runat="server">--%>
    <%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="FEN" llave="TDC,BLS" CamposRequerid="TER_FACT,BQ_MADRE" selectquery="BLS__NUMERO,LINEA,BOOKING__COTIZACION,TER_FACT__CLIENTE" CodigosGen="006,007" CampXDefectcab="TDC=BO" />
    </div>

    <div></div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Buscar_Cotizacion:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboBLS2" runat="server" AppendDataBoundItems="true" DataTextField="COTIZABO:BLS;DETCARGAC:BLS;DETCARGOC:BLS" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="True" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="LINEA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="CLIENTE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTER_FACT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="MODALIDAD:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTOM" runat="server" Width="270px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="EXP_IMP:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboEXP_IMP" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="MARITIMO ORIGEN:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="_cboPRT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" CssClass="js_ptoorigen">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="MARITIMO DESTINO:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="_cboDISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" CssClass="js_ptodestino">
            </telerik:RadComboBox>
        </div>
         <div runat="server" class="col-md-3">
            <asp:Label ID="Label1" Text="AEREO ORIGEN:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboAIRPORIG__PRT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                <DefaultItem Value=" " />
            </telerik:RadComboBox>
        </div>
        <div runat="server" class="col-md-3">
            <asp:Label ID="Label2" Text="AEREO DESTINO:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboAIRPDEST__DISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                <DefaultItem Value=" " />
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="TERRESTRE ORIG:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboPUNTORIG" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" CssClass="js_ptoorigen">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="TERRESTRE DEST:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboPCR" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" CssClass="js_ptodestino">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">       
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Tipo Transporte:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCNS" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Tipo OTM:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboSERVICE_LEVEL" runat="server" AppendDataBoundItems="true" Width="270px" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                <Items>
                    <telerik:RadComboBoxItem Text="EXPRESO" Value="EXPRESO" />
                    <telerik:RadComboBoxItem Text="CONSOLIDADO" Value="CONSOLIDADO" />
                </Items>
            </telerik:RadComboBox>
        </div>
         <div class="col-md-3">
            <asp:Label ID="Label5" Text="TIPO FILE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboBQ_MADRE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" CssClass="js_tipofile">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Tipo Cliente:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCLI_REFERIDO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">       
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="N.ORDEN:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTERMEMBAR" runat="server" Width="270px" MaxLength="30">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="CONTACTO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtORIGCARGA" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>
         <div class="col-md-3">
            <asp:Label ID="Label27" Text="INCOTERM:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboINCOTER" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="VENDEDOR:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCOD_VEND" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">       
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="F.INTERFLOW:" runat="server" Width="100px"></asp:Label>
            <telerik:RadCheckBox ID="RchkOBL_DFE" runat="server" Width="270px" AutoPostBack="false"></telerik:RadCheckBox>
        </div>        
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="SHIPPER:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCLT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCLT_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="NOTIFY:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboNTF" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboNTF_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtNTF" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="CONSIGNEE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCONSIG" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCONSIG_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCONSIG" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label20" Text="FORWARDER:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboFWDAGREFER" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboFWDAGREFER_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtFWDAGREFER" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="COTIZACION:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtBOOKING" MaxLength="15" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="EMISION:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLGE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label36" Text="Dias&nbspLibres:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxDIAS_LIBRES" runat="server" Width="270px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="COMENTARIO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOMENTARIO" runat="server" Width="270px" Height="60px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="006,007" Camposdtremplazo="PRT:AIRPORIG;DISCH:AIRPDEST" CampXDefectcab="BLOQUEAR=0;BLMEMO=0;TRANS=0;FLETA=0;FACTURA=0;CERRADO=0;COMIS=0;EXC_THC=0;EXC_DFE=0;ATTACHFLAG=0;TIENE_CORR=0;TDC=BO;PRT_RCL=;FCB=?D" TipoDocument="BO:BLS" copygrilla="DETCARGAB" CampXDefect="TDC=BO" />
    </div>

    <script type="text/javascript">
        $(document).ready(function () {

            $(".js_tipofile").change(function () {
                disabledFunct();

            });
        });

        function disabledFunct() {
            let txtConcep = $(".js_tipofile");
            let wtxConcp = txtConcep.val();
            if (wtxConcp == "AEREO") {
                var combo = $find("<%=XcboAIRPORIG__PRT.ClientID%>");
                combo.disable();
                var combo2 = $find("<%=XcboAIRPDEST__DISCH.ClientID%>");
                combo2.disable();
            }
            else {
                var combo = $find("<%=_cboPRT.ClientID%>");
                combo.enable();
                var combo2 = $find("<%=_cboDISCH.ClientID%>");
                combo2.enable();
            }
        }

    </script>

</asp:Content>
