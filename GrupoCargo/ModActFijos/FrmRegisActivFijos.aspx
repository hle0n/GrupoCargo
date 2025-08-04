<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmRegisActivFijos.aspx.cs" Inherits="GrupoCargo.ModActFijos.FrmRegisActivFijos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style type="text/css">
        .auto-style1 {
            height: 35px;
        }
    </style>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajes" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div style="height: 15px"></div>


    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="REGISTRAR ACTIVOS FIJOS"></asp:Label><%--</td>--%>
    </asp:Panel>

    <div class="auto-style1"></div>
    <div>
        <asp:Label ID="Label4" runat="server" Text="Ingrese Informacion del usuario:" BackColor="#00869E" ForeColor="White" BorderStyle="Inset" Font-Italic="True" Font-Overline="False" Width="100%" Font-Size="14pt"></asp:Label>

    </div>
    <div style="border: thin double #009999">

        <div class="row">

            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label1" Text="EMPRESA:" runat="server"> </asp:Label>
                <telerik:RadComboBox ID="cboempresas" runat="server" Width="100%" AutoPostBack="true" />
            </div>
            <div class="col-md-3">
            </div>
        </div>

        <div style="height: 10px"></div>
        <div class="row">
            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label2" Text="IDENTIFICACIÓN:" runat="server">             </asp:Label>
                <telerik:RadComboBox ID="cboUsuario" runat="server" Width="100%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboUsuario_ItemsRequested" Font-Size="8pt" AutoPostBack="true" OnSelectedIndexChanged="cboUsuario_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>


        </div>
    </div>



    <div style="height: 25px"></div>

    <div>
        <asp:Label ID="Label6" runat="server" Text="Ingrese Informacion del activo fijo:" BackColor="#00869E" ForeColor="White" BorderStyle="Inset" Font-Italic="True" Font-Overline="False" Width="100%" Font-Size="14pt"></asp:Label>

    </div>
    <div style="border: thin double #009999">

        <div class="row">

            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label8" Text="EMPRESA:" runat="server"> </asp:Label>
                <telerik:RadComboBox ID="cboEmpresActivofijo" runat="server" Width="100%" AutoPostBack="true" />
            </div>

        </div>
        <div style="height: 10px"></div>
        <div class="row">
            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label9" Text="TIPO ACTIVO FIJO:" Width="200px" runat="server">
                </asp:Label>
                <telerik:RadComboBox ID="cboTipoActivofijo" runat="server" Width="100%" AppendDataBoundItems="true" EmptyMessage="Seleccione el tipo de activo fijo" Font-Size="8pt" AutoPostBack="true">
                </telerik:RadComboBox>
            </div>
        </div>

        <div style="height: 10px"></div>
        <div class="row">

            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label5" Text="PLACA:" Width="200px" runat="server">
                </asp:Label>
                <telerik:RadComboBox ID="cboactivofijo" runat="server" Width="100%" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboactivofijo_ItemsRequested" Font-Size="8pt" OnSelectedIndexChanged="cboactivofijo_SelectedIndexChanged" AutoPostBack="true">
                </telerik:RadComboBox>
            </div>
        </div>



        <div style="height: 20px"></div>
        <div>
            <asp:Label ID="Label7" runat="server" Text="Si la placa no existe debe  registrar la informacion manual" BackColor="#FFFF99" Font-Italic="True" Font-Overline="False" Font-Underline="False" ToolTip="Si la placa no existe registere la informacion manual"></asp:Label>
        </div>


        <div class="row">
            <div class="col-md-3" style="width: 100%">
                <telerik:RadTextBox ID="RtxtSerial" runat="server" MaxLength="30" Width="20%" ToolTip="SERIAL" EmptyMessage="SERIAL" ReadOnly="true"></telerik:RadTextBox>
                <telerik:RadTextBox ID="RtxtMarca" runat="server" Width="20%" ToolTip="MARCA" EmptyMessage="MARCA" ReadOnly="true"></telerik:RadTextBox>
                <telerik:RadTextBox ID="RtxtModelo" runat="server" Width="20%" ToolTip="MODELO" EmptyMessage="MODELO" ReadOnly="true"></telerik:RadTextBox>
                <telerik:RadTextBox ID="RtxtDescripcion" runat="server" Width="35.6%" ToolTip="DESCRIPCION" EmptyMessage="DESCRIPCION" ReadOnly="true"></telerik:RadTextBox>
                <asp:Button ID="BtnAgregar" runat="server" Text="+" OnClick="BtnAgregar_Click" CssClass="btn btn-primary" Width="22px" Visible="false" BackColor="#00869E" ForeColor="White" Height="25px" />

            </div>

        </div>

        <div style="height: 25px"></div>
        <div class="row">
            <div class="col-md-3" style="width: 100%">
                <asp:Label ID="Label3" Text="Lista Activos fijos" Width="200px" runat="server">
                </asp:Label>
                <asp:ListBox ID="Lstbactivofij" runat="server" Width="100%" Height="107px"></asp:ListBox>
            </div>
        </div>

        <div class="row">
            <div class="col-md-3" style="width: 100%">
                <%--<asp:Button ID="btnquitar" runat="server" Text="X" Width="30px" CssClass="btn btn-primary" BackColor="Red" ForeColor="White" OnClick="btnquitar_Click" />--%>
                <asp:ImageButton ID="btnquitar" runat="server" ImageUrl="~/Images/eliminar.jpeg"  Width="30px" OnClick="btnquitar_Click" />

                <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" OnClick="BtnGuardar_Click" CssClass="btn btn-primary" Width="150px" Visible="true" BackColor="#00869E" ForeColor="White" />
                <asp:Button ID="BtnActualizar" runat="server" Text="Editar" OnClick="BtnActualizar_Click" CssClass="btn btn-primary" Width="150px" Visible="true" BackColor="#00869E" ForeColor="White" />
            </div>
        </div>

    </div>


</asp:Content>
