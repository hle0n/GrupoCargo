<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_RepFile.aspx.cs" Inherits="GrupoCargo.Reportes.ModDocu.frm_RepFile" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
            <div style="height: 15px"></div>
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="TRACKING"></asp:Label><%--</td>--%>
    </asp:Panel>
        <div style="height: 15px"></div>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" SplitterBackColor="#EAE9E9" BackColor="#EBEAEA" Height="1500px" ></rsweb:ReportViewer>
</asp:Content>
