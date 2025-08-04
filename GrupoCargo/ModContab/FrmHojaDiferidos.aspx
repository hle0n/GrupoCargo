<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmHojaDiferidos.aspx.cs" Inherits="GrupoCargo.ModContab.FrmHojaDiferidos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="DIFERIDOS" llave="TERCERO,DIFERIDO" selectquery="TERCERO,DIFERIDO,ESQUEMA,MES,DOCUMENTO,COD_CUENTA,CIT" CodigosGen="034" />
    </div>
    <div></div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="DIFERIDO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDIFERIDO" runat="server" Width="270px" MaxLength="8"></telerik:RadTextBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label1" Text="TERCERO:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label28" Text="FECHA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECHA" TimePopupButton-Visible="false" runat="server" Width="270px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label2" Text="CENTRO COSTO:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboCEN_COSTO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="DOCUMENTO:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label6" Text="SUB COSTO:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboSUB_COSTO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label3" Text="NUMERO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_CPB" runat="server" Width="270px" MaxLength="8"></telerik:RadTextBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label8" Text="CEN_UTILID:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboCEN_UTILID" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label7" Text="ESQUEMA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtESQUEMA" runat="server" Width="270px" MaxLength="8"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label9" Text="SUB_UTILID:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboSUB_UTILID" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="COD_CUENTA:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboCOD_CUENTA" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Codigo Item:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboCIT" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label15" Text="No. CUOTAS:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_CUOTAS" runat="server" Width="270px" MaxLength="3"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label32" Text="TOT_DEBITO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxTOT_DEBITO" runat="server" Width="270px" Culture="es-CO" Value="0" MaxLength="17"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="TOT_CREDIT:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxTOT_CREDIT" runat="server" Width="270px" Culture="es-CO" Value="0" MaxLength="17"></telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label17" Text="VALOR_CUOTA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxVALOR_DIF" runat="server" Width="270px" Culture="es-CO" Value="0"></telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label18" Text="TOTAL_AJUSTES:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNTxTOTAJUSTES" runat="server" Width="270px" Culture="es-CO" Value="0" MaxLength="14"></telerik:RadNumericTextBox>
        </div>


        <div class="col-md-3">
            <asp:Label ID="Label11" Text="CONCEPTO:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCONCEPTO" runat="server" Width="270px" MaxLength="214"></telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label12" Text="REFERENCIA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtREFERENCIA" runat="server" Width="270px"></telerik:RadTextBox>
        </div>

    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" EnableViewState="false" ViewStateMode="Disabled" CampXDefect="BLOQUEAR=0" CampXDefectcab="CUOTFIJAS=0;FECHA_CREA=?D;MES=?M;AJUXINFLA=0;COD_CUEN_G=;BLOQUEAR=0" />
    </div>

</asp:Content>
