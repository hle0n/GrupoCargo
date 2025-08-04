<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmAgrupaCuenConcept.aspx.cs" Inherits="GrupoCargo.ModContab.FrmAgrupaCuenConcept" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="AGRUPACION CUENTA CONCEPTO" llave="COD_CPTO,TIP_CPTO" selectquery="TIP_CPTO,COD_CPTO,IND_CPTO,DES_CPTO" CodigosGen="033" />
    </div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Tipo:" runat="server" Width="101px" Font-Size="9pt"></asp:Label>
            <telerik:RadComboBox ID="cboTIP_CPTO" runat="server" AppendDataBoundItems="true" Width="260px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Concepto:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_CPTO" MaxLength="5" runat="server" Width="260px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Indice CPTO:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtIND_CPTO" MaxLength="1" runat="server" Width="260px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Descripcion:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtDES_CPTO" MaxLength="30" runat="server" Width="260px" Font-Size="8pt">
            </telerik:RadTextBox>
        </div>

    </div>
    <div style="height: 20px">
    </div>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="033" Equivalenciacab="CUE_CPVA:cboTIP_CPTO;RtxtCOD_CPTO;RtxtIND_CPTO" EnableViewState="false" ViewStateMode="Disabled" CampXDefect="BLOQUEAR=0;INDICE=0" CampXDefectcab="BLOQUEAR=0" />
    </div>

</asp:Content>
