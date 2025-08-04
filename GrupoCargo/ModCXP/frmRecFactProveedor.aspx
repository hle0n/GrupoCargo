<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmRecFactProveedor.aspx.cs" Inherits="GrupoCargo.ModCXP.frmRecFactProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Recibo factura de proveedores" llave="DOCUMENTO,NUMERO_CPB" selectquery="DOCUMENTO,NUMERO_CPB,NUMERO_FAC,NUMERO_CPB" CodigosGen="022" FechaProceso="FECHA_CREA;DOCUMENTO" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboDOCUMENTO_SelectedIndexChanged" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_CPB" MaxLength="8" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Numero de factura:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_FAC" MaxLength="8" runat="server" Width="270px" OnTextChanged="RtxtNUMERO_FAC_TextChanged" AutoPostBack="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Proveedor:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboTERCERO_SelectedIndexChanged" AutoPostBack="True">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Fecha de factura:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECH_FAC" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" Calendar-AutoPostBack="true">
            </telerik:RadDatePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Tipo de pago:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTPO_PAGO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboTPO_PAGO_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Fecha de vencimiento:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECH_VEN" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy" Calendar-AutoPostBack="true" Enabled="false">
            </telerik:RadDatePicker>
        </div>   
         <div class="col-md-3">
            <asp:Label ID="Label9" Text="No. Soporte:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNo_Soporte" MaxLength="8" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>  
        <div class="col-md-3"> 
            <asp:Label ID="Label6" Text="  " runat="server" Width="200px">
            </asp:Label>
            <asp:Button ID="Btnuevo" runat="server" Text="Adjuntar Factura" CssClass="btn btn-primary" Width="270px" BackColor="#00869E" OnClientClick="ShowExisting();return false" OnClick="Btnuevo_Click"/> 
          
        </div>
        <div class="col-md-3"> 
            <asp:Label ID="Label8" Text="  " runat="server" Width="200px">
            </asp:Label>
            <asp:Button ID="Button1" runat="server" Text="Descargar Factura" CssClass="btn btn-primary" Width="270px" BackColor="#00869E" OnClick="Button1_Click" OnClientClick="openInNewTab(); return false"/> 
        </div>
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="Center" ShowCloseButton="true">
    </telerik:RadNotification>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" TipoDocument="DOCUMENTO:NUMERO_CPB" CampXDefectcab="APROBADO=N;RESPONSABL= ;A_NULAR= ;OBSERVACIO= ;NO_ORDEN= ;FACT_USD= ;TASA=0;DCTO=0;BLOQUEAR=0;CIUDAD= ;CEN_COST= " Imprirmir="true" NombreReport="ModCXP.Stickercxp" Stiker="PDF_ModCXP.Stickercxp;PDF_ModCXP.Stickercxp;PDF_ModCXP.StickerClt" />
    </div>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager3" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
    <Windows>
        <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow2" runat="server" ShowContentDuringLoad="false" Width="100%"
            Height="100%" Title="Adjuntar Archivos" Behaviors="Default">
        </telerik:RadWindow>
        <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" InitialBehaviors="Maximize" >
            </telerik:RadWindow>
    </Windows>
   </telerik:RadWindowManager>
    <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RadWindow1.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadWindow1.ClientID %>');
           <%-- var btnsalir = $find('<%=BtnGenerar.ClientID %>');--%>

            btnsalir.click();
            Wradwindow.close();
        }
    </script>
</asp:Content>



