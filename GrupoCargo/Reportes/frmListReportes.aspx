<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmListReportes.aspx.cs" Inherits="GrupoCargo.Reportes.frmListReportes" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register TagPrefix="telerik" Assembly="Telerik.ReportViewer.Html5.WebForms" Namespace="Telerik.ReportViewer.Html5.WebForms" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div style="height: 15px"></div>
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="REPORTES"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="height: 10px"></div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" runat="server" Text="Buscar:"></asp:Label>
            <telerik:RadComboBox ID="CboConsultReport" runat="server" AppendDataBoundItems="true" Width="500px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="CboConsultReport_ItemsRequested" OnSelectedIndexChanged="CboConsultReport_SelectedIndexChanged" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div runat="server" id="divButton" visible="false" style="text-align: right; width: 99%">
            <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server" />
            <asp:ImageButton ID="ImbPdf" ImageUrl="~/Images/Dspdf.jpg" OnClick="ImbPdf_Click" runat="server" />
        </div>

    </div>
    <div style="height: 5px"></div>

    
    <div>
        <rsweb:ReportViewer ID="ReportViewer2" runat="server" BackColor="#E5F2F8" Height="715px" Width="100%" ShowExportControls="false"></rsweb:ReportViewer>
        <%--<rsweb:ReportViewer ID="ReportViewer2" runat="server" BackColor="#E5F2F8" Height="715px" Width="100%" ShowExportControls="false">
        </rsweb:ReportViewer>--%>
    </div>
    <script type="text/javascript">
    
    </script>
</asp:Content>
