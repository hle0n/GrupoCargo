<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmRecaladaAerea.aspx.cs" Inherits="GrupoCargo.ModDocu.frmRecaladaAerea" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="RECALADA AEREA" llave="DOCUMENTO,RCL" selectquery="RCL,VUELO,TRL" CodigosGen="037" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDOCUMENTO" MaxLength="2" runat="server" Width="270px" Text="RL" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtRCL" MaxLength="15" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Expo-Impo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTRL" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Agenciamiento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTGM" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Aerolinea:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboAIRLINE" runat="server" AppendDataBoundItems="true" Width="270px" DataTextField="AIRLINE:CODIGO"  EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Vuelo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtVUELO" MaxLength="15" runat="server" Width="270px" >
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Aeropuerto" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboAIRPORT" runat="server" AutoPostBack="true" DataTextField="AIRPORT:CODIGO" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <telerik:RadTextBox ID="RtxtDSCAIRLINE__NOMBRE" MaxLength="15" runat="server" Width="270px" Visible="false">
            </telerik:RadTextBox>
        </div>    
        <div class="col-md-3">
            <telerik:RadTextBox ID="RtxtDSCAIRPORT__NOMBRE" MaxLength="15" runat="server" Width="270px" Visible="false">
            </telerik:RadTextBox>
        </div>         
              
    </div>
    
    <h3 class="encabezado">Fechas</h3>
    <div class="row">
        <div class="col-md-6">
            <asp:Label ID="Label11" Text="Arribo Estimado:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteETA" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false"></telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label7" Text="Hora Estimada:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRETA" runat="server" Width="270px" >
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label5" Text="Arribo :" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCA" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false"></telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label8" Text="Hora Arribo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRA" runat="server" Width="270px" >
            </telerik:RadTimePicker>
        </div>

        <div class="col-md-6">
            <asp:Label ID="Label22" Text="Salida:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteDEPARTURE" runat="server"  Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label23" Text="Hora Salida:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRDEPART" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label26" Text="Proximo AeroPuerto:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCNEXPOR" runat="server"  Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label27" Text="Hora prox pto:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHCNEXPOR" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
         <div class="col-md-6">
            <asp:Label ID="Label30" Text="Cierre Documental:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCTERDOC" runat="server"  Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label31" Text="Hora cierre:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRTERDOC" runat="server"  Width="270px" >
            </telerik:RadTimePicker>
        </div>
<%--        <div class="col-md-6">
            <asp:Label ID="Label32" Text="Facturacion:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCFACTUR" runat="server"  Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy">
            </telerik:RadDatePicker>
        </div>--%>
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" TipoDocument="RL:RCL" CampXDefectcab="DSC=NA;FACTURO=0;ANULADA=0"/>
    </div>
</asp:Content>
