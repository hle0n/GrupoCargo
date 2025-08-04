<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmDianDireccion.aspx.cs" Inherits="GrupoCargo.General.frmDianDireccion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
            EnableShadow="true" AutoCloseDelay="6000"
            Position="TopCenter" ShowCloseButton="true" ContentIcon="warning">
        </telerik:RadNotification>

        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
            <%-- <td>--%>
            <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="DIRECCION:"></asp:Label><%--</td>--%>
        </asp:Panel>
        <div style="height: 10px"></div>
        <div class="row">
            <div class="col-md-3">
                <telerik:RadComboBox ID="cboLNA" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>
                <telerik:RadTextBox ID="RtxtNAV" MaxLength="3" runat="server" Width="180px">
                </telerik:RadTextBox>
                                <telerik:RadComboBox ID="RadComboBox1" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>
                                <telerik:RadComboBox ID="RadComboBox2" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>
                                <telerik:RadComboBox ID="RadComboBox3" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>
                                <telerik:RadComboBox ID="RadComboBox4" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>
                                <telerik:RadComboBox ID="RadComboBox5" MaxLength="8" runat="server" AppendDataBoundItems="true" Width="14%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." >
                </telerik:RadComboBox>

            </div>
            <div style="height:15px">
            </div>

            <div class="col-md-3">
                <asp:TextBox ID="TextBox1" runat="server" Width="100%"></asp:TextBox>
            </div>

            <div style="height: 10px"></div>
            <div>
                <asp:Button ID="BtnGuardar" runat="server" Text="GENERAR" CssClass="btn btn-primary" Width="375px" Visible="true" BackColor="#00869E" ForeColor="#ffffff" Font-Bold="true"  />
            </div>
        </div>

    </form>
</body>
</html>
