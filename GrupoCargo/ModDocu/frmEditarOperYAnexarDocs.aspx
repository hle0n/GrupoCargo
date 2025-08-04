<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmEditarOperYAnexarDocs.aspx.cs" Inherits="GrupoCargo.ModDocu.frmEditarOperYAnexarDocs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<%--    <style type="text/css">
        .modal-background {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5); /* Fondo oscurecido con opacidad */
            z-index: 1000; /* Asegura que el fondo oscurecido esté en la parte superior de todos los demás elementos */
        }
    </style>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">  
    <div>
        <Fam:GeneralControl runat ="server" ID="UcGeneralControl" Titulo="ACTUALIZAR OPERACIÓN" llave="CODIGO,NUMERO" selectquery="CODIGO__SHIPMENT&nbspID&nbsp(FILE),COD_CUST__NIT CLIENTE,VOYAGE__VIAJE,BL_MASTER__MBL,REAL_ARR__Fecha Actual Arrivo (ATA),Bl_Hijo__HBL,VESSEL__BUQUE" CodigosGen="004" CamposRequerid="CODIGO,COD_CUST,VOYAGE_APL,DISPOSICION" />
    </div>  
    <asp:HiddenField ID="HiddenObservaciones" runat="server" ClientIDMode="Static" />
    <telerik:RadNotification RenderMode="Lightweight" ID="RNotifi" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>    
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="File/Shipment/Do:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtCODIGO" runat="server" Width="263px" MaxLength="20">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label41" Text="Cliente ID:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtFILE_APLL" runat="server" Width="263px" MaxLength="25" ReadOnly="true" BackColor="#FFE6E6"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Nit&nbspCliente(Consignee)" runat="server" Width="100px" ToolTip="Nit sin digito de Verificación"> </asp:Label>
            <%--            <telerik:RadTextBox ID="RtxtCOD_CUST" runat="server" MaxLength="12" Width="263px" BackColor="#FFE6E6">
            </telerik:RadTextBox>--%>
            <telerik:RadComboBox ID="cboCOD_CUST" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Nit sin digito de verificación" OnItemsRequested="cboGeneral_ItemsRequested" DataValueField="0" ToolTip="Nit sin digito de Verificación" onkeypress="return check(event)" BackColor="#FFE6E6">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Fecha&nbspFile:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteDATE_CRT" TimePopupButton-Visible="false" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" Enabled="false" DateInput-BackColor="#FFE6E6"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Fecha&nbspEstimada&nbspArribo&nbsp(ETA):" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteEST_ARRIVE" TimePopupButton-Visible="false" DateInput-Width="500px" runat="server" ClientEvents-OnDateSelected="OnDateSelected" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" DateInput-BackColor="#FFE6E6">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Fecha&nbspActual&nbspArribo&nbsp(ATA):" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteREAL_ARR" TimePopupButton-Visible="false" DateInput-Width="500px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" Enabled="false"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label70" Text="Puerto&nbspOrigen:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboPORT_ORIG" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6"></telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Puerto&nbspDestino:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboPORT_DEST" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6"></telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label29" Text="Viaje:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVOYAGE" runat="server" Width="263px" MaxLength="8" BackColor="#FFE6E6"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label40" Text="Linea&nbspMaritima:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboVOYAGE_APL" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6"></telerik:RadComboBox>

        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="HBL:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBl_Hijo" MaxLength="30" runat="server" Width="213px" BackColor="#FFE6E6"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBuscarHBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBuscarHBL_Click" />
            <asp:ImageButton ID="ImgcrearHBL" runat="server" Width="20px" ImageUrl="~/Images/guardar.png" OnClick="ImgcrearHBL_Click" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="MBL:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBL_MASTER" runat="server" Width="213px" MaxLength="30" BackColor="#FFE6E6"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBucarMBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBucarMBL_Click" />
            <asp:ImageButton ID="ImgCrearMBL" runat="server" Width="20px" ImageUrl="~/Images/guardar.png" OnClick="ImgCrearMBL_Click" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Service:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtSERVICE_LEVEL" MaxLength="30" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Buque:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVESSEL" MaxLength="30" runat="server" Width="263px" ReadOnly="false" BackColor="#FFE6E6"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Disposición&nbspDe&nbspLa&nbspCarga:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboDISPOSICION" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6"></telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label10" Text="OTM:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px; background-color: #FFE6E6;">
                <asp:CheckBox ID="ChkCNS" runat="server" AccessKey="1" />
            </div>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label36" Text="Dias&nbspLibres:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxDIAS_LIBRES" runat="server" Width="263px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label43" Text="Nombre Coloader:" runat="server" Width="150px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNOM_COLOAD" MaxLength="30" runat="server" Width="263px" ReadOnly="false"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label44" Text="Incoterm:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboINCOTER" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Inspección" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboINSPE_AUTO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Muelle&nbspDescargue:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboSITIO_DESCARGUE" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6" OnSelectedIndexChanged="cboSITIO_DESCARGUE_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Usuario:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtUSUARIO_ACI" MaxLength="30" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Modalidad:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtTOM" MaxLength="60" runat="server" Width="263px" BackColor="#FFE6E6"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Solicitud de Liberación:" runat="server" Width="263px"></asp:Label>
            <%--            <telerik:RadCheckBox ID="XRCpruebabox" runat="server" AutoPostBack="false" AccessKey="1" width=20px style="border-style: outset; border-color: #CCCCCC; width: 233px;" />    --%>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px; background-color: #FFE6E6;">
                <asp:CheckBox ID="XRCpruebabox" runat="server" AccessKey="1" />
            </div>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Agente Aduana:" runat="server" Width="150px"> </asp:Label>
            <%--            <telerik:RadComboBox ID="cboAGENTE_ADUANA" runat="server" AllowCustomText="true" MarkFirstMatch="true" AutoPostBack="true"  Width="263px" OnItemsRequested="cboAGENTE_ADUANA_ItemsRequested" OnSelectedIndexChanged="cboAGENTE_ADUANA_SelectedIndexChanged"></telerik:RadComboBox>--%>
            <telerik:RadComboBox ID="cboAGENTE_ADUANA" EnableLoadOnDemand="true" AllowCustomText="true" runat="server" Width="213px" OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
            <asp:ImageButton runat="server" ID="img_adicionar" Width="25px" ImageUrl="~/Images/plus.png" OnClientClick="ShowExisting3();return false"/>


