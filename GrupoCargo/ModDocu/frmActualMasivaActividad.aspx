<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmActualMasivaActividad.aspx.cs" Inherits="GrupoCargo.ModDocu.frmActualMasivaActividad" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensaje" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div style="height: 15px"></div>


    <div class="row">
        <div class="col-md-12">
            <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Center">
                <asp:Label ID="lblTituloGen" runat="server" Text="Actualizacion Masiva File" Font-Names="verdana" Font-Size="12pt"></asp:Label>
            </asp:Panel>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="VIAJE:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboVIAJE" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboVIAJE_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboVIAJE_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="BUQUE:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboBUQUE" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboBUQUE_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboBUQUE_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Actividad:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboActividad" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboActividad_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboActividad_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
    </div>
    <div style="height: 20px"></div>
    <div class="row">        
        <div class="col-md-6">
            <asp:Label ID="Label41" Text="Shipment&nbspID&nbsp(FILE):" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboFile" runat="server" Width="556px" EmptyMessage="Seleccione..." CheckBoxes="true" EnableCheckAllItemsCheckBox="true" AutoPostBack="true">
                <Localization AllItemsCheckedString="Todos los File Seleccionados" CheckAllString="Seleccionar todos los File" />
            </telerik:RadComboBox>
        </div>
        <div runat="server" class="col-md-3" id="divDATE_REAL" visible="false">
            <asp:Label ID="Label2" Text="FECHA" runat="server" Width="100px"> </asp:Label>
            <telerik:RadDateTimePicker ID="RdteDATE_REAL" TimePopupButton-Visible="false" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>
        <div runat="server" class="col-md-3" id="divRadAsyncUpadjun" visible="false">
            <asp:Label ID="Label3" Text="Cargar&nbspArchivo:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadAsyncUpload ID="RadAsyncUpadjun" runat="server" TemporaryFolder="C:\windows\temp" Width="350px" UploadedFilesRendering="BelowFileInput"
                AllowedFileExtensions=".jpeg,.jpg,.png,.doc,.docx,.xls,.xlsx,.rar,.pdf,.msg" Culture="es-CO" MultipleFileSelection="Automatic">
                <Localization Select="Adjuntar" Cancel="Cancelar" Remove="Quitar" />
            </telerik:RadAsyncUpload>
        </div>
        <div runat="server" class="col-md-3" id="divBtnGuardar" visible="false">
            <asp:Label ID="Label4" Text="" runat="server" Width="100px"> </asp:Label>
            <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" OnClick="BtGuardar_Click" CssClass="btn btn-primary" Width="200px" BackColor="#00869E" />
        </div>
    </div>
</asp:Content>
