<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmDemoras.aspx.cs" Inherits="GrupoCargo.ModLogi.frmDemoras" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="LIQUIDAR MORAS DE CONTENEDORES" llave="TIPO_DOC,NUM_DOC" selectquery="FC_GEM__BL" CodigosGen="043" />
    </div>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
        EnableShadow="true" AutoCloseDelay="2000"
        Position="TopCenter" ShowCloseButton="true" ContentIcon="warning">
        <ContentTemplate>
            <asp:Button ID="btnOk" runat="server" Text="OK" OnClientClick="ShowExisting1();return false;ShowExisting2();return false" />
        </ContentTemplate>
    </telerik:RadNotification>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTIPO_DOC" MaxLength="2" runat="server" Width="263px" Text="LK" ReadOnly="true" TabIndex="2">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Consecutivo:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_DOC" runat="server" Width="263px" ReadOnly="true" TabIndex="4">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="BL:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboFC_GEM" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged" TabIndex="6">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="CLIENTE:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboCLIENTE" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCLIENTE_ItemsRequested" TabIndex="6" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Fecha:" runat="server" Width="100px" TabIndex="33"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_CREA" runat="server" Width="263px" TimePopupButton-Visible="false" MinDate="1900-01-01" TabIndex="34">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Buque:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtNAVE" runat="server" MaxLength="30" Width="263px"  TabIndex="10">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Linea:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="12" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Puerto:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboPUERTO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" TabIndex="14" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Viaje:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadTextBox ID="RtxtVIAJE" runat="server"  Width="263px" TabIndex="16">
            </telerik:RadTextBox>
        </div>
         <div class="col-md-3">
            <asp:Label ID="Label11" Text="descargue:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_DES" runat="server" Width="263px" TimePopupButton-Visible="false" DateInput-Width="500px" MinDate="1900-01-01" TabIndex="18">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Tasa:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true"  Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true"  >
            </telerik:RadComboBox>
        </div>
     </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="043" TipoDocument="LK:NUM_DOC" CampXDefect="BLOQUEAR=0;ANULADO=0;RVAL_DEM=0;RLAVADO=0;RREPARA=0;NEWSALDO=0;GIRA_CHEQ=;COD_CUENTA=;BL=;PUERTO=;SUBTOTAL=0;DROPOFF=0;RDROPOFF=0;MANIPULEO=0;RMANIPULEO=0;REPARA=0;LAVADO=0" CampXDefectcab="AGENTE=;RECALADA=0;DEPOSITO=0;FECH_DEP=?D;TOT_DEMOR=0;TOT_LAVADO=0;TOT_DEPOS=0;TOT_REPAR=0;FACTURO=N;GIRA_CHEQ=;DOC_FAC=;NUM_FAC=;ANULADO=0;TOT_DROP=0;TOT_MANIP=0;BLOQUEAR=0" />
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
    </script> 
</asp:Content>