<%--            <telerik:RadTextBox ID="RtxtAGENTE_ADUANA" MaxLength="200" runat="server" Width="263px" EmptyMessage="Empresa"></telerik:RadTextBox>--%>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Persona Aduana:" runat="server" Width="120px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtPERSONA_ADUANA" MaxLength="50" runat="server" Width="263px" EmptyMessage="Persona"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="Valor&nbspDrop&nbspOff:" runat="server" Width="100px"> </asp:Label>
            <%--<telerik:RadNumericTextBox ID="RNtxVALOR_DROP" MaxLength="500" runat="server" Width="263px" Value="0">--%>
            <telerik:RadNumericTextBox ID="RNtxVALOR_DROP" MaxLength="500" runat="server" Width="263px">
                <NumberFormat ZeroPattern="n" GroupSeparator=""></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="Confirmación de Liberación:" runat="server" Width="263px"></asp:Label>
            <%--            <telerik:RadCheckBox ID="XRCheckBox2" runat="server" AutoPostBack="false" AccessKey="1" width=20px style="border-style: outset; border-color: #CCCCCC; width: 233px;"/>  --%>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px; background-color: #FFE6E6;">
                <asp:CheckBox ID="XRCheckBox2" runat="server" AccessKey="1" />
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="No. Formulario 651:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_FORMULARIO" MaxLength="200" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="No.Autoriza Continuación Viaje:" runat="server" Width="250px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtAUTO_COTINUA_VIAJE" MaxLength="50" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="Transportador:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNOM_TRANSPORTADOR" MaxLength="100" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="No.OTM:" runat="server" Width="250px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERODEOTM" MaxLength="50" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label31" Text="No. Manifiesto:" runat="server" Width="200px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_MANIFIESTO" MaxLength="200" runat="server" Width="263px" BackColor="#FFE6E6" OnTextChanged="RtxtNUM_MANIFIESTO_TextChanged"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label33" Text="Fecha Manifiesto:" runat="server" Width="150px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFEC_MANIFIESTO" TimePopupButton-Visible="false" DateInput-Width="500px" runat="server" ClientEvents-OnDateSelected="OnDateSelected" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" DateInput-BackColor="#FFE6E6" OnSelectedDateChanged="RdteFEC_MANIFIESTO_SelectedDateChanged">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label34" Text="Bandera:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboORIGCARGA" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" BackColor="#FFE6E6" OnSelectedIndexChanged="cboORIGCARGA_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Archivos:" runat="server" Width="100px"> </asp:Label>
            <asp:ListBox runat="server" ID="FlstListaRuta" Width="263px" Height="157px" ForeColor="#26629D" Font-Underline="True" OnSelectedIndexChanged="FlstListaRuta_SelectedIndexChanged" AutoPostBack="true" OnClientSelectedIndexChanged="window.WebForm_OnSubmit = function() {return true;}"></asp:ListBox>
            <%--<telerik:RadCheckBox ID="XRchkDescarga" runat="server" Text="Activar Descargas"  AutoPostBack="true"></telerik:RadCheckBox> --%>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Observaciones:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="XRtxtObservaciones" MaxLength="500" runat="server" Width="850px" TextMode="MultiLine" Height="57px"></telerik:RadTextBox>
            <telerik:RadTextBox ID="RtxtObservaciones" MaxLength="500" runat="server" Width="850px" TextMode="MultiLine" Height="100px" Enabled="false" EmptyMessage="Sin Historial" EmptyMessageStyle-Font-Italic="true" BackColor="#eaeaea" ScrollBars="Both"></telerik:RadTextBox>

            <div style="width: 850px">
                <div style="width: 850px; height: 4px"></div>
                <asp:Label ID="Label16" Text="Valor&nbspDeposito:" runat="server" Width="95px"> </asp:Label>
                <telerik:RadNumericTextBox ID="RNtxVALOR_DEPOSITO" MaxLength="30" runat="server" Width="180px" Value="0">
                    <NumberFormat ZeroPattern="n" GroupSeparator=""></NumberFormat>
                </telerik:RadNumericTextBox>
            </div>

        </div>
        <div class="col-md-3">
            <div style="width: 263px"></div>
            <asp:Label ID="Label8" Text="" runat="server" Width="100px"> </asp:Label>
        </div>
        <div class="col-md-3">
        </div>
        <div class="col-md-3">
        </div>


    </div>

    <div style="height: 5px">
    </div>
    <div>
        <%-- Stiker="EMG_RptStiker"  se quita miestras se crea el stiker para el file--%>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" CampXDefectcab="BLOQUEAR=0;FECH_ENVIO=?D;ANULADO=0;DOCUMEN=FL" CargaArchivo="" FiltCod="FILTKEY" TipoDocument="FL:NUMERO" CodigosGen="004" Adjuntar="true" GuardarYNuevo="No" />
        <telerik:RadTextBox ID="RtxtBLEMI_ORIG" runat="server" Width="263px" MaxLength="20" Enabled="false"></telerik:RadTextBox>
        <telerik:RadTextBox ID="XRtxtUsuario" MaxLength="30" runat="server" Width="263px" ReadOnly="true"></telerik:RadTextBox>
    </div>
        <div class="auto-style1" style="float: left">
        <asp:Button ID="Btnuevo" runat="server" Text="Nuevo" OnClick="Btnuevo_Click" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" />
        <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClientClick="onSaveButtonClick()" OnClick="BtnGuardar_Click" ValidationGroup="lookupedit" CausesValidation="true" />    
