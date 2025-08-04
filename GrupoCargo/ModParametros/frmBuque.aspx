<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmBuque.aspx.cs" Inherits="GrupoCargo.ModParametros.frmBuque" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
            <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
        EnableShadow="true" AutoCloseDelay="6000"
        Position="TopCenter" ShowCloseButton="true" ContentIcon="warning"></telerik:RadNotification>

        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
            <%-- <td>--%>
            <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="BUQUE:"></asp:Label><%--</td>--%>
        </asp:Panel>
        <div style="height: 10px"></div>
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label2" Text="Codigo:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtNAV" MaxLength="3" runat="server" Width="270px">
                </telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label3" Text="Descripcion:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtNMQ" MaxLength="40" runat="server" Width="270px" ReadOnly="True">
                </telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label1" Text="Linea:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboLNA" MaxLength="8" runat="server"  AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>

            <div class="col-md-3">
                <asp:Label ID="Label4" Text="Nacionalidad:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtNAL" MaxLength="40" runat="server" Width="270px" >
                </telerik:RadTextBox>
            </div>

            <div class="col-md-3">
                <asp:Label ID="Label5" Text="Letra&nbspllamado:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtCALL_NUM" MaxLength="40" runat="server" Width="270px" >
                </telerik:RadTextBox>
            </div>

            <div class="col-md-3">
                <asp:Label ID="Label6" Text="Matricula:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtMATRICULA" MaxLength="40" runat="server" Width="270px" >
                </telerik:RadTextBox>
            </div>

            <div style="height:10px"></div>
            <div>
                   <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="375px" Visible="true" BackColor="#00869E"  OnClick="BtnGuardar_Click" />
            </div>
        </div>

    </form>
</body>
</html>
