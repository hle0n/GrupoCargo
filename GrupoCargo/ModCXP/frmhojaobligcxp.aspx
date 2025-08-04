<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmhojaobligcxp.aspx.cs" Inherits="GrupoCargo.ModCXP.frmhojaobligcxp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Panel1" runat="server"></asp:Panel>

    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl2" Titulo="Hoja de obligaciones CXP" llave="COD_CUENTA,TERCERO,NUMERO_OBL,LNA" selectquery="TERCERO,NUMERO_OBL,COD_CUENTA,LNA,FILE_NUM" CodigosGen="012" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Cuenta No." runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCOD_CUENTA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Tipo..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Proveedor:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="250px" DataTextField="HOJAPROV:TERCERO" EnableLoadOnDemand="true" EmptyMessage="Seleccione Proveedor..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="N° Obligacion:" runat="server" Width="100px" EmptyMessage="Seleccione Linea Maritima...">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtNUMERO_OBL" runat="server" Width="250px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Linea Maritima:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLNA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Linea Maritima..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="No. FILE" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboFILE_NUM" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Tipo..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Ciudad:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCIUDAD" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Ciudad..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Recalada:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboRCL" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione recalada..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione documento..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Fecha:" runat="server" Width="100px" EmptyMessage="Seleccione fecha de obligacion...">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RDTPFECHA_OBL" Width="250px" runat="server">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Sucursal:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUCURSAL" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione sucursal..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Forma pago:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTIPO_PAGO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Tipo..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Centro Utilidad:" runat="server" Width="100px" EmptyMessage="Seleccione Linea Maritima...">
            </asp:Label>
            <telerik:RadComboBox ID="cboCEN_UTILID" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione centro de utilidad..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Subc. Utilidad:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUB_UTILID" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione subcentro de utilidad..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Centro Costo" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCEN_COSTO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione centro de costo..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Subc. Costo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUB_COSTO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione subcentro de costo..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Codigo Item:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCIT" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione codigo de item..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Cuota Inicial:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtINI_CUOTA" runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Valor Cuota::" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RTxnVAL_CUOTA" runat="server" Width="250px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="No. Cuotas:" runat="server" Width="100px" EmptyMessage="">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_CUOTAS" runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label27" Text="Total Debito:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RTxnTOT_DEBITO" runat="server" Width="250px"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Total Credito:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RTxnTOT_CREDIT" runat="server" Width="250px"></telerik:RadNumericTextBox>
        </div>

    </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" />

    </div>   

</asp:Content>
