<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_RepComodato.aspx.cs" Inherits="GrupoCargo.Reportes.ModDocu.frm_RepComodato" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:Panel ID="Panel1" runat="server" Width ="100%" BackColor="#00869E">
            <asp:Label ID="Label1" runat="server" Text="Adenda y/o  Contrato de Comodato" ForeColor="White" Font-Size="14"></asp:Label>
        </asp:Panel>
    </div>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server"></rsweb:ReportViewer>
</asp:Content>
