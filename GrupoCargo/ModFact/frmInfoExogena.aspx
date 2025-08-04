<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmInfoExogena.aspx.cs" Inherits="GrupoCargo.ModFact.frmInfoExogena" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div style="height: 15px"></div>
    <div class="row">
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Left">
            <asp:Label ID="lblTituloGen" runat="server" Text="INFORMACIÓN EXOGENOS" Font-Names="verdana" Font-Size="12pt"></asp:Label>
        </asp:Panel>
    </div>
    <div style="height: 15px"></div>
    <div class="row">
        <div class="col-md-2">
            <asp:Label ID="Label6" Text="Empresa:" runat="server" Width="80px">
            </asp:Label>
            <telerik:RadComboBox ID="cboEmpresa" runat="server" AppendDataBoundItems="true" Width="275px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboEmpresa_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label21" Text="Tipo_Consulta:" runat="server" Width="80px">
            </asp:Label>
            <telerik:RadComboBox ID="cbotipoConsult" runat="server" AppendDataBoundItems="true" Width="275px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cbotipoConsult_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-2">
            <asp:Label ID="Label7" Text="Concepto:" runat="server" Width="80px">
            </asp:Label>
            <telerik:RadTextBox ID="RnTxtConcepto" MaxLength="10" runat="server" Width="275px">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label8" Text="Movimiento:" runat="server" Width="80px">
            </asp:Label>
            <telerik:RadComboBox ID="cboMovimiento" runat="server" Width="482px">
                <Items>
                    <telerik:RadComboBoxItem Text="Total" Value="T" />
                    <telerik:RadComboBoxItem Text="Debito" Value="D" />
                    <telerik:RadComboBoxItem Text="Credito" Value="C" />
                </Items>
            </telerik:RadComboBox>
        </div>
    </div>

    <div class="row">
        <div class="col-md-2">
            <asp:Label ID="Label1" Text="Cuentas:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCuentas" runat="server" Width="275px" MaxLength="300">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label2" Text="Cuentas&nbspExcluyentes:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCuentasEXT" runat="server" Width="275px" MaxLength="300">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="Label9" Text="Cuantia&nbspMinima:" runat="server" Width="130px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNtxtCuantiaMinima" runat="server" Width="275px" MaxLength="300" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
            </telerik:RadNumericTextBox>
        </div>
        <%--    </div>

    <div style="height: 10px"></div>
    <div class="row">--%>
        <div class="col-md-1">
            <asp:Label ID="Label3" Text="Iva:" runat="server" Width="30px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNIva" MaxLength="30" runat="server" Width="147px" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-1">
            <asp:Label ID="Label4" Text="ReteIva:" runat="server" Width="60px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RnReteIva" MaxLength="30" runat="server" Width="147px" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
            </telerik:RadNumericTextBox>
        </div>

        <div class="col-md-2">
            <asp:Label ID="Label5" Text="Retención:" runat="server" Width="70px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RNRetención" MaxLength="30" runat="server" Width="190px" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
            </telerik:RadNumericTextBox>
            <telerik:RadImageButton ID="btnconsultar" OnClick="btnconsultar_Click" runat="server" Image-Url="~/Images/buscar.png" Width="20px" Height="80px"></telerik:RadImageButton>

        </div>

        <div style="height: 10px"></div>
        <div runat="server" id="divButton" visible="true" style="text-align: right; width: 99%">
            <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server" />
        </div>


    </div>

    <div>
        <telerik:RadGrid ID="RadgvInfoExo" Font-Size="10px" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" Height="400px"
            AllowSorting="True"
            GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true" PagerStyle-Visible="true" OnNeedDataSource="RadgvInfoExo_NeedDataSource"
            Skin="Telerik" Width="100%">
            <MasterTableView>
                <%--                    <Columns>
                        <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscar" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar"
                            HeaderStyle-Height="30px" FooterStyle-Height="20px"
                            ImageUrl="/Images/buscar.png"
                            ButtonType="ImageButton" Resizable="true"
                            CommandName="Buscar">
                            <ItemStyle Width="20px" Height="20px" />
                        </telerik:GridButtonColumn>
                    </Columns>--%>
            </MasterTableView>
            <FilterMenu></FilterMenu>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>



    <div class="row">
        <div style="height: 10px">
        </div>
        <div>
            <asp:Label ID="Label80" Text="Agregar:" runat="server">
            </asp:Label>
            <asp:ImageButton ID="IBtnAgregaInfo" runat="server" ImageUrl="~/Images/curvaabajo2.JPEG" Height="17px" Width="20px" ToolTip="Agregar Datos" OnClick="IBtnAgregaInfo_Click" />
        </div>
    </div>
    <div>
        <telerik:RadGrid ID="RgvCausaUltimo" runat="server"  OnItemDataBound="RgvCausaUltimo_ItemDataBound" OnNeedDataSource="RgvCausaUltimo_NeedDataSource" OnDeleteCommand="RgvCausaUltimo_DeleteCommand" OnPreRender="RgvCausaUltimo_PreRender" Height="400px">
            <MasterTableView DataKeyNames="ITEM" >
                <Columns>
                 <telerik:GridButtonColumn CommandName="Delete" Text="Delete" UniqueName="DeleteColumn" ButtonType="ImageButton" ImageUrl="~/Images/ball_redS.gif" />
                </Columns>
            </MasterTableView>
                        <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>

        </telerik:RadGrid>
    </div>

</asp:Content>
