<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmRegistFacElectroDian.aspx.cs" Inherits="GrupoCargo.ModAdmin.frmRegistFacElectroDian" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%--      Descripcio, Tmvto, Esquema, Forma_otra, Forma, Documento, Met_fac, Ctaprod, Nat_prod, Docinventar, Bodinventar, Cen_costo, Cmensajefac1, Cmensajefac2, Cidmoneda, Fe_idsoft, Fe_idprov, Fe_rutcerdig, Fe_pascerdig, 
                         Fe_urlenvio, Fe_userenvio, Fe_passenvio, Fe_idpin, Fe_rutaxml, Fe_rutaxmlfinal, Fe_tipodoc, Fe_rutamodelos, Fe_formatos, Fe_urlresol, Fe_grupodoc, Fe_activada, Fe_mailemp, Fe_passmail, Cprefijorpt, Fe_rutapolitica, 
                         Dfecvtocer, Cservcorreo, Cservpuerto, Cmensajecorreo--%>

    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CONFIGURACION FACTURA ELETRONICA" llave="DOCUMENTO" selectquery="Documento ,Fe_idprov,Fe_tipodoc" CodigosGen="041"/>
    </div>

    <div class="row">


        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Documento" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboDocumento" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Cidmoneda" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCidmoneda" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Fe_idsoft" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_idsoft" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Fe_idprov" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_idprov" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Fe_rutcerdig" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_rutcerdig" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Fe_pascerdig" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_pascerdig" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Fe_urlenvio" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_urlenvio" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Fe_userenvio" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_userenvio" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label15" Text="Fe_passenvio" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_passenvio" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Fe_idpin" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_idpin" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label77" Text="Fe_rutaxml" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_rutaxml" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Fe_rutaxmlfinal" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_rutaxmlfinal" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Fe_tipodoc" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_tipodoc" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="Fe_rutamodelos" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_rutamodelos" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Fe_formatos" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_formatos" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="Fe_urlresol" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_urlresol" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Fe_grupodoc" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_grupodoc" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label24" Text="Fe_activada" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_activada" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label25" Text="Fe_rutapolitica" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtFe_rutapolitica" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label26" Text="Dfecvtocer" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDfecvtocer" runat="server" Width="263px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>

   </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="041"  EnableViewState="false" ViewStateMode="Disabled"  />
    </div>
</asp:Content>
