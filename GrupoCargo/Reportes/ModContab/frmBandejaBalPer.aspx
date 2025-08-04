<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmBandejaBalPer.aspx.cs" Inherits="Fam.Portal.Reportes.ModConta.frmBandejaBalPer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true"
        EnableShadow="true" Position="TopCenter" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="false">
    </telerik:RadNotification>
    <h6 class="text-danger" id="hRuta">
        <asp:Label ID="lblLeyenda" runat="server"></asp:Label></h6>
    <h3 class="encabezado">BALANCE DE PRUEBA</h3>
    <asp:HiddenField ID="hdfboton" runat="server" />
    <telerik:RadTicker ID="RadTickerRptbal" runat="server" AutoStart="true" Loop="true" Width="100%"
        LineDuration="8000" TickSpeed="10" Font-Italic="True" Font-Names="Arial, verdana" Font-Size="Large" ForeColor="#003366">
    </telerik:RadTicker>
    <%--VENTANA REPORTE--%>
    <telerik:RadWindowManager ID="VentanaInfo" runat="server" EnableShadow="true" CssClass="ventana">
        <Windows>
            <telerik:RadWindow ID="radReporteador" runat="server" Modal="true"></telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <telerik:RadCodeBlock ID="rcb1" runat="server">
        <script src="../../Scripts/Modulos/popUpReportes.js"></script>
        <script type="text/javascript">
            function popUpReporte() {
                var Feproceso = document.getElementById('<%=rdpFechaProceso.ClientID.Trim()%>').value;
            var mes = document.getElementById('<%=hdfmes.ClientID.Trim()%>').value;
            var cuentaIni = document.getElementById('<%=hdfcuentaI.ClientID.Trim()%>').value;
            var cuentaFin = document.getElementById('<%=hdfcuentaF.ClientID.Trim()%>').value;
            var activa = document.getElementById('<%=hdfrelacion.ClientID.Trim()%>').value;
            var Nivel = document.getElementById('<%=cboNivel.ClientID.Trim()%>').value;
            var agrupa = document.getElementById('<%=hdfdiscriminacion.ClientID.Trim()%>').value;
            var cadena = 'Feproceso=' + Feproceso + '&mes=' + mes + '&cuentaIni=' + cuentaIni + '&cuentaFin=' + cuentaFin + '&activa=' + activa +
                '&Nivel=' + Nivel + '&agrupa=' + agrupa + '&formulario=RptBalancePruebaPeriodo';
            return ventanaReporteRS2(cadena, null, 1);
        }
        </script>
    </telerik:RadCodeBlock>
    <%--CONTROL POSTBACK--%>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="cboCueIni">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfcuentaI" />
                    <telerik:AjaxUpdatedControl ControlID="hdfboton" />
                    <telerik:AjaxUpdatedControl ControlID="cboCueIni" LoadingPanelID="RadAjaxLoadingPanel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cboCueFin">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfcuentaF" />
                    <telerik:AjaxUpdatedControl ControlID="hdfboton" />
                    <telerik:AjaxUpdatedControl ControlID="cboCueFin" LoadingPanelID="RadAjaxLoadingPanel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cboNivel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cboNivel" />
                    <telerik:AjaxUpdatedControl ControlID="hdfboton" />
                    <telerik:AjaxUpdatedControl ControlID="cboNivel" LoadingPanelID="RadAjaxLoadingPanel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnConsulta">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfmes" />
                    <telerik:AjaxUpdatedControl ControlID="btnConsulta" />
                    <telerik:AjaxUpdatedControl ControlID="btnExportar" />
                    <telerik:AjaxUpdatedControl ControlID="cboCueIni" />
                    <telerik:AjaxUpdatedControl ControlID="hdfcuentaI" />
                    <telerik:AjaxUpdatedControl ControlID="cboCueFin" />
                    <telerik:AjaxUpdatedControl ControlID="hdfcuentaF" />
                    <telerik:AjaxUpdatedControl ControlID="cboNivel" />
                    <telerik:AjaxUpdatedControl ControlID="hdfrelacion" />
                    <telerik:AjaxUpdatedControl ControlID="hdfdiscriminacion" />
                    <telerik:AjaxUpdatedControl ControlID="radGridBal" />
                    <telerik:AjaxUpdatedControl ControlID="hdfboton" />
                    <telerik:AjaxUpdatedControl ControlID="radGridBal" LoadingPanelID="RadAjaxLoadingPanel1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server"></telerik:RadAjaxLoadingPanel>
    <%--PRIMER RENGLON--%>
    <div class="row">
        <div class="col-md-3 campoImportante">
            <div>
                <asp:Label ID="lblfechproc" Text="Fecha Proceso" runat="server" Width="250px" CssClass="text-left">
                </asp:Label>
            </div>
            <div class="col-md-3">
                <telerik:RadDatePicker ID="rdpFechaProceso" DateInput-DateFormat="dd/MM/yyyy" runat="server" SkipMinMaxDateValidationOnServer="true"
                    Width="250px" DateInput-EmptyMessage="DD/MM/YYYY">
                </telerik:RadDatePicker>
            </div>
            <asp:HiddenField ID="hdfmes" runat="server" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblCueIni" Text="Cuenta Inicial" runat="server" Width="100%">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cboCueIni" Width="100%" EnableLoadOnDemand="true" MarkFirstMatch="true" AutoPostBack="true"
                OnSelectedIndexChanged="cboCueIni_SelectedIndexChanged" OnItemsRequested="cboCueIni_ItemsRequested" EmptyMessage="Seleccione la cuenta">
            </telerik:RadComboBox>
            <asp:HiddenField ID="hdfcuentaI" runat="server" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblCueFin" Text="Cuenta Final" runat="server" Width="100%">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cboCueFin" Width="100%" EnableLoadOnDemand="true" MarkFirstMatch="true" AutoPostBack="true"
                OnSelectedIndexChanged="cboCueFin_SelectedIndexChanged" OnItemsRequested="cboCueFin_ItemsRequested" EmptyMessage="Seleccione la cuenta">
            </telerik:RadComboBox>
            <asp:HiddenField ID="hdfcuentaF" runat="server" />
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblNivel" Text="Nivel" runat="server" Width="100%" CssClass="text-left">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cboNivel" DropDownWidth="250px" Width="100%" AutoPostBack="true" Enabled="true" EnableLoadOnDemand="true"
                CausesValidation="false" EmptyMessage="Seleccione el nivel de la cuenta" MarkFirstMatch="true" OnItemsRequested="cboNivel_ItemsRequested">
            </telerik:RadComboBox>
        </div>
    </div>
    <%--SEGUNDA SECCIÓN CENTROS--%>
    <h3 class="encabezado">DISCRIMINACIÓN</h3>
    <div class="row">
        <div class="container">
            <div class="col-md-3">
                <asp:Label ID="lblRela" Text="Relaciona Cuentas" runat="server" Width="100%">
                </asp:Label>
                <telerik:RadButton ID="rbtajuste" runat="server" GroupName="StandardButton" ToggleType="Radio" ButtonType="ToggleButton" Text="Todas"
                    Checked="false" AutoPostBack="false">
                </telerik:RadButton>
                <telerik:RadButton ID="rbtaju" runat="server" GroupName="StandardButton" ToggleType="Radio" ButtonType="ToggleButton" Text="Activas"
                    Checked="true" AutoPostBack="false">
                </telerik:RadButton>
                <asp:HiddenField ID="hdfrelacion" runat="server" />
            </div>
            <div class="col-md-6">
                <span id="spnCentrosUtil" class="radioButtonList">
                    <asp:CheckBox ID="chbCU" runat="server" AutoPostBack="false" />
                    <asp:Label ID="lblcenUtilidad" Text="Centros de Utilidad" runat="server" Width="250px"></asp:Label>
                    <asp:CheckBox ID="chbSU" runat="server" AutoPostBack="false" />
                    <asp:Label ID="lblSubUtilidad" Text="Subcentros de Utilidad" runat="server" Width="250px"></asp:Label>
                    <asp:CheckBox ID="chbCenCosto" runat="server" AutoPostBack="false" />
                    <asp:Label ID="lblCenCosto" Text="Centros de Costos" runat="server" Width="250px"></asp:Label>
                    <asp:CheckBox ID="chbSubCosto" runat="server" AutoPostBack="false" />
                    <asp:Label ID="lblSubCosto" Text="Subcentros de Costos" runat="server" Width="250px"></asp:Label>
                    <asp:CheckBox ID="chbTercero" runat="server" AutoPostBack="false" />
                    <asp:Label ID="lblTercerosw" Text="Terceros" runat="server" Width="250px"></asp:Label>
                    <asp:HiddenField ID="hdfdiscriminacion" runat="server" />
                </span>
            </div>
        </div>
    </div>
    <%--BOTONES--%>
    <div class="row" style="margin-top: 20px; margin-bottom:20px">
        <div class="col-md-3"></div>
        <div class="col-md-3">
            <asp:Button ID="btnConsulta" runat="server" Text="Consultar" CssClass="btn btn-primary" Width="100%" OnClick="btnConsulta_Click" />
        </div>
        <div class="col-md-3">
            <asp:Button ID="btnExportar" runat="server" Text="Exportar" CssClass="btn btn-primary" Width="100%" Enabled="false" Visible="false"
                OnClientClick="popUpReporte();return false;"/>
        </div>
    </div>
    <%--GRILLA--%>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <telerik:RadGrid ID="radGridBal" runat="server" VirtualItemCount="50"
                    OnNeedDataSource="radGridBal_NeedDataSource"
                    AllowSorting="True"
                    AllowPaging="True"
                    ShowFooter="True"
                    AllowFilteringByColumn="False"
                    PageSize="50"
                    Width="100%" Height="550px"
                    AutoGenerateColumns="False">
                    <GroupingSettings RetainGroupFootersVisibility="true" />
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                    </ClientSettings>
                    <GroupingSettings CaseSensitive="false" />
                    <MasterTableView AllowMultiColumnSorting="False"
                        EditFormSettings-EditColumn-AutoPostBackOnFilter="False"
                        EditMode="InPlace"
                        ShowGroupFooter="True"
                        CommandItemStyle-HorizontalAlign="Right"
                        HorizontalAlign="Center"
                        NoDetailRecordsText="No hay registros para mostrar."
                        NoMasterRecordsText="No hay registros para mostrar.">
                        <Columns>
                            <telerik:GridBoundColumn DataField="COD_CUENTA" HeaderText="Código" ItemStyle-Font-Size="Small" HeaderStyle-Width="120px"
                                ItemStyle-Width="120px" FooterStyle-Width="120px" UniqueName="COD_CUENTA" />
                            <telerik:GridBoundColumn DataField="CUE_DESCRI" HeaderText="Descripción" ItemStyle-Font-Size="Small" HeaderStyle-Width="450px"
                                ItemStyle-Width="450px" FooterStyle-Width="450px" UniqueName="CUE_DESCRI" />
                            <telerik:GridBoundColumn DataField="saldo" HeaderText="Saldo anterior" ItemStyle-Font-Size="Small" HeaderStyle-Width="160px"
                                ItemStyle-Width="160px" FooterStyle-Width="160px" UniqueName="saldo" DataFormatString="{0:N2}">
                                <ItemStyle HorizontalAlign="Right" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="debitos" HeaderText="Débitos" ItemStyle-Font-Size="Small" HeaderStyle-Width="160px"
                                ItemStyle-Width="160px" FooterStyle-Width="160px" UniqueName="debitos" DataFormatString="{0:N2}">
                                <ItemStyle HorizontalAlign="Right" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="creditos" HeaderText="Créditos" ItemStyle-Font-Size="Small" HeaderStyle-Width="160px"
                                ItemStyle-Width="160px" FooterStyle-Width="160px" UniqueName="creditos" DataFormatString="{0:N2}">
                                <ItemStyle HorizontalAlign="Right" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="nuevoSaldo" HeaderText="Nuevo Saldo" ItemStyle-Font-Size="Small" HeaderStyle-Width="160px"
                                ItemStyle-Width="160px" FooterStyle-Width="160px" UniqueName="nuevoSaldo" DataFormatString="{0:N2}">
                                <ItemStyle HorizontalAlign="Right" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="CUE_NATURA" HeaderText="Tipo Saldo" ItemStyle-Font-Size="Small" HeaderStyle-Width="50px"
                                ItemStyle-Width="50px" FooterStyle-Width="50px" UniqueName="CUE_NATURA" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </div>
    </div>
</asp:Content>
