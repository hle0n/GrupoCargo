<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmCuentasNiif.aspx.cs" Inherits="GrupoCargo.ModContab.FrmCuentasNiif" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CUENTAS NIIF" llave="COD_CUENTA" selectquery="COD_CUENTA,CUE_DESCRI,CUE_FECHCR" CodigosGen="032" />
    </div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Codigo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxCOD_CUENTA" MaxLength="20" runat="server" Width="260px" Font-Size="8pt" AutoPostBack="true" OnPreRender="RtxtCOD_CUENTA_PreRender" DataType="System.String">
                <NumberFormat DecimalDigits="0" GroupSeparator=""></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Descripcion:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCUE_DESCRI" MaxLength="70" runat="server" Width="260px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>

                <div class="col-md-3">
            <asp:Label ID="Label23" Text="Fecha&nbspCreacion:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteCUE_FECHCR" runat="server" TimePopupButton-Visible="false" Width="260px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>



        <%--        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Niif:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboNIIF" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>--%>

        <div class="col-md-3">
            <asp:Label ID="Label24" Text="" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <asp:RadioButtonList ID="RdbCUE_NATURA" runat="server" Font-Bold="false" RepeatDirection="Horizontal">
                <asp:ListItem Text="Debito&nbsp&nbsp&nbsp" Value="D"></asp:ListItem>
                <asp:ListItem Text="Credito" Value="C"></asp:ListItem>
            </asp:RadioButtonList>
        </div>

<%--        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Fecha&nbspCreacion:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteCUE_FECHCR" runat="server" TimePopupButton-Visible="false" Width="260px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>--%>

        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Es&nbspCuenta&nbspTerminal:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_TERMIN" runat="server" AutoPostBack="true" AccessKey="S" OnCheckedChanged="ChkCUE_TERMIN_CheckedChanged" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Obliga&nbspDocu.Referencia&nbspUno:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_OBLDR1" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Nivel&nbspCuenta:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxCUE_NIVEL" MaxLength="2" Width="260px" Value="0" runat="server">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>

                <div class="col-md-3">
            <asp:Label ID="Label7" Text="Cod.&nbspTercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Obliga&nbspDocu.Referencia&nbspDos:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_OBLDR2" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Digito&nbspSiguiente&nbspNivel:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxCUE_DIGSNI" runat="server" Width="260px" MaxLength="2" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Tipo&nbspde&nbspFlujo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTIP_FLU" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Obliga&nbspFlujo&nbspCaja:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_OBLFLU" runat="server" AccessKey="1" />
            </div>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Cuenta&nbspde&nbspImpuestos:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCUE_IVRETO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>




        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Base&nbspMinima&nbspImpto:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxBASEMINIMA" MaxLength="10" Width="260px" runat="server" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Obliga&nbspCod.Linea&nbspMaritima:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_OBLLNA" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Maneja&nbspDolares:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCUE_MONEDA" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Obliga&nbspCod.Tercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_TEROBL" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label17" Text="Obliga&nbspCod.File(Negocio):" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkFILE_NUM" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Interfase&nbspCon&nbspModulo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCUE_INTERF" MaxLength="2" runat="server" Width="260px" EmptyMessage="Seleccione..." Font-Size="8pt" EnableLoadOnDemand="true">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Acumula&nbspPartida&nbspTercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_ACUTER" runat="server" AccessKey="S" />
            </div>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label20" Text="Cuenta&nbspContable&nbspActiva:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_ACTIVA" runat="server" AccessKey="S" />
            </div>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Porcentaje(%)&nbspa&nbspAplicar:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxCUE_TASI_R" MaxLength="7" runat="server"  Width="260px"></telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Acumula&nbspCentro&nbspde&nbspCosto:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <div style="border-style: outset; border-color: #CCCCCC; width: 260px">
                <asp:CheckBox ID="ChkCUE_ACUCCO" runat="server" AccessKey="S" />
            </div>
        </div>
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" />
    </div>

</asp:Content>
