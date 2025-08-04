<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmHojaVidaCliente.aspx.cs" Inherits="GrupoCargo.ModCXC.frmHojaVidaCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="HOJA VIDA CLIENTE" llave="TERCERO" selectquery="TERCERO,SUCURSAL,CONTACTO" CodigosGen="015,016,017" />
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label18" Text="Tercero" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboTERCERO_ItemsRequested" DropDownWidth="300" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label2" Text="Sucursal:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboSUCURSAL" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cboSUCURSAL_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label4" Text="Dias de Credito:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTIPO_PAGO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label23" Text="No. Cuotas:" runat="server" Width="100px" EmptyMessage="">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RtxnTPO_CUOTAS" runat="server" Width="263px" Value="0" MaxLength="2">
                    <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
                </telerik:RadNumericTextBox>
            </div>
        </div>
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label3" Text="Direccion:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtDIRECCI" runat="server" Width="263px" MaxLength="100"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label1" Text="Telefono:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTELEFONO" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label6" Text="Ciudad de Cobro:" runat="server" Width="160px">
                </asp:Label>
                <telerik:RadComboBox ID="cboCIUDAD" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label9" Text="Cupo Credito:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RTxnCUPO_CRED" runat="server" Width="263px" Value="0" MaxLength="15">
                    <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
                </telerik:RadNumericTextBox>
            </div>
        </div>
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label5" Text="Email Cliente:" runat="server" Width="130px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtEMAIL" runat="server" Width="263px"></telerik:RadTextBox>
            </div>

            <div class="col-md-3">
                <asp:Label ID="Label7" Text="Comercial:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboVENDEDOR" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label13" Text="Fecha&nbspDocumentos:" runat="server" Width="100px" EmptyMessage="Seleccione fecha de obligacion...">
                </asp:Label>
                <telerik:RadDateTimePicker ID="RdteFECHA" Width="263px" runat="server">
                </telerik:RadDateTimePicker>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label8" Text="Zona:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="CboZONA" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label14" Text="Nombre Tesorero:" runat="server" Width="130px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtNMBTESORE" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label15" Text="Email Tesorero:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtEMLTESORER" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label16" Text="Telf. Tesorero:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTELTESORE" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label11" Text="Nombre Contacto:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtCONTACTO" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label12" Text="Cargo Contacto:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtCARGO_CONT" runat="server" Width="263px" MaxLength="25"></telerik:RadTextBox>
            </div>


            <div class="col-md-3">
                <asp:Label ID="Label41" Text="Documentos:" runat="server" Width="100px"> </asp:Label>
                <telerik:RadComboBox ID="cboDOCUMENTOS" runat="server" Width="263px" EmptyMessage="Seleccione..." CheckBoxes="true" EnableCheckAllItemsCheckBox="true"   OnItemsRequested="cboDOCUMENTOS_ItemsRequested" EnableVirtualScrolling="True">
                    <Localization AllItemsCheckedString="Todos los Documentos Seleccionados" CheckAllString="Seleccionar todos los documentos" /> 
                             
                </telerik:RadComboBox>
            </div>


            <div class="col-md-3">
                <asp:Label ID="Label10" Text="Observacion:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtOBSERVACIO" runat="server" Width="492px"></telerik:RadTextBox>
            </div>
        </div>

        <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
            Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
            Position="Center" ShowCloseButton="true">
        </telerik:RadNotification>
        <div>
            <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="015,016,017" CampXDefect="BLOQUEAR=0" CampXDefectcab="TIPO_CLIEN=;NUM_LISTA=0;DTO=0;NUM_CUOTAS=1;POR_DESC=0;AGEN_RETEN=0;CAL_INTE=;C_BLOQUEO=0;GRUPO_CLIE=;VALOR_ICA=0;BLOQUEAR=0" />
        </div>
    </div>
</asp:Content>