<%--        <asp:ImageButton ID="BtnEmail" runat="server" Visible="false" ImageUrl="~/Images/ImgEmail.jpg" Height="43px" Width="67px" OnClientClick="ShowExisting1();return false" CssClass="icon" />
        <asp:ImageButton ID="BtnReporte" runat="server" Visible="false" ImageUrl="~/Images/prinreport.png" Height="43px" Width="67px" OnClientClick="ShowExisting2();return false" />

        <div style="height: 10px"></div>--%>

    </div>


    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false" OnClientShow="onOpenRadW">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="E-mail" Behaviors="Maximize">
            </telerik:RadWindow>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow3" runat="server" ShowContentDuringLoad="false" MinHeight="300px" Width="600px"
                Height="100%" Title="Crear nuevo agente" Behaviors="Default" Modal="true">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
r>

    <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RadWindow1.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadWindow1.ClientID %>');
            <%--var btnsalir = $find('<%=BtnGenerar.ClientID %>');--%>

            btnsalir.click();
            Wradwindow.close();
        }


    </script>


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

        function onSaveButtonClick() {
            var control_observ = document.getElementById('ctl00_MainContent_RtxtObservaciones');
            var hiddenField = document.getElementById('<%= HiddenObservaciones.ClientID %>');
            if (control_observ && hiddenField) {
                hiddenField.value = control_observ.value;
                return true; // Permite el PostBack
            } else {
               
                return false; // Evita el PostBack si no se encuentra el control
            }         
          
        }

        function onOpenRadW(){
            var modalBackground = document.createElement("div");
            modalBackground.className = "modal-background";
            document.body.appendChild(modalBackground);

            // Abre el RadWindow
            var radWindow = $find("<%= RadWindow3.ClientID %>");
            radWindow.show();
        }

        function onClientClose(sender, args) {
            args.set_cancel(true);
        }





    </script>   

</asp:Content>


