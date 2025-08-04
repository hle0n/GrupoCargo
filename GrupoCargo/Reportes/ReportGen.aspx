<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportGen.aspx.cs" Inherits="GrupoCargo.Reportes.ReportGen" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register TagPrefix="telerik" Assembly="Telerik.ReportViewer.Html5.WebForms" Namespace="Telerik.ReportViewer.Html5.WebForms" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Imprimir Reporte</title>
	<style>
		#reportViewer1 {
			position: absolute;
			left: 5px;
			right: 5px;
			top: 5px;
			bottom: 5px;
			overflow: hidden;
			font-family: Verdana, Arial;
		}
	</style>
     <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
</head>
<body>
    <form runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server"></telerik:RadScriptManager>
       
        
         <div class="row">
         <telerik:ReportViewer SkinID="Silk"  Visible="false"  
            ID="reportViewer1" 
			Width="99.5%"
			Height="99.5%"
            runat="server" CssClass="auto-style1" style="left: 5px; right: 6px; top: 5px; bottom: 0px" >
            <ReportSource IdentifierType="TypeReportSource" >
            </ReportSource>
 <%--           <ReportServer Password="El..0928" Url="http://192.168.40.10/ReportServer_sql2012/Uls/Reportes/Consulta_Obligaciones" Username="edgarleon"  />--%>
        </telerik:ReportViewer>
             </div>
          <rsweb:ReportViewer ID="ReportViewer2" runat="server" Visible="false" BackColor="#E5F2F8" BorderColor="#A7D2E5" BorderWidth="1px" InternalBorderColor="167, 210, 229" ShowParameterPrompts="False" SkinID="Silk"></rsweb:ReportViewer>
     <%--  ~/api/reports--%>

<%--        printmode="ActiveX"
                    autodatabind="True" ShowExportGroup="true" ShowRefreshButton="true" ShowNavigationGroup="true"
                    ShowPrintButton="true" Height="400px" Width="100%" EnableViewState="true"  />--%>


<%--            <script type="text/javascript"> 
        <%=reportViewer1.ClientID %>.PrintReport(); 
    </script>  --%>
    </form>


</body>

</html>