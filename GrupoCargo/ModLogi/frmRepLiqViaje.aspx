<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmRepLiqViaje.aspx.cs" Inherits="GrupoCargo.ModLogi.frmRepLiqViaje" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">

        function finalizar() {
            document.getElementById('<%=btnOculto.ClientID.Trim()%>').click();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div style="display: none">
            <asp:Button runat="server" ID="btnOculto" OnClick="btnOculto_Click" />
        </div>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel2" runat="server">
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager runat="server" ID="RadAjaxManager1" DefaultLoadingPanelID="RadAjaxLoadingPanel2">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="CbxLinea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CbxLinea" />
                        <telerik:AjaxUpdatedControl ControlID="CbxVRecalada" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="CbxVRecalada">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CbxVRecalada" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="CbxProceso">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CbxProceso" />
                        <telerik:AjaxUpdatedControl ControlID="CbxTipo" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGuardar">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnGuardar" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSpan" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="CbxVRecalada">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CbxVRecalada" />
                        <telerik:AjaxUpdatedControl ControlID="txtViaje" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:HiddenField runat="server" ID="hdfSpan" />
        <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" ShowCloseButton="true"
            EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
        </telerik:RadNotification>
        <div class="row" style="margin-top: 20px">
            <h6 class="text-danger" id="hRuta">
                <asp:Label ID="lblLeyenda" runat="server"></asp:Label></h6>
            <h3 class="encabezado">GENERACION Y ENVIO DE ARCHIVOS</h3>
            <div class="col-md-3">
                <asp:Label ID="LblProceso" Text="Proceso" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="CbxProceso" Width="100%" OnSelectedIndexChanged="CbxProceso_SelectedIndexChanged"
                    EmptyMessage="Digite el tipo de proceso"  AutoPostBack="true">
                    <Items>
                        <telerik:RadComboBoxItem Text="COPRAR de SPT-BUN" Value="BUN" />
                        <telerik:RadComboBoxItem Text="COPRAR de SPT-CTG" Value="CTG" />
                        <telerik:RadComboBoxItem Text="Manifiestos DIAN" Value="DIAN" />
                        <telerik:RadComboBoxItem Text="EDI - COPARN TCBUEN" Value="BUNC" />
                        <telerik:RadComboBoxItem Text="DIMAR" Value="DIMAR" />
                        <%-- <telerik:RadComboBoxItem Text="DIMAR-Manifiesto DIAN"  Value="DIMARDIAN"  />--%>
                    </Items>
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="LblLinea" Text="Línea" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="CbxLinea" Width="100%"
                    EmptyMessage="Digite la línea marítima" OnItemsRequested="CbxLinea_ItemsRequested" AutoPostBack="true" DropDownAutoWidth="Enabled">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="LblMovimiento" Text="Movimiento" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="CbxMovimiento" Height="100px" Width="250px"
                    MarkFirstMatch="true" DropDownWidth="250px" AutoPostBack="false">
                    <Items>
                        <telerik:RadComboBoxItem Text="Importación" Value="I" />
                        <telerik:RadComboBoxItem Text="Exportación" Value="E" />
                    </Items>
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="LblVRecalada" Text="Recalada" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="CbxVRecalada" Height="100px"
                    Width="250px" DropDownWidth="250px" AutoPostBack="true" OnItemsRequested="CbxVRecalada_ItemsRequested" OnSelectedIndexChanged="CbxVRecalada_SelectedIndexChanged" MarkFirstMatch="true">
                </telerik:RadComboBox>
            </div>

        </div>

        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="LblViaje" Text="Viaje " runat="server" Width="100px">
                </asp:Label>
                <asp:TextBox runat="server" CssClass="form-control" ID="txtViaje"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="LblTipo" Text="Tipo de Transmisión" runat="server" Width="200px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="CbxTipo" Height="100px"
                    Width="250px" DropDownWidth="250px" AutoPostBack="false" EmptyMessage="Seleccione el tipo de transmisión">
                    <Items>
                        <telerik:RadComboBoxItem Text="Transbordos" Value="1" />
                        <telerik:RadComboBoxItem Text="Eliminar items de la transmisión enviada" Value="2" />
                        <telerik:RadComboBoxItem Text="Cambiar datos de la transmisión" Value="3" />
                        <telerik:RadComboBoxItem Text="Reemplazar la transmisión original" Value="4" />
                        <telerik:RadComboBoxItem Text="Transmisión original" Value="9" />
                    </Items>
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="LblNombre" Text="Nombre del documento" runat="server" Width="200px">
                </asp:Label>
                <asp:TextBox ID="TxtNombre" runat="server" CssClass="form-control" Width="250px">
                </asp:TextBox>
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
        </div>

        <div class="row">
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
        </div>

        <div class="row">
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
        </div>
        <div class="row">
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>
            <div class="col-md-3">
            </div>

        </div>
        <div class="row" style="margin-top: 20px">
            <div class="col-md-4" style="align-content: center">
            </div>
            <div class="col-md-4" style="align-content: center">
                <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-primary" Text="Guardar" Width="100%" OnClick="btnGuardar_Click" />
            </div>
            <div class="col-md-4" style="align-content: center">
            </div>
        </div>

    </div>
</asp:Content>

