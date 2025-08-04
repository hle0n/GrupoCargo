<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmEstadisticas.aspx.cs" Inherits="GrupoCargo.Estadisticas.frmEstadisticas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <script>
       document.addEventListener("DOMContentLoaded", () => {
           window.open('https://co.ulscargo.com/Estadisticas', '_blank');
       });

   </script>
</asp:Content>
