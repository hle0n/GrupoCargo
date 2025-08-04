<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmCargaInicial.aspx.cs" Inherits="GrupoCargo.ModDocu.FrmCargaInicial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%--    codigo ==> Shipment ID
File_Apll ==> Consol ID
cod_cust ==> Nit Cliente
Date_crt ==> Fehca File
Port_Orig ==> Puerto Origen  (Tabla Puertos)
Port_dest ==> Puerto Destino (Tabla Puertos)
Est_arrive  ==> Fecha Estimada Arrivo
Voyage ==> Viaje
Vessel  ==> Motonave
Voyage_apl ==> Linea Maritima  (Tabla Lineamar)
BL_master  ==> MBL
Bl_Hijo   ==> Hbl
Sito_Carga  ==> DISPOSICIÓN DE LA CARGA
Observaciones ==> INSTRUCCIONES ESPECIALES




Documento ==> 'FL'
Numero ==> Consecutivo Automatico de la tabla Documento
POF ==> Nombre Puerto Destino
Pov ==> Nombre Puerto Origen--%>

    <div class="row">


        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Shipment ID:" runat="server" Width="100px">
            </asp:Label>

            <telerik:RadTextBox ID="Rtxtcodigo" runat="server" Width="270px" Height="100px">
            </telerik:RadTextBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consol ID:" runat="server" Width="100px">
            </asp:Label>

            <telerik:RadTextBox ID="RtxtFile_Apll" runat="server" Width="270px" Height="100px">
            </telerik:RadTextBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Nit Cliente:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cbocod_cust" runat="server" AppendDataBoundItems="true" DataTextField="COTIZABO:BLS;DETCARGAC:BLS;DETCARGOC:BLS" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="True" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="LINEA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="COTIZACION:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtBOOKING" MaxLength="15" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label25" Text="CNTR RMI:" runat="server" Width="100px"></asp:Label>
            <telerik:RadCheckBox ID="RchkOBL_DFE" runat="server" Width="270px" AutoPostBack="false"></telerik:RadCheckBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="SHIPPER:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="XcboCLT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="XcboCLT_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
            <telerik:RadTextBox ID="RtxtCLT" runat="server" Width="270px" Height="100px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
    </div>
    <div>


      
                   
                    <telerik:RadAsyncUpload ID="RadAsyncUpadjun" RenderMode="Lightweight" runat="server" TemporaryFolder="C:\windows\temp"
                        HideFileInput="true" AllowedFileExtensions=".jpeg,.jpg,.png,.doc,.docx,.xls,.xlsx,.rar,.pdf" Culture="es-CO" ClientIDMode="Static" MultipleFileSelection="Automatic">
                        <Localization Select="Adjuntar" Cancel="Cancelar" Remove="Quitar" />
                    </telerik:RadAsyncUpload>
   

  
    </div>
</asp:Content>
