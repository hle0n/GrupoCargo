<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_RepPreliquida.aspx.cs" Inherits="GrupoCargo.Reportes.ModFact.frm_RepPreliquida" %>

<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div style="height: 15px"></div>
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Reporte Preliquidacion de Files"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div class="row">
        <div class="col-md-3">
            <telerik:RadLabel ID="RadLabel1" runat="server"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboFILE_NUM" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboFILE_NUM_ItemsRequested" OnSelectedIndexChanged="cboFILE_NUM_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
        </div>

    </div>

    <div style="height: 15px">
        <telerik:ReportViewer ID="ReportViewer2" runat="server"></telerik:ReportViewer>
<%--        <rsweb:ReportViewer ID="ReportViewer1" runat="server"></rsweb:ReportViewer>--%>
    </div>


</asp:Content>
