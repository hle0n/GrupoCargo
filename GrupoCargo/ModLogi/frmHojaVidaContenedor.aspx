<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmHojaVidaContenedor.aspx.cs" Inherits="GrupoCargo.ModLogi.frmHojaVidaContenedor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
        <style type="text/css">
        .auto-style1 {
            margin-bottom: 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Informacion General Contenedor" llave="CODIGO" selectquery="CODIGO, TIPO,TAMANO,MATERIAL,SIGLA" CodigosGen="010" />
    </div>
    <div class="row">

        <div class="col-md-3">
            <asp:Label ID="Label1" Text="CODIGO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCODIGO" MaxLength="11" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div> 
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="TIPO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTIPO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="TAMANO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTAMANO" MaxLength="6" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div> 
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="MATERIAL:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMATERIAL" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div> 
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="SIGLA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtSIGLA" MaxLength="4" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="COD_SIG:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_SIG" MaxLength="6" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="DIGITO_V:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDIGITO_V" MaxLength="1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="FEC_CREA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFEC_CREA" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="ON_HIRE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteON_HIRE" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="COD_CIA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_CIA" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="COD_CONT:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_CONT" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="COD_NACI:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_NACI" MaxLength="5" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="OF_HIRE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteOF_HIRE" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="OF_NACI:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOF_NACI" MaxLength="5" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="COD_TRAF:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_TRAF" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="COD_INST:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_INST" MaxLength="1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="LINEA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA"  runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="LOTIENE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtLOTIENE" MaxLength="11" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="DONDE_ESTA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDONDE_ESTA" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="ACTIVO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtACTIVO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="ULT_MOVIM:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtULT_MOVIM" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="ULT_LOCALZ:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtULT_LOCALZ" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="ULT_USO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtULT_USO" MaxLength="1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="FEC_ULTMOV:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFEC_ULTMOV" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="FEC_INGR:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFEC_INGR" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="ULT_IMO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxULT_IMO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="SHPROWNED:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtSHPROWNED" MaxLength="1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label29" Text="ULT_RECAL:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtULT_RECAL" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="MARCAEMB:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtMARCAEMB" MaxLength="1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label31" Text="BLOQUEAR:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboBLOQUEAR" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
       <div>
            <Fam:GeneralGrid runat="server" ID="UcGeneralGrid"  />
        </div>
   </div>
   
</asp:Content>
