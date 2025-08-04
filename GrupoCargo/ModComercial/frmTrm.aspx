<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmTrm.aspx.cs" Inherits="GrupoCargo.ModComercial.frmTrm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificaMensaje" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div style="height: 15px"></div>
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="REGISTRAR TRM"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="height: 15px"></div>

    <div></div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label21" Text="Fecha Trm:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFechaTrm" DateInput-ReadOnly="true" TimePopupButton-Visible="false" runat="server" Width="270px" MinDate="1899-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Valor:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxValortrm" runat="server" Width="270px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Fecha:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdtefechaValoEmp" DateInput-ReadOnly="true" TimePopupButton-Visible="false" runat="server" Width="270px" MinDate="1899-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label25" Text="Valor:" runat="server" Width="100px"></asp:Label>
            <telerik:RadNumericTextBox ID="RNtxtValorEmp" runat="server" Width="270px" MaxLength="10" Value="0">
                <NumberFormat ZeroPattern="n" DecimalDigits="0"></NumberFormat>
            </telerik:RadNumericTextBox>
        </div>

    </div>
    <div style="height: 15px"></div>
    <div class="auto-style1" style="float: left">
        <asp:Button ID="Btnuevo" runat="server" Text="Nuevo" OnClick="Btnuevo_Click" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" />
        <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGuardar_Click" />
    </div>
</asp:Content>
