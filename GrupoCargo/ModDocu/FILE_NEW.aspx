<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="FILE_NEW.aspx.cs" Inherits="GrupoCargo.ModDocu.FILE_NEW" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="FILE" llave="DOCUMEN,NUMERO" selectquery="CODIGO__FILE,COD_CUST__NIT CLIENTE,DOCUMEN__DOCUMENTO,NUMERO,Bl_Hijo__HBL,COD_VEND__VENDEDOR" CodigosGen="018,002,003,004,030" CamposRequerid="COD_CUST" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RNotifi" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
     <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false"  EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" InitialBehaviors="Default" Width="70%" Height="70%" >
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>

    <div class="row g-1">
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label26" Text="Numero:" runat="server" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO" runat="server" Width="250px"></telerik:RadTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label1" Text="File:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtCODIGO" runat="server" Width="250px" OnTextChanged="RtxtCODIGO_TextChanged" AutoPostBack="true" ReadOnly="false" >
            </telerik:RadTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label28" Text="Fecha File:" runat="server" > </asp:Label>
            <telerik:RadDateTimePicker ID="RdteDATE_CRT" TimePopupButton-Visible="false" runat="server" Width="250px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" Enabled="false"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label41" Text="No Orden:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtFILE_APLL" runat="server" Width="250px" MaxLength="25"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label18" Text="Nit Cliente(Consignee)" runat="server"  ToolTip="Nit sin digito de Verificación"> </asp:Label>
            <telerik:RadComboBox ID="cboCOD_CUST" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Nit sin digito de verificación" OnItemsRequested="cboGeneral_ItemsRequested" DataValueField="0" ToolTip="Nit sin digito de Verificación" onkeypress="return check(event)">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label17" Text="Cotizacion:" runat="server"  ToolTip="Agregar Detalles de Cargos" Visible="true">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_QUOTE" runat="server" Width="230px" Visible="true"></telerik:RadTextBox>
            <%--<asp:ImageButton ID="IBtnAgregaDetCargo" runat="server" ImageUrl="~/Images/curvaabajo2.JPEG" Height="17px" Width="20px" ToolTip="Agregar Detalles de Cargos" OnClick="IBtnAgregaDetCargo_Click" Visible="true"/>--%>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label21" Text="Numero Fen:" runat="server" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDELI_CUS" runat="server" Width="250px"></telerik:RadTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label32" Text="Tipo File:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="XcboBQ_MADRE" runat="server" AppendDataBoundItems="true" Width="250px"  EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label24" Text="EXP IMP:" runat="server" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtEXP_IMP" runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label53" Text="Valor Mcia:" runat="server" >
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxtMCIA" runat="server" Width="250px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label39" Text="FECHA REAL ZARPE(ETD):" runat="server" >
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteREAL_SAIL" runat="server" Width="250px" TimePopupButton-Visible="false" MinDate="1899-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label22" Text="Fecha Estimada Arrivo (ETA):" runat="server" > </asp:Label>
            <telerik:RadDateTimePicker ID="RdteEST_ARRIVE" TimePopupButton-Visible="false" DateInput-Width="500px" runat="server" ClientEvents-OnDateSelected="OnDateSelected" Width="250px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label9" Text="Fecha Actual Arrivo (ATA):" runat="server" > </asp:Label>
            <telerik:RadDateTimePicker ID="RdteREAL_ARR" TimePopupButton-Visible="false" DateInput-Width="500px" runat="server" Width="250px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label70" Text="Puerto Origen:" runat="server" > </asp:Label>
            <telerik:RadComboBox ID="cboPORT_ORIG" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label19" Text="Puerto Destino:" runat="server" > </asp:Label>
            <telerik:RadComboBox ID="cboPORT_DEST" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label25" Text="Modalidad:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboTOM" runat="server" Width="250px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label44" Text="Incoterm:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboINCOTER" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label45" Text="Aereo Origen:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboAIR_ORIG" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label46" Text="Aereo Destino:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboAIR_DEST" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label40" Text="Linea Maritima:" runat="server" > </asp:Label>
            <telerik:RadComboBox ID="cboVOYAGE_APL" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label7" Text="Buque:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtVESSEL" runat="server" Width="250px" ReadOnly="false"></telerik:RadTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label29" Text="Viaje:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtVOYAGE" runat="server" Width="250px" ></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label14" Text="Muelle Descargue:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtSITIO_DESCARGUE"  runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label2" Text="HBL:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtBl_Hijo" runat="server" Width="230px"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBuscarHBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBuscarHBL_Click" />
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label3" Text="MBL:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtBL_MASTER" runat="server" Width="230px" OnTextChanged="RtxtBL_MASTER_TextChanged" AutoPostBack="true"></telerik:RadTextBox>
            <asp:ImageButton ID="ImbBucarMBL" runat="server" Width="20px" ImageUrl="~/Images/buscar.png" OnClick="ImbBucarMBL_Click" />
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label10" Text="OTM:" runat="server" >
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width:250px;">
                <asp:CheckBox ID="ChkCNS" runat="server" AccessKey="1" />
            </div>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label11" Text="Tipo OTM:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtSERVICE_LEVEL"  runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label36" Text="Dias Libres:" runat="server" > </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxDIAS_LIBRES" runat="server" Width="250px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>


        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label13" Text="Inspección" runat="server" > </asp:Label>
            <telerik:RadComboBox ID="cboINSPE_AUTO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>

        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label27" Text="Prealer:" runat="server" >
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdtePREALER" runat="server" Width="250px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>


        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label4" Text="Disposición De La Carga:" runat="server" > </asp:Label>
            <telerik:RadComboBox ID="cboDISPOSICION" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label47" Text="Operativo:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboOPERATIVO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested"></telerik:RadComboBox>
        </div>


        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label23" Text="Vendedor:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="cboCOD_VEND" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-2">

            <asp:Label Width="220px" ID="Label12" Text="Usuario:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtUSUARIO_ACI" MaxLength="30" runat="server" Width="250px" ReadOnly="true"></telerik:RadTextBox>
        </div>

    </div>
    <div class="row g-1">
        <div class="col-md-2">

            <asp:Label Width="220px" ID="Label15" Text="Agente Aduana:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="RtxtAGENTE_ADUANA" MaxLength="200" runat="server" Width="250px" EmptyMessage="Empresa"></telerik:RadTextBox>
            <telerik:RadTextBox ID="RtxtPERSONA_ADUANA" MaxLength="50" runat="server" Width="250px" EmptyMessage="Persona"></telerik:RadTextBox>
            <asp:Label Width="220px" ID="Label6" Text="Archivos:" runat="server" > </asp:Label>
            <asp:ListBox runat="server" ID="FlstListaRuta" Width="250px" Height="96px" ForeColor="#26629D" Font-Underline="True" OnSelectedIndexChanged="FlstListaRuta_SelectedIndexChanged" AutoPostBack="true" OnClientSelectedIndexChanged="window.WebForm_OnSubmit = function() {return true;}"></asp:ListBox>
            <telerik:RadCheckBox ID="XRchkDescarga" runat="server" Text="Activar Descargas" AutoPostBack="false"></telerik:RadCheckBox> 
            <div>
                <asp:ImageButton ID="ButtonRefrescar" runat="server" Width="20px" ImageUrl="~/Images/refrescar.png" OnClick="BtnCargaExcelFile" />
                 <asp:Label Width="220px" ID="Label52" Text="Refrescar Adjuntos:" runat="server"> </asp:Label>            
            </div>
        </div>        
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label5" Text="Observaciones:" runat="server" > </asp:Label>
            <telerik:RadTextBox ID="XRtxtObservaciones" MaxLength="500" runat="server" Width="250px" TextMode="MultiLine" Height="57px"></telerik:RadTextBox>
            <telerik:RadTextBox ID="RtxtObservaciones" MaxLength="500" runat="server" Width="250px" TextMode="MultiLine" Height="115px" Enabled="false" EmptyMessage="Sin Historial" EmptyMessageStyle-Font-Italic="true" BackColor="#eaeaea"></telerik:RadTextBox>

            <div style="width: 850px">
                <%--<div style="width: 850px; height: 4px"></div>--%>
                <div >
                    <telerik:RadTextBox ID="RtxtPROYECTO" runat="server" Width="250px"></telerik:RadTextBox>
                </div>
            </div>

        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label8" Text="Shipper:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="XcboCLT" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCLT_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="250px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label35" Text="Notify:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="XcboNTF" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboNTF_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtNTF" runat="server" Width="250px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label37" Text="Consignatario:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="XcboCONSIG" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCONSIG_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCONSIG" runat="server" Width="250px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label38" Text="Forwarder:" runat="server" >
            </asp:Label>
            <telerik:RadComboBox ID="XcboFWDAGREFER" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboFWDAGREFER_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtFWDAGREFER" runat="server" Width="250px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label33" Text="Facturado:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkFACTURA" runat="server" Enabled="false" AccessKey="1" />
            </div>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label34" Text="Consolidado:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkCONSOLIDADO" runat="server" AutoPostBack="true" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-2">

            <asp:Label Width="220px" ID="Label16" Text="Cerrado:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkCERRADO" runat="server" Enabled="false" AccessKey="1" />
            </div>

            <%--           <asp:CheckBox ID="ChkCERRADO" runat="server" Enabled="false" AccessKey="1" Text="Cerrado    " />
           <asp:CheckBox ID="ChkANULADO" runat="server" AccessKey="1" Text="Anulado" />--%>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label20" Text="ANULADO:" runat="server"  Font-Size="9pt">
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkANULADO" runat="server" AccessKey="1" />
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label42" Text="Tasa:" runat="server" >
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxTASA" runat="server" Width="250px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>

            </telerik:RadNumericTextBox>
            <div style="margin-left:100px">
            </div>
            <asp:Label Width="220px" ID="Label49" Text="" runat="server"  TabIndex="3"> </asp:Label>         
            <asp:Label Width="220px" ID="Label51" Text="" runat="server"  TabIndex="3"> </asp:Label>           
          
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label30" Text="Tipo Tasa:" runat="server" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCURRENCY" runat="server" Width="263px"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label43" Text="Nombre Coloader:" runat="server" >
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNOM_COLOAD" MaxLength="30" runat="server" Width="250px" ReadOnly="false"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label48" Text="Aprobado Para Cierre:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkAPROBADO" runat="server" AccessKey="1" OnCheckedChanged="ChkAPROBADO_CheckedChanged" AutoPostBack="true" />
                <telerik:RadDateTimePicker ID="RdteFECH_ENVIO" runat="server" Width="250px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31" Enabled="false"></telerik:RadDateTimePicker>
            </div>
        </div>

        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label31" Text="Enviar Para Facturar:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:CheckBox ID="ChkENVIO_FACT" runat="server" Enabled="true" AccessKey="1" OnCheckedChanged="ChkENVIO_FACT_CheckedChanged" AutoPostBack="true" />
                <telerik:RadDateTimePicker ID="RdteFECHA_ENVIO_FACT" runat="server" Width="250px" TimePopupButton-Visible="false" MinDate="1800-01-01" MaxDate="2599-12-31" Enabled="false"></telerik:RadDateTimePicker>
            </div>           
        </div>
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label50" Text="Tracking Link:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:LinkButton runat="server" id="LinkButton1" OnClick="LinkButtonClick"/>         
            </div>           
        </div>

    </div>
    <div class="row">
        <div class="col-md-2">
            <asp:Label Width="220px" ID="Label54" Text="Datos Adicionales:" runat="server" >
            </asp:Label>
            <div style="border: thin solid #CCCCCC; width:250px">
                <asp:LinkButton runat="server" id="LinkButton2" OnClick="LinkButton2_Click" Text="Datos adicionales FEN"/>         
            </div>           
        </div>
    </div>

    <div class="col-md-2">
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" CampXDefectcab="BLOQUEAR=0" CargaArchivo="" TipoDocument="FL:NUMERO" FiltCod="FILTFILE" CodigosGen="" EnviaEmail="true" Adjuntar="true" Visible="false"/>       
        <telerik:RadTextBox ID="RtxtBLEMI_ORIG" runat="server" Width="250px" Enabled="false"></telerik:RadTextBox>
        <telerik:RadTextBox ID="XRtxtUsuario" MaxLength="30" runat="server" Width="250px" ReadOnly="true"></telerik:RadTextBox>
         <telerik:RadTextBox ID="RtxtDOCUMEN" runat="server" Width="250px" Text="FL" Enabled="false"></telerik:RadTextBox>
    </div>    

    <telerik:RadTabStrip RenderMode="Lightweight" ID="RadTabStrip1" SelectedIndex="0" runat="server" MultiPageID="RadMultiPage1" ClickSelectedTab="true" OnTabClick="RadTabStrip1_TabClick">
        <Tabs>
            <telerik:RadTab runat="server" Text="Detalle de Carga" PageViewID="RadPageView1" >
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="detalle de Cargos" PageViewID="RadPageView2" >
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Relacion de Documentos" PageViewID="RadPageView3">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Actividades" PageViewID="RadPageView4">
            </telerik:RadTab>
            <telerik:RadTab runat="server" Text="Facturas Proveedores" PageViewID="RadPageView5" >
            </telerik:RadTab>
        </Tabs>
    </telerik:RadTabStrip>

    <div style="overflow-x: auto; max-width: 100%;">
        <telerik:RadMultiPage ID="RadMultiPage1" runat="server" SelectedIndex="0" Width="100%">

            <!-- Detalle de Carga -->
            <telerik:RadPageView ID="RadPageView1" runat="server">
                <div style="display: flex; align-items: center; height: 30px; background-color:#f2f2f2" >
                    <asp:Button runat="server" ID="btnAdCarga" BackColor="#f2f2f2" Text="Adicionar Registro..." ForeColor="Black" OnClick="btnAdCarga_Click" BorderStyle="None" Font-Size="12px" class="btn btn-secondary"/>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvDetalleCarga" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover" 
                        OnRowEditing="gvDetalleCarga_RowEditing"
                        OnRowUpdating="gvDetalleCarga_RowUpdating"
                        OnRowCancelingEdit="gvDetalleCarga_RowCancelingEdit"
                        OnRowCommand="gvDetalleCarga_RowCommand" OnRowDataBound="gvDetalleCarga_RowDataBound" >

                        <Columns>

                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center"  HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtDESCRIPCION" runat="server" Text='<%# Bind("DESCRIPCION") %>' CssClass="form-control" Font-Size="10px" Width="250px" /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="contenedor" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtCONTENEDOR" runat="server" Text='<%# Bind("CONTENEDOR") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No. Pqt" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtPQT" runat="server" Text='<%# Bind("PQT","{0:N0}") %>' CssClass="form-control" Font-Size="10px"  Width="80px" /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Peso KG" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtPESO" runat="server" Text='<%# Bind("PESO", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Volumen M3" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtVOLUMEN" runat="server" Text='<%# Bind("VOLUMEN", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tipo de Carga" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:DropDownList ID="cboTIPOCARGA" runat="server" CssClass="form-select" Font-Size="10px">
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tam Cnt" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                <asp:DropDownList ID="cboTAMANO" runat="server" CssClass="form-select" Text='<%# Eval("TAMANO")%>' AutoPostBack="true" Font-Size="10px" Width="90px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="20" Value="20" />
                                    <asp:ListItem Text="40" Value="40" />
                                    <asp:ListItem Text="40HC" Value="40HC" />
                                    <asp:ListItem Text="45" Value="45" />
                                    <asp:ListItem Text="20" Value="1" />
                                    <asp:ListItem Text="40" Value="3" />
                                    <asp:ListItem Text="45" Value="4" />
                                </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tipo Cnt" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:DropDownList ID="cboTIPO" runat="server" CssClass="form-select" Font-Size="10px" Width="90px" >
                                        <asp:ListItem Text="Seleccione..." Value="" />
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
<%--                            <asp:TemplateField HeaderText="U. Peso" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtUNDPESO" runat="server" Text='<%# Bind("UNDPESO") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="U Vol" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtUNDMEDID" runat="server" Text='<%# Bind("UNDMEDID") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtNUM_ITEM" runat="server" Text='<%# Bind("NUM_ITEM", "{0:N0}") %>' CssClass="form-control" Font-Size="10px"  Width="40px" /></ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </telerik:RadPageView>

            <!-- Detalle de Cargos -->
            <telerik:RadPageView ID="RadPageView2" runat="server">
                <div class="table-responsive">
                    <div style="display: flex; align-items: center; height: 30px; background-color:#f2f2f2" >
                        <asp:Button runat="server" ID="btnAdCargos" BackColor="#f2f2f2" Text="Adicionar Registro..." ForeColor="Black" OnClick="btnAdCargos_Click" BorderStyle="None" Font-Size="12px" class="btn btn-secondary"/>
                    </div>
                    <asp:GridView ID="gvDetalleCargos" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover" 
                        OnRowEditing="gvDetalleCargos_RowEditing"
                        OnRowUpdating="gvDetalleCargos_RowUpdating"
                        OnRowCancelingEdit="gvDetalleCargos_RowCancelingEdit"
                        OnRowCommand="gvDetalleCargos_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Aceptado" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkAceptado" runat="server" Enabled="false" Checked='<%# Eval("ACEPTADO").ToString() == "S" %>'/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtDescrip" runat="server" Text='<%# Bind("DESCRIP") %>' CssClass="form-control" Font-Size="10px" Width="250px"/></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cobro Por" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtCobroPor" runat="server" Text='<%# Bind("COBRO_POR") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Moneda" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtMoneda" runat="server" Text='<%# Bind("MONEDA") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Costo" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtCosto" runat="server" Text='<%# Bind("COST_PRP", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Venta" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtVenta" runat="server" Text='<%# Bind("VENT_PRP", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Margen" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtMargen" runat="server" Text='<%# Bind("MARG_PRP", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Ingreso" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                <asp:DropDownList ID="cboIngreso" runat="server" CssClass="form-select" Text='<%# Eval("INGRESO")%>' AutoPostBack="true" Font-Size="10px" Width="90px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="Propio" Value="P" />
                                    <asp:ListItem Text="Tercero" Value="T" />
                                </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IVA" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>                                
                                    <asp:DropDownList ID="cboIVA" runat="server" CssClass="form-select" Text='<%# Eval("IVA")%>' AutoPostBack="true" Font-Size="10px" Width="70px" >
                                        <asp:ListItem Text="Seleccione..." Value="" />
                                        <asp:ListItem Text="NO" Value="N" />
                                        <asp:ListItem Text="SI" Value="S" />
                                    </asp:DropDownList>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tarifa" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtTarifa" runat="server" Text='<%# Bind("COD_TARIFA") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Comentario" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtComentario" runat="server" Text='<%# Bind("COMENTARIO") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Facturado" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtFacturado" runat="server" Text='<%# Bind("FACTURADO") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cotización" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate><asp:TextBox ID="txtCotizacion" runat="server" Text='<%# Bind("NRO_COTIZACION") %>' CssClass="form-control" Font-Size="10px"  /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtNUM_ITEM" runat="server" Text='<%# Bind("NUM_ITEM", "{0:N0}") %>' CssClass="form-control" Font-Size="10px"  Width="40px" /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White">
                                <ItemTemplate><asp:TextBox ID="txtCGO" runat="server" Text='<%# Bind("CGO") %>' CssClass="form-control" Font-Size="10px"  Width="40px" /></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div> 

            </telerik:RadPageView>

            <!-- Relación de Documentos -->
            <telerik:RadPageView ID="RadPageView3" runat="server">
                <div class="table-responsive">
                    <div style="display: flex; align-items: center; height: 30px; background-color:#f2f2f2" >
                        <asp:Button runat="server" ID="btnAdDocumentos" BackColor="#f2f2f2" Text="Adicionar Registro..." ForeColor="Black" OnClick="btnAdDocumentos_Click" BorderStyle="None" Font-Size="12px" class="btn btn-secondary" />
                    </div>
                    <asp:GridView ID="gvRelacionDocumentos" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover" DataKeyNames="CODIGO"
                        OnRowEditing="gvRelacionDocumentos_RowEditing"
                        OnRowUpdating="gvRelacionDocumentos_RowUpdating"
                        OnRowCancelingEdit="gvRelacionDocumentos_RowCancelingEdit"
                        OnRowCommand="gvRelacionDocumentos_RowCommand">

                        <Columns>
                            <asp:TemplateField HeaderText="Código" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCodigoDoc" runat="server" Text='<%# Bind("CODIGO") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDescrip" runat="server" Text='<%# Bind("DESCRIP") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Factura" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtFactura" runat="server" Text='<%# Bind("FACTURA") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtValor" runat="server" Text='<%# Bind("VALOR", "{0:N2}") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </telerik:RadPageView>

            <!-- Actividades -->
            <telerik:RadPageView ID="RadPageView4" runat="server">
                <div class="table-responsive">
                    <div style="display: flex; align-items: center; height: 30px; background-color:#f2f2f2" >
                        <asp:Button runat="server" ID="btnAdActividad" BackColor="#f2f2f2" Text="Adicionar Registro..." ForeColor="Black" OnClick="btnAdActividad_Click" BorderStyle="None" Font-Size="12px" class="btn btn-secondary"/>
                    </div>
                    <asp:GridView ID="gvActividades" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover" DataKeyNames="CODIGO"
                        OnRowEditing="gvActividades_RowEditing"
                        OnRowUpdating="gvActividades_RowUpdating"
                        OnRowCancelingEdit="gvActividades_RowCancelingEdit"
                        OnRowCommand="gvActividades_RowCommand">

                        <Columns>

                            <asp:TemplateField HeaderText="Código" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCodigoAct" runat="server" Text='<%# Bind("CODIGO") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Descripción" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Text='<%# Bind("DESCRIP") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Fecha Estimada" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtEstimada" runat="server" Text='<%# Bind("ESTIMADA", "{0:yyyy-MM-dd}") %>' CssClass="form-control" Font-Size="10px"  TextMode="Date" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Fecha Real" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtReal" runat="server" Text='<%# Bind("REAL", "{0:yyyy-MM-dd}") %>' CssClass="form-control" Font-Size="10px"  TextMode="Date" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Alarma" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtALARMA" runat="server" Text='<%# Bind("ALARMA") %>' CssClass="form-control" Font-Size="10px"/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mostrar" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtMOSTRAR" runat="server" Text='<%# Bind("MOSTRAR") %>' CssClass="form-control" Font-Size="10px" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Observacion" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtOBSERVACIO" runat="server" Text='<%# Bind("OBSERVACIO") %>' CssClass="form-control" Font-Size="10px"  />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </telerik:RadPageView>

            <!-- Facturas Proveedores -->
            <telerik:RadPageView ID="RadPageView5" runat="server">
                <div class="table-responsive">
                    <div style="display: flex; align-items: center; height: 30px; background-color:#f2f2f2" >
                        <asp:Button runat="server" ID="btnAdFacturas" BackColor="#f2f2f2" Text="Adicionar Registro..." ForeColor="Black" OnClick="btnAdFacturas_Click" BorderStyle="None" Font-Size="12px" class="btn btn-secondary"/>
                    </div>
                    <asp:GridView ID="gvFacturasProveedores" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover"
                    OnRowEditing="gvFacturasProveedores_RowEditing"
                    OnRowUpdating="gvFacturasProveedores_RowUpdating"
                    OnRowCancelingEdit="gvFacturasProveedores_RowCancelingEdit"
                    OnRowCommand="gvFacturasProveedores_RowCommand">

                    <Columns>

                        <asp:TemplateField HeaderText="Tercero" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtTerceroProv" runat="server" Text='<%# Bind("TERCERO") %>' CssClass="form-control" Font-Size="10px"  />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtNombre" runat="server" Text='<%# Bind("NOMBRE") %>' CssClass="form-control" Font-Size="10px"  />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Factura" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtNumeroFac" runat="server" Text='<%# Bind("NUMERO_FAC") %>' CssClass="form-control" Font-Size="10px"  />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtFecha" runat="server" Text='<%# Bind("FECHA", "{0:yyyy-MM-dd}") %>' CssClass="form-control" Font-Size="10px"  TextMode="Date" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Aprobado" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtAprobado" runat="server" Text='<%# Bind("APROBADO") %>' CssClass="form-control" Font-Size="10px"  />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Valor" HeaderStyle-Font-Size="11px" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#4994a0" HeaderStyle-ForeColor="White" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtValor" runat="server" Text='<%# Bind("VALOR") %>' CssClass="form-control" Font-Size="10px"  />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
                </div>
            </telerik:RadPageView>

        </telerik:RadMultiPage>
        <div>
            <div class="row">
                <div class="col-md-3">
                    <asp:Button runat="server" ID="btnGrabarInf" CssClass="btn btn-secondary" BackColor="#4994a0" Text="Grabar Informacion..." OnClick="btnGrabarInf_Click" ForeColor="White"  />
                </div>
                <div class="col-md-3">
                    <asp:ImageButton runat="server" ID="btnCorreo" Visible="false" CssClass="btn btn-secondary" BackColor="#4994a0" Text="" OnClientClick="ShowExisting1();return false" ForeColor="White"  />
                </div>
            </div>
        </div>
    </div>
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

</asp:Content>
