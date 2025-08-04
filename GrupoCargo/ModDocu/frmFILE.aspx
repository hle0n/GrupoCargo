<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmFILE.aspx.cs" Inherits="GrupoCargo.ModDocu.frmFILE" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .auto-style1 {
            margin-bottom: 0px;
        }
    </style>
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="FILE" llave="CODIGO,DOCUMEN,NUMERO" selectquery="CODIGO__FILE,COD_CUST__NIT CLIENTE,DOCUMEN__DOCUMENTO,NUMERO,Bl_Hijo__HBL,COD_VEND__VENDEDOR" CodigosGen="018,002,003,004,030" CamposRequerid="CODIGO,COD_CUST" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RNotifi" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="Numero:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO" runat="server" Width="200px"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label1" Text="File:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtCODIGO" runat="server" Width="200px" MaxLength="20" ReadOnly="true">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Fecha&nbspFile:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteDATE_CRT" TimePopupButton-Visible="false" runat="server" Width="200px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" Enabled="false"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label41" Text="No Orden:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFILE_APLL" runat="server" Width="200px" MaxLength="25"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Nit Cliente" runat="server" Width="120px" ToolTip="Nit sin digito de Verificación"> </asp:Label>
            <%--            <telerik:RadTextBox ID="RtxtCOD_CUST" runat="server" MaxLength="12" Width="200px" BackColor="#FFE6E6">
            </telerik:RadTextBox>--%>
            <telerik:RadComboBox ID="cboCOD_CUST" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Nit sin digito de verificación" OnItemsRequested="cboGeneral_ItemsRequested" DataValueField="0" ToolTip="Nit sin digito de Verificación" onkeypress="return check(event)">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Cotizacion:" runat="server" Width="120px" ToolTip="Agregar Detalles de Cargos">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_QUOTE" runat="server" Width="200px"></telerik:RadTextBox>

            <asp:ImageButton ID="IBtnAgregaDetCargo" runat="server" ImageUrl="~/Images/curvaabajo2.JPEG" Height="17px" Width="20px" ToolTip="Agregar Detalles de Cargos" OnClick="IBtnAgregaDetCargo_Click" />
            <%--<asp:HiddenField ID="HiFiNUM_QUOTE" runat="server"/>--%>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Numero Fen:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDELI_CUS" runat="server" Width="200px"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label32" Text="Tipo File:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboBQ_MADRE" runat="server" AppendDataBoundItems="true" Width="200px"  EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="EXP IMP:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtEXP_IMP" runat="server" Width="200px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label39" Text="Real Zarpe:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteREAL_SAIL" runat="server" Width="200px" TimePopupButton-Visible="false" MinDate="1899-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Estm Arribo:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteEST_ARRIVE" TimePopupButton-Visible="false"  runat="server" ClientEvents-OnDateSelected="OnDateSelected" Width="200px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Actual Arribo:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteREAL_ARR" TimePopupButton-Visible="false" runat="server" Width="200px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label70" Text="Puerto&nbspOrigen:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadComboBox ID="cboPORT_ORIG" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Puerto&nbspDestino:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadComboBox ID="cboPORT_DEST" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="HBL:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBl_Hijo" MaxLength="20" runat="server" Width="200px"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBuscarHBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBuscarHBL_Click" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="MBL:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBL_MASTER" runat="server" Width="200px" MaxLength="20" OnTextChanged="RtxtBL_MASTER_TextChanged" AutoPostBack="true"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBucarMBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBucarMBL_Click" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="Modalidad:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTOM" runat="server" Width="200px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label40" Text="Linea Maritima:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadComboBox ID="cboVOYAGE_APL" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Buque:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVESSEL" MaxLength="30" runat="server" Width="200px" ReadOnly="false"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label29" Text="Viaje:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVOYAGE" runat="server" Width="200px" MaxLength="8"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Usuario:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtUSUARIO_ACI" MaxLength="30" runat="server" Width="200px" ReadOnly="true"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="Proyecto:" runat="server" Width="120px"></asp:Label>
            <telerik:RadTextBox ID="RtxtPROYECTO" runat="server" Width="200px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label36" Text="Dias Libres:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxDIAS_LIBRES" runat="server" Width="200px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
         <div class="col-md-3">
            <asp:Label ID="Label4" Text="Disposicion Carga:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadComboBox ID="cboDISPOSICION" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Inspección" runat="server" Width="120px"> </asp:Label>
            <telerik:RadComboBox ID="cboINSPE_AUTO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label47" Text="Operativo:" runat="server" Width="120px">
            </asp:Label>
            <%--            <telerik:RadTextBox ID="RtxtOPERATIVO" runat="server" Width="200px"></telerik:RadTextBox>--%>
            <telerik:RadComboBox ID="cboOPERATIVO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Vendedor:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCOD_VEND" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
       <div class="col-md-3">
            <asp:Label ID="Label14" Text="Muelle&nbspDescargue:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtSITIO_DESCARGUE" MaxLength="50" runat="server" Width="200px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="Prealer:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdtePREALER" runat="server" Width="200px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label43" Text="Nombre Coloader:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNOM_COLOAD" MaxLength="30" runat="server" Width="200px" ReadOnly="false"></telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Shipper:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCLT" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCLT_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="325px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label35" Text="Notify:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboNTF" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboNTF_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtNTF" runat="server" Width="325px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label37" Text="Consignatario:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCONSIG" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCONSIG_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCONSIG" runat="server" Width="325px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label38" Text="Forwarder:" runat="server" Width="120px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboFWDAGREFER" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboFWDAGREFER_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtFWDAGREFER" runat="server" Width="325px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div>
            <telerik:RadTextBox ID="RtxtBLEMI_ORIG" runat="server" Width="200px" MaxLength="20" Enabled="false"></telerik:RadTextBox>
            <telerik:RadTextBox ID="XRtxtUsuario" MaxLength="30" runat="server" Width="200px" ReadOnly="true"></telerik:RadTextBox>
             <telerik:RadTextBox ID="RtxtDOCUMEN" runat="server" Width="200px" Text="FL" Enabled="false"></telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-2">
            <asp:Label ID="Label10" Text="OTM:" runat="server" Width="120px"></asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkCNS" runat="server" AccessKey="1" />
            </div>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label11" Text="Tipo OTM:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtSERVICE_LEVEL" MaxLength="30" runat="server" Width="200px"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label33" Text="Facturado:" runat="server" Width="120px">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkFACTURA" runat="server" Enabled="false" AccessKey="1" />
            </div>
        </div>

        <div class="col-md-2">
            <asp:Label ID="Label34" Text="Consolidado:" runat="server" Width="120px">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkCONSOLIDADO" runat="server" AutoPostBack="true" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-2">
            <asp:Label ID="Label16" Text="Cerrado:" runat="server" Width="120px">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkCERRADO" runat="server" Enabled="false" AccessKey="1" />
            </div>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label20" Text="ANULADO:" runat="server" Width="120px" Font-Size="9pt">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkANULADO" runat="server" AccessKey="1" />
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-2">
            <asp:Label ID="Label48" Text="Aprobado&nbspPara&nbspCierre:" runat="server" Width="120px">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkAPROBADO" runat="server" AccessKey="1" OnCheckedChanged="ChkAPROBADO_CheckedChanged" AutoPostBack="true" />
                <telerik:RadDateTimePicker ID="RdteFECH_ENVIO" runat="server" Width="200px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31" Enabled="false"></telerik:RadDateTimePicker>
            </div>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label31" Text="Env Facturacion:" runat="server" Width="120px">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width: 200px">
                <asp:CheckBox ID="ChkENVIO_FACT" runat="server" Enabled="true" AccessKey="1" OnCheckedChanged="ChkENVIO_FACT_CheckedChanged" AutoPostBack="true" />
                <telerik:RadDateTimePicker ID="RdteFECHA_ENVIO_FACT" runat="server" Width="200px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31" Enabled="false"></telerik:RadDateTimePicker>
            </div>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label15" Text="Agente&nbspAduana:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtAGENTE_ADUANA" MaxLength="200" runat="server" Width="200px" EmptyMessage="Empresa"></telerik:RadTextBox>
            <telerik:RadTextBox ID="RtxtPERSONA_ADUANA" MaxLength="50" runat="server" Width="200px" EmptyMessage="Persona"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label5" Text="Observaciones:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="XRtxtObservaciones" MaxLength="500" runat="server" Width="500px" TextMode="MultiLine" ></telerik:RadTextBox>
            <telerik:RadTextBox ID="RtxtObservaciones" MaxLength="500" runat="server" Width="500px" TextMode="MultiLine" Enabled="false" EmptyMessage="Sin Historial" EmptyMessageStyle-Font-Italic="true" BackColor="#eaeaea"></telerik:RadTextBox>
        </div>
    </div>
    <div>
        <div class="col-md-2">
            <asp:Label ID="Label6" Text="Archivos:" runat="server" Width="120px"> </asp:Label>
            <asp:ListBox runat="server" ID="FlstListaRuta" Width="400px" Height="96px" ForeColor="#26629D" Font-Underline="True" OnSelectedIndexChanged="FlstListaRuta_SelectedIndexChanged" AutoPostBack="true" OnClientSelectedIndexChanged="window.WebForm_OnSubmit = function() {return true;}"></asp:ListBox>
            <telerik:RadCheckBox ID="XRchkDescarga" runat="server" Text="Activar Descargas" AutoPostBack="false"></telerik:RadCheckBox>
        </div>
    </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" CampXDefectcab="BLOQUEAR=0" CargaArchivo="RutaDocFile" TipoDocument="FL:NUMERO" CodigosGen="018,002,003,004,030" EnviaEmail="true" />
    </div>

    <%--    <script type="text/javascript">
        function VALIDA() {
            var CHKCONSO = document.getElementById("ChkCONSOLIDADO");
            var COLOAD = document.getElementById("RtxtNOM_COLOAD");
            if (CHK.checked == false) {
                COLOAD.ReadOnly = true
            }
            else {
                COLOAD.ReadOnly = false;
            }
        }
    </script>--%>


    <%--<script>
function OnDateSelected(sender, e)
{

    var se = sender._clientStateFieldID;
    var index = se.replace("ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl", "").replace("_REAL_ClientState", "");
    //var datePicker = $find("ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl06_ESTIMADA_dateInput");
    //var usuario = $find("ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl"+index+"_USUARIO_ACI")
    document.getElementById("ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl"+index+"_USUARIO_ACI").value = 'luis'

}
</script>--%>

    <script>
        function check(e) {
            tecla = (document.all) ? e.keyCode : e.which;

            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }

            // Patron de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }
    </script>

</asp:Content>
