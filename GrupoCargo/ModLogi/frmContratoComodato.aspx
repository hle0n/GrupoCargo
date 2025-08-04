<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmContratoComodato.aspx.cs" Inherits="GrupoCargo.ModLogi.frmContratoComodato" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            margin-bottom: 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CONTRATO DE COMODATO" CamposRequerid="CIUDEMP,USUARIO,EMPRESA__TER_FACT" llave="TIPDOC, NUMDOC" selectquery="TIPDOC, NUMDOC,NCNTR,BL_ORIG,EMPRESA" CodigosGen="009" CampXDefect="EXPORT=0"   />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTIPDOC" MaxLength="2" runat="server" Width="270px" Text="A8" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Numero:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMDOC" MaxLength="8" runat="server" Width="270px" ReadOnly="True">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Fecha:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECHA" runat="server" Width="270px">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Consec. BL:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboBLS" MaxLength="8" runat="server" AutoPostBack="true" DataTextField="BL:BLS;DETCARGA:BLS" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="BL:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboBL_ORIG" MaxLength="30" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="Linea:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA__LINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Recalada:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboRECAL__RCL" MaxLength="6" runat="server" AutoPostBack="true" DataTextField="RECALADA:RCL" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnTextChanged="cboRECAL__RCL_TextChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Buque:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboNAVE__NAV" MaxLength="8" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Viaje:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtVIAJE" MaxLength="10" runat="server" Width="270px" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Puerto Origen:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboPUEORI__PRT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Puerto Descargue:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboPUEDES__DISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Cliente:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboEMPRESA__TER_FACT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Usuario:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboUSUARIO__TER_FACT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Contenedor:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboNCNTR" MaxLength="11" runat="server" AutoPostBack="true" DataTextField="CNTR:CODIGO" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Tipo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTIPO" MaxLength="6" runat="server" Width="270px" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Tamaño:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxTAMANO" MaxLength="6" runat="server" NumberFormat-DecimalDigits="0" Width="270px" >
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Material:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMATERIAL" MaxLength="6" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Modalidad:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMOVIM__TOM" MaxLength="15" runat="server" Width="270px" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Agente:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboAGENTE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Fecha arribo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_AR__ATRAQUE" runat="server" Width="270px">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Fecha descargue:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_DES__ATRAQUE" runat="server" Width="270px">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="Limite devolucion:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_LIM" runat="server" Width="270px" DatePopupButton-Enabled="false">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="Inicia demoras:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_INIC" runat="server" DatePopupButton-Enabled="false">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Devolucion:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboENT_DEVOL__EXP_IMP" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Sitio devolucion:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSITIO_DEV" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Ciudad:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCIUDEMP__DISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div>
            <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CampXDefect="TIPDOC=A8" TipoDocument="A8:NUMDOC" CampXDefectcab="EXPORT=0"  />
        </div>
    </div>
</asp:Content>
