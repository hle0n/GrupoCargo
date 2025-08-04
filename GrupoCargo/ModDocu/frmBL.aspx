<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmBL.aspx.cs" Inherits="GrupoCargo.ModDocu.frmBL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="BILL OF LADING (BL)" llave="TDC,BLS" selectquery="BOOKING__SHIPMENT&nbspID&nbsp(FILE),BL_ORIG__BL,TER_FACT__TERCERO" CodigosGen="019,020"  />
    </div>

    <asp:Button ID="BtnVolver" runat="server" Text="Vover" OnClick="BtnVolver_Click" CssClass="btn btn-primary" Width="70px" Height="35px" Visible="false" BackColor="#00869E" />
    
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
        EnableShadow="true" AutoCloseDelay="2000"
        Position="TopCenter" ShowCloseButton="true" ContentIcon="warning">
        <ContentTemplate>
            <asp:Button ID="btnOk" runat="server" Text="OK" OnClientClick="ShowExisting1();return false;ShowExisting2();return false" />
        </ContentTemplate>
    </telerik:RadNotification>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Documento:" runat="server" Width="100px" TabIndex="1"></asp:Label>
            <telerik:RadCombobox ID="cboTDC" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="2">
            </telerik:RadCombobox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label7" Text="CONSECUTIVO:" runat="server" Width="100px" TabIndex="3"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBLS" runat="server" Width="270px" ReadOnly="true" TabIndex="4">
            </telerik:RadTextBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="BL:" runat="server" Width="100px" TabIndex="5"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBL_ORIG" runat="server" MaxLength="30" Width="270px" TabIndex="6">
            </telerik:RadTextBox>
        </div>
        <%--        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Recalada:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboRCL" MaxLength="6" runat="server" AutoPostBack="true" Dat" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboRCL_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="FILE:" runat="server" Width="100px" TabIndex="7"> </asp:Label>
            <telerik:RadComboBox ID="cboBOOKING" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged" TabIndex="8">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="BL MASTER:" runat="server" Width="100px" TabIndex="9"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBLMASTER" runat="server" MaxLength="30" Width="270px" TabIndex="10">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="BUQUE:" runat="server" Width="100px" TabIndex="11"> </asp:Label>
            <%--<telerik:RadComboBox ID="cboNAV" runat="server" AutoPostBack="true"  AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnTextChanged="cboNAV_TextChanged" TabIndex="12">--%>
            <telerik:RadTextBox ID="RtxtNAV" runat="server" MaxLength="30" Width="270px" TabIndex="12">
            </telerik:RadTextBox>
            <%--<telerik:RadComboBox ID="cboNAV__NAV" MaxLength="8" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >--%>
            <%--</telerik:RadComboBox>--%>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="LINEA:" runat="server" Width="100px" TabIndex="13"> </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="14">
                <%--<telerik:RadComboBox ID="cboLINEA__LNA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >--%>
            </telerik:RadComboBox>
        </div>
        <%--        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Puerto RCL:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboPRT_RCL__PRT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="VIAJE:" runat="server" Width="100px" TabIndex="15"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVIAJE" runat="server" Width="270px" TabIndex="16">
                <%--<telerik:RadTextBox ID="RtxtVIAJE__VJE" runat="server"  Width="270px">--%>
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="CLIENTE:" runat="server" Width="100px" TabIndex="17"> </asp:Label>
            <telerik:RadComboBox ID="cboTER_FACT" runat="server" AppendDataBoundItems="true" WaTextField="RECALADA:RCL" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="18">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="TOM:" runat="server" Width="100px" TabIndex="19"> </asp:Label>
            <telerik:RadComboBox ID="cboTOM" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="20">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="PTO DESCARGUE:" runat="server" Width="200px" TabIndex="21"> </asp:Label>
            <telerik:RadComboBox ID="cboDISCH" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="22">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="PTO CARGUE:" runat="server" Width="200px" TabIndex="23"> </asp:Label>
            <telerik:RadComboBox ID="cboPRT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="24">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label29" Text="DISPOSICION CARGA:" runat="server" Width="200px" TabIndex="21"> </asp:Label>
            <telerik:RadComboBox ID="cboBQ_MADRE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="44" DropDownWidth="400">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="DEPOSITO/ZONA FRANCA:" runat="server" Width="200px" TabIndex="21"> </asp:Label>
            <telerik:RadComboBox ID="cboPAYA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="44" DropDownWidth="400">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="FECHA BL:" runat="server" Width="100px" TabIndex="33"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFCB" runat="server" Width="270px" TimePopupButton-Visible="false" DateInput-Width="500px" MinDate="1900-01-01" TabIndex="34">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="CIUDAD RECIBO:" runat="server" Width="200px" TabIndex="35"> </asp:Label>
            <telerik:RadComboBox ID="cboPOV" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="36">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="PTO FINAL:" runat="server" Width="200px" TabIndex="37"> </asp:Label>
            <telerik:RadComboBox ID="cboPOF" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="38">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="SHIPPER:" runat="server" Width="100px" TabIndex="25"> </asp:Label>
            <telerik:RadComboBox ID="XcboCLT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack ="true" OnSelectedIndexChanged="XcboCLT_SelectedIndexChanged">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="270px" Height="100px" TextMode="MultiLine" TabIndex="26">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="NOTIFY:" runat="server" Width="100px" TabIndex="27"> </asp:Label>
            <telerik:RadComboBox ID="XcboNTF" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack ="true" OnSelectedIndexChanged="XcboNTF_SelectedIndexChanged">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtNTF" runat="server" Width="270px" Height="100px" TextMode="MultiLine" TabIndex="28">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="CONSIGNATARIO:" runat="server" Width="100px" TabIndex="29"> </asp:Label>
            <telerik:RadComboBox ID="XcboCONSIG" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack ="true" OnSelectedIndexChanged="XcboCONSIG_SelectedIndexChanged">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCONSIG" runat="server" Width="270px" Height="100px" TextMode="MultiLine" TabIndex="30">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="FORWARDER:" runat="server" Width="200px" TabIndex="31"> </asp:Label>
            <telerik:RadComboBox ID="XcboFWDAGREFER" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack ="true" OnSelectedIndexChanged="XcboFWDAGREFER_SelectedIndexChanged">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtFWDAGREFER" runat="server" Width="270px" Height="100px" TextMode="MultiLine" TabIndex="32">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="CIUDAD DE ENTREGA:" runat="server" Width="200px" TabIndex="39"> </asp:Label>
            <telerik:RadComboBox ID="cboLGE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="40">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="IMPO/EXPO:" runat="server" Width="100px" TabIndex="41"> </asp:Label>
            <telerik:RadComboBox ID="cboEXP_IMP" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="42">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="EMISION:" runat="server" Width="100px" TabIndex="43"> </asp:Label>
            <telerik:RadComboBox ID="cboPCR" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="46">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="DESCRIPCION:" runat="server" Width="100px" TabIndex="11"> </asp:Label>
            <telerik:RadTextBox ID="RtxtDESCRT" runat="server" MaxLength="200" Width="270px" TabIndex="48">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="CANT CNTRS:" runat="server" Width="100px" TabIndex="43"> </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnCAN_CONT" runat="server" IncrementSettings-InterceptMouseWheel="False" IncrementSettings-InterceptArrowKeys="False" Value="0" Width="270px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="TOTAL KG:" runat="server" Width="100px" TabIndex="43"> </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnKG_CNTR" runat="server" IncrementSettings-InterceptMouseWheel="False" IncrementSettings-InterceptArrowKeys="False" Value="0" Width="270px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="TOTAL M3:" runat="server" Width="100px" TabIndex="43"> </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnM3_CNTR" runat="server" IncrementSettings-InterceptMouseWheel="False" IncrementSettings-InterceptArrowKeys="False" Value="0" Width="270px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="TOTAL PQT:" runat="server" Width="100px" TabIndex="43"> </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnPESO_ORIG" runat="server" IncrementSettings-InterceptMouseWheel="False" IncrementSettings-InterceptArrowKeys="False" Value="0" Width="270px"></telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label7" Text="CONSECUTIVO:" runat="server" Width="100px" TabIndex="3"> </asp:Label>
            <telerik:RadTextBox ID="RtxtBLS" runat="server" Width="270px" ReadOnly="true" >
            </telerik:RadTextBox>
            <div style="margin-left:100px">
            </div>
             <asp:Label ID="Label30" Text="" runat="server" Width="100px" TabIndex="3"> </asp:Label>
            <asp:Button ID="ButtonExcel" runat="server" Text="Cargar Detalle Desde Excel" OnClick="BtnCargaExcelBL" CssClass="btn btn-primary" Width="200px" Height="35px" Visible="True" BackColor="#00869E"  />
       </div>         

    </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="019,020" TipoDocument="TDC:BLS" CampXDefect="TDC=BL" CampXDefectcab="COMENTARIO=;TBH=0;CFL=;PRT_RCL=;RCL=;TOTF=0;BLMEMO=0;TRANS=0;FLETA=0;DECLA=0;RATE=0;CURR=0;PREPA=0;COLLE=0;FACTURA=0;CERRADO=0;COMIS=0;KG_SUELTA=0;M3_SUELTA=0;EXC_THC=0;EXC_DFE=0;PREP_COMIS=0;COLL_COMIS=0;COMISGENER= ;ATTACHINFO= ;ATTACHFLAG=0;SUCUR_CLIE= ;TIENE_CORR=0;CGO_DSC=0;CODSHIPP= ;CODCONSIG= ;CODNOTIFY= ;ORIGCARGA= ;BROKERAGE= ;CODFRWAR= ;PUNTORIG= ;TERMEMBAR= ;OBL_DFE=0;ANEXo= ;PRO_IMPO=0;BLOQUEAR=0"/>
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
  <%--  <script type='text/javascript'>    
        
        function openPopUp() {
            var popup;
            popup = window.open("http://localhost:64342/ModLogi/frmCargaBlDesdeExcel.aspxEMPRESA=ZQBtAHAAeABzAHcAfAAqADIAMAAyADAAKgB8AEsARQBZACcAfAAqADMAKgB8AHwAKgA0AHMAcABvAG0AYgBvACoAfAA=", "My Window", "height=300,width=300");
            
        }
    </script>--%>


    <script type="text/javascript">

        $(document).ready(function () {
            /* Aquí podría filtrar que controles necesitará manejar,
             * en el caso de incluir un dropbox $('input, select');
             */
            tb = $('input,select');

            $(tb).keydown(enter2tab);
        });

        function enter2tab(e) {
            if (e.keyCode == 13) {
                cb = parseInt($(this).attr('tabindex'));

                if ($(':input[tabindex=\'' + (cb + 2) + '\']') != null) {
                    $(':input[tabindex=\'' + (cb + 2) + '\']').focus();
                    $(':input[tabindex=\'' + (cb + 2) + '\']').select();
                    e.preventDefault();
                    return false;
                }
            }
        }

        window.location.hash = "no-back-button";
        window.location.hash = "Again-No-back-button" //chrome
        window.onhashchange = function () { window.location.hash = "no-back-button"; }
    </script>
<%--    </div>--%>
</asp:Content>
