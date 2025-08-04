<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmMoviCntr.aspx.cs" Inherits="GrupoCargo.ModLogi.frmMoviCntr" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CAMBIO ACTIVIDAD DE CONTENEDOR" llave="TIPDOC,NUMDOC" selectquery="NCNTR,FECHA,MOVIM,LOCALIZ,TIPDOC,NUMDOC" CodigosGen="044" />
    </div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Documento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtTIPDOC" MaxLength="2" runat="server" Width="270px" Text="M1" ReadOnly="True">
            </telerik:RadTextBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Numero:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMDOC" MaxLength="8" runat="server" Width="270px" ReadOnly="True">
            </telerik:RadTextBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Fecha:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECHA" runat="server" Width="270px">
            </telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Contenedor:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboNCNTR" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Ultima Activ:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtULT_ACTIVIDAD" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label30" Text="Movimiento:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboMOVIM" MaxLength="30" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="Ciudad Loc:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboLOCALIZ" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Full/Empty:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboUSO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label28" Text="Impo/Expo:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboEXPORT" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Cliente:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCLIENTE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="BL:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboBL_ORIG" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Comentarios:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOBSERVAC" runat="server" Width="270px">
            </telerik:RadTextBox>
        </div>
    </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" TipoDocument="M1:NUMDOC" CampXDefectcab="SITIO=;LINEA=;VACIO=0;DANO=0;APTO=S;CONTAMIN=0;DISPON=0;SUCIO=0;EN_REPARA=0;REPARACI=0"  />
    </div>

</asp:Content>
