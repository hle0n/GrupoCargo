<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="frmRecalada.aspx.cs" Inherits="GrupoCargo.ModDocu.frmRecalada" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
        EnableShadow="true" AutoCloseDelay="2000"
        Position="TopCenter" ShowCloseButton="true" ContentIcon="warning">
        <ContentTemplate>
            <asp:Button ID="btnOk" runat="server" Text="OK" OnClientClick="ShowExisting1();return false;ShowExisting2();return false" />
            <%--      <asp:Button ID="btnCancela" runat="server" Text="SI"  />--%>
        </ContentTemplate>
    </telerik:RadNotification>

    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="RECALADA MARITIMA" llave="RCL" selectquery="RCL,NAV,VJE" CodigosGen="021" />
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
            <asp:Label ID="Label4" Text="LINEA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLNA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Viaje:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtVJE" MaxLength="15" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Buque:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboNAV" runat="server" AutoPostBack="true"  AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnTextChanged="cboNAV_TextChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Puerto" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboPRT" runat="server" DataTextField="PUERTO:PRT" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnTextChanged="cboPRT_TextChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Servicio:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSRV" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Agente Naviero" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboAGENAV" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <telerik:RadTextBox ID="RtxtDESNAV" MaxLength="15" runat="server" Width="270px" Visible="false">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <telerik:RadTextBox ID="RtxtDESPUE__NMB" MaxLength="15" runat="server" Width="270px" Visible="false">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label10" Text="Buque Propio" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadCheckBox ID="chekPROPIO" runat="server" Font-Size="14px"></telerik:RadCheckBox>
        </div>
    </div>

    <h3 class="encabezado">Fechas</h3>
    <div class="row">
        <div class="col-md-6">
            <asp:Label ID="Label11" Text="Arribo Estimado:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCA" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false"></telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label7" Text="Hora Estimada:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRA" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label12" Text="Piloto a bordo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCR" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label13" Text="Hora POB:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRR" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label15" Text="Fondeo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCF" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label17" Text="Hora Fondeo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRF" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label18" Text="Inicio de Operaciones:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFIF" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label19" Text="Hora Inicio:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHIF" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label20" Text="Final de Operaciones:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFTF" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label21" Text="Hora Final:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHTF" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label22" Text="Zarpe:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCZ" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label23" Text="Hora Zarpe:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRZ" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label24" Text="Limpieza:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCCLEAR" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label25" Text="Hora Limpieza:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHCCLEAR" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label26" Text="Proximo Puerto:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCNEXPOR" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label27" Text="Hora prox pto:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHCNEXPOR" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label28" Text="Atraque:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteATRAQUE" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label29" Text="Hora prox pto:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHATRAQUE" runat="server" Width="270px">
            </telerik:RadTimePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label30" Text="Cierre Documental:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFCTERDOC" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" DateInput-ReadOnly="false">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-6">
            <asp:Label ID="Label31" Text="Hora cierre:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTimePicker ID="RdtmHRTERDOC" runat="server" Width="270px">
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
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" TipoDocument="RL:RCL" CampXDefectcab="DSC=NA;FACTURO=0;SOBRANTE=0;FALTANTE=0;RECHAZO=0;ANULADA=0" />
    </div>


    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Width="50%"
                Height="100%" Title="E-mail" Behaviors="Default">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <script type='text/javascript'>
        function ShowExisting2() {
            var radNotification1 = $find("<%= RadNoti.ClientID %>").AutoCloseDelay = "100";;
 
        }

        </script>
</asp:Content>
