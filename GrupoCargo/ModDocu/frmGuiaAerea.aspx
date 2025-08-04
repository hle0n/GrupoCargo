<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmGuiaAerea.aspx.cs" Inherits="GrupoCargo.ModDocu.frmGuiaAerea" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="GUIA AEREA" llave="TDC,BLS" selectquery="AIR_WAYBL,BOOKING,TER_FACT" CodigosGen="038,039" />
    </div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTDC" MaxLength="2" runat="server" Width="270px" Text="AW" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Consecutivo:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBLS" MaxLength="15" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Guia Aerea:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtAIR_WAYBL" runat="server" MaxLength="15" Width="270px" >
            </telerik:RadTextBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Recalada:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboRCL" MaxLength="6" runat="server" AutoPostBack="true" DataTextField="RECALADA:RCL" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboRCL_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="FILE:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboBOOKING" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Aerolinea:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboAIRLINE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            <%--<telerik:RadComboBox ID="cboAIRLINE__AIRLINE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >--%>
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Aeropuerto:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboAIRPORT_RC" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Vuelo:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFLIGTH_NUM" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Cliente:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboTER_FACT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Agente IATA:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboAGEN_IATA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Fecha:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFCB" runat="server" Width="270px" TimePopupButton-Visible="false" DateInput-Width="500px" MinDate="1900-01-01">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Emision:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboLGE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Expo-Impo:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboEXP_IMP" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Shipper:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Accounting Inf.:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtACCOU_INF" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Consignee:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtCONSIG" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="Carrier's Agent:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFWDAGREFER" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Aerolinea Final:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboBYLINE1" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>        
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Aeropuerto Destino:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadComboBox ID="cboDISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="Moneda:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboCURRENCY" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div> 
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="Referencia Numero:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMB_REFER" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Vuelo 1:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFLIGTH_2" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Aeropuerto:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboTOAIR2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>  
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Aerolinea:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadComboBox ID="cboBYLINE2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label29" Text="Referencia Cliente:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtCUST_REFER" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>   
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="Vuelo 2:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFLIGTH_3" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Aeropuerto:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboTOAIR3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>  
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="Aerolinea:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadComboBox ID="cboBYLINE3" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Referencia Shipper:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtSHIP_REFER" runat="server"  Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Informacion Adicional:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtATTACHINFO" runat="server" Width="560px" Height="40px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>                   
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="038,039" TipoDocument="AW:BLS" CampXDefect="BLOQUEAR=0" CampXDefectcab="COMENTARIO= ;TBH=0;CFL= ;RCL= ;TOTF=0;BLMEMO=0;TRANS=0;FLETA=0;DECLA=0;RATE=0;PAYA= ;CURR=0;PREPA=0;COLLE=0;DESCRT= ;FACTURA=0;CERRADO=0;COMIS=0;KG_CNTR=0;KG_SUELTA=0;M3_CNTR=0;M3_SUELTA=0;EXC_THC=0;EXC_DFE=0;PREP_COMIS=0;COLL_COMIS=0;COMISGENER= ;CAN_CONT=0;ATTACHFLAG=0;SUCUR_CLIE= ;TIENE_CORR=0;CGO_DSC=0;BQ_MADRE= ;CODSHIPP= ;CODCONSIG= ;CODNOTIFY= ;ORIGCARGA= ;BROKERAGE= ;CODFRWAR= ;PUNTORIG= ;TERMEMBAR= ;OBL_DFE=0;PESO_ORIG=0;ANEXo= ;PRO_IMPO=0;BLOQUEAR=0" />
    </div>
</asp:Content>
