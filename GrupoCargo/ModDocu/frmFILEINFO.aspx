<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmFILEINFO.aspx.cs" Inherits="GrupoCargo.ModDocu.frmFILEINFO" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="LBLTITULO" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="INFORMACION DE FILE"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="height: 5px"></div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="FECHA DE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHADE"  DateInput-Width="500px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" AutoPostBack="true" OnSelectedDateChanged="RdteFECHADE_SelectedDateChanged"></telerik:RadDatePicker>

             </div>
        <div class="col-md-3">
            <asp:Label ID="Label22" Text="FECHA&nbspHASTA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHASTA" DateInput-ReadOnly="true"  DateInput-Width="500px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" AutoPostBack="true" OnSelectedDateChanged="RdteFECHASTA_SelectedDateChanged"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="ESTADO" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboESTADO" runat="server" AppendDataBoundItems="true" Width="300px" CheckBoxes="true" EmptyMessage="Seleccione..." AutoPostBack="true" Culture="es-CO" OnSelectedIndexChanged="cboESTADO_SelectedIndexChanged">
                <Items>
                    <telerik:RadComboBoxItem runat="server" Text="FACTURADO" Value="FLC.FACTURA" Checked="false"  />
                    <telerik:RadComboBoxItem runat="server" Text="NO FACTURADO" Value="FLC.FACTURA" Checked="false" />
                    <telerik:RadComboBoxItem runat="server" Text="ENVIADO A FACTURAR" Value="FLC.ENVIO_FACT" Checked="false"  />
                    <telerik:RadComboBoxItem runat="server" Text="CERRADO" Value="FLC.CERRADO" Checked="false" />
                    <telerik:RadComboBoxItem runat="server" Text="ANULADO" Value="FLC.ANULADO" Checked="false" />
                </Items>
            </telerik:RadComboBox>
        </div>
    </div>

        <div style="height: 10px"></div>
    <div runat="server" id="divButton" visible="true" style="text-align: right; width: 99%">
        <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server" />

    </div>
    <div>
        <telerik:RadGrid ID="RadgvFILE" Font-Size="10px" AllowPaging="true" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" Height="600px"
            AllowSorting="True"
            GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true" PagerStyle-Visible="true" OnItemCommand="RadgvFILE_ItemCommand" OnNeedDataSource="RadgvFILE_NeedDataSource"  
            Skin="Telerik" Width="100%">
            <MasterTableView>
                <Columns>
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscar" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px"
                        ImageUrl="/Images/buscar.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="Buscar">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>
                </Columns>
            </MasterTableView>
            <FilterMenu></FilterMenu>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>

        <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false"  EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" InitialBehaviors="Maximize" >
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
        <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RadWindow1.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadWindow1.ClientID %>');
            <%--var btnsalir = $find('<%=BtnGenerar.ClientID %>');--%>

            btnsalir.click();
            Wradwindow.close();
        }
    </script>
</asp:Content>
