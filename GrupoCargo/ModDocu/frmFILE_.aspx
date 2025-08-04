<%@ Page Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmFILE_.aspx.cs" Inherits="GrupoCargo.ModDocu.frmFILE_" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="FILE" llave="CODIGO,DOCUMEN,NUMERO" selectquery="CODIGO__FILE,COD_CUST__NIT CLIENTE,DOCUMEN__DOCUMENTO,NUMERO,Bl_Hijo__HBL,COD_VEND__VENDEDOR" CodigosGen="018,002,003,004,030" CamposRequerid="CODIGO,COD_CUST" />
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
            <telerik:RadTextBox ID="RtxtCODIGO" runat="server" Width="250px" MaxLength="20" ReadOnly="true">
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
            <asp:ImageButton ID="IBtnAgregaDetCargo" runat="server" ImageUrl="~/Images/curvaabajo2.JPEG" Height="17px" Width="20px" ToolTip="Agregar Detalles de Cargos" OnClick="IBtnAgregaDetCargo_Click" Visible="true"/>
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
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" CampXDefectcab="BLOQUEAR=0" CargaArchivo="" TipoDocument="FL:NUMERO" FiltCod="FILTFILE" CodigosGen="018,002,003,004,030" EnviaEmail="true" Adjuntar="true"/>       
        <telerik:RadTextBox ID="RtxtBLEMI_ORIG" runat="server" Width="250px" Enabled="false"></telerik:RadTextBox>
        <telerik:RadTextBox ID="XRtxtUsuario" MaxLength="30" runat="server" Width="250px" ReadOnly="true"></telerik:RadTextBox>
         <telerik:RadTextBox ID="RtxtDOCUMEN" runat="server" Width="250px" Text="FL" Enabled="false"></telerik:RadTextBox>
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


