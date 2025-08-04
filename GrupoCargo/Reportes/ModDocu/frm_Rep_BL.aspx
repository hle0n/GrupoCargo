<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_Rep_BL.aspx.cs" Inherits="GrupoCargo.Reportes.ModDocu.frm_Rep_BL" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div style="height: 15px"></div>
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="IMPRIMIR BL"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="vertical-align:central;text-align:center" height: 33px; Width="100%"">
        <asp:RadioButtonList ID="RadioButtonList1" runat="server" CellPadding="1" CellSpacing="1" Font-Names="Tahoma" Font-Size="9pt" Height="25px" RepeatDirection="Horizontal" Width="300px" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged" AutoPostBack="true">
            <asp:ListItem>Con Formato</asp:ListItem>
            <asp:ListItem Selected="True">Sin Formato</asp:ListItem>
        </asp:RadioButtonList>
    </div>

    <div style="height: 15px"></div>
        <%--<rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" SplitterBackColor="#EAE9E9" BackColor="#EBEAEA"></rsweb:ReportViewer>--%>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" SplitterBackColor="#EAE9E9" BackColor="#EBEAEA" Height="1500px"></rsweb:ReportViewer>

    
</asp:Content>
