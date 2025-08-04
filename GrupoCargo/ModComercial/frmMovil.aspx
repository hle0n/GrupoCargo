<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmMovil.aspx.cs" Inherits="GrupoCargo.ModComercial.frmMovil" %>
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
    <iframe id="frm1" runat="server"  style="width:100% ; height:1300px ; border:none"></iframe>
</asp:Content>
