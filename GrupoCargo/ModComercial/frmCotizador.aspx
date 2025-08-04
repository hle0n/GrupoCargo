<%@ Page  Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmCotizador.aspx.cs" Inherits="GrupoCargo.ModComercial.Tarifa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%--  <script src="http://code.jquery.com/jquery-2.0.3.min.js"></script>
    <script type="text/javascript" >
    $(document).ready( function () {
        $('#se').load( function () {
            $(this).contents().find(".fondo").css({'background-color':'#fff','background-image':'none'});
        });
    });
    </script>--%>
    <iframe id="frm1" runat="server"  style="width:120% ; height:1000px ; border:none;"></iframe>
</asp:Content>
