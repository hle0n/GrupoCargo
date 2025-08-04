<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmDemorasEstima.aspx.cs" Inherits="GrupoCargo.ModLogi.frmDemorasEstima" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="LBLTITULO" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="CONSULTAR DEMORAS Y CONTENEDORES"></asp:Label><%--</td>--%>
    </asp:Panel>    
    <div style="height: 5px"></div>

    <div class="row">
        <div class="col-md-3" style="border-style: solid; border-color: white; width: 150px;">
            <asp:Label ID="Label2" Text="Mostrar&nbspTodo:" runat="server" Width="100px">
            </asp:Label><asp:CheckBox ID="ChkTodo" runat="server" OnCheckedChanged="ChkTodo_CheckedChanged" AutoPostBack="true" />
        </div>
        <div class="col-md-3" style="border-style: solid; border-color: white; width: 450px;">
            <asp:Label ID="Llbfechade" Text="FECHA&nbsp(ETA)&nbspDE:" runat="server" Width="110px" Visible="true">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHADE" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" AutoPostBack="true" OnSelectedDateChanged="RdteFECHADE_SelectedDateChanged" Visible="true"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3" style="border-style: solid; border-color: white; width: 450px;">
            <asp:Label ID="LblFechaHasta" Text="FECHA&nbsp(ETA)&nbspHASTA:" runat="server" Width="135px" Visible="true">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHASTA" DateInput-ReadOnly="true" DateInput-Width="500px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" AutoPostBack="true" OnSelectedDateChanged="RdteFECHASTA_SelectedDateChanged" Visible="true"></telerik:RadDatePicker>
        </div>        
        <div class="combobox-wraper">
                <asp:Label ID="Label1" Text="COLUMNAS" runat="server" Width="100px">
                </asp:Label>            
                <telerik:RadComboBox RenderMode="Lightweight" ID="cboColumnas" AutoPostBack="true" runat="server" CheckBoxes="true" EnableCheckAllItemsCheckBox="true" Width="300"  OnSelectedindexchanged="cboColumnas_ItemChecked" OnCheckAllCheck="cboColumnas_CheckAllCheck">
                    
                    <Items>
                        <telerik:RadComboBoxItem Text="CONTENEDOR" />
                        <telerik:RadComboBoxItem Text="CANT.CONTENEDOR" />
                        <telerik:RadComboBoxItem Text="HBL"  />
                        <telerik:RadComboBoxItem Text="MBL" />
                        <telerik:RadComboBoxItem Text="TAMAÑO" />
                        <telerik:RadComboBoxItem Text="TIPO" />
                        <telerik:RadComboBoxItem Text="SHIPMENT_ID (FILE)" />
                        <telerik:RadComboBoxItem Text="ATA" />
                        <telerik:RadComboBoxItem Text="DIA_LIBRES" />
                        <telerik:RadComboBoxItem Text="DIAS_DE_MORA" />
                        <telerik:RadComboBoxItem Text="ETA_DEVOLUCION" />
                        <telerik:RadComboBoxItem Text="MOVIMIENTO" />
                        <telerik:RadComboBoxItem Text="FECHA_MOVIMIENTO" />
                        <telerik:RadComboBoxItem Text="PUERTO_DESTINO" />
                        <telerik:RadComboBoxItem Text="LINEA" />
                        <telerik:RadComboBoxItem Text="BUQUE" />
                        <telerik:RadComboBoxItem Text="NIT" />
                        <telerik:RadComboBoxItem Text="CLIENTE" />
                        <telerik:RadComboBoxItem Text="EMAIL" />
                        <telerik:RadComboBoxItem Text="LIQ" />
                        <telerik:RadComboBoxItem Text="No_LIQUIDACIÓN" />
                        <telerik:RadComboBoxItem Text="FECHA_LIQ" />
                        <telerik:RadComboBoxItem Text="DIAS_LIQ" />
                        <telerik:RadComboBoxItem Text="VALOR_LIQ" />
                    </Items>
                </telerik:RadComboBox>
                <%--<telerik:RadButton RenderMode="Lightweight" ID="Button1" runat="server" Text="Get Checked Items" OnClick="Button1_Click" />--%>
           </div>
    </div>
    <div style="height: 10px"></div>
    <div runat="server" id="divButton" visible="true" style="text-align: right; width: 99%">
        <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server" />

    </div>
    <div>
        <telerik:RadGrid ID="RadgvDemoEstima" Font-Size="10px" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" Height="660px" OnItemDataBound="RadgvDemoEstima_ItemDataBound"
            AllowSorting="True" PagerStyle-Visible="true" OnItemCommand="RadgvDemoEstima_ItemCommand" OnNeedDataSource="RadgvDemoEstima_NeedDataSource"
            Skin="Telerik" Width="100%" Resizable="true" >
            <MasterTableView AutoGenerateColumns="false">
                <Columns>
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnMocntr" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Registrar Demora" HeaderText="Cnt"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px" HeaderStyle-BackColor="#ffffff" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#0033cc" HeaderStyle-Font-Names="Agency FB" HeaderStyle-Font-Size="15px"
                        ImageUrl="/Images/buscar.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="Mocntr">
<FooterStyle Height="20px"></FooterStyle>

<HeaderStyle BackColor="White" Font-Bold="True" Font-Names="Agency FB" Font-Size="15px" ForeColor="#0033CC" Height="30px" Width="20px"></HeaderStyle>

                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>

                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnDemoras" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderText="Dem" HeaderTooltip="Registrar Contenedor"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px" HeaderStyle-BackColor="#ffffff" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#0033cc" HeaderStyle-Font-Names="Agency FB" HeaderStyle-Font-Size="15px"
                        ImageUrl="/Images/buscarAmari.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="Demoras">
<FooterStyle Height="20px"></FooterStyle>

<HeaderStyle BackColor="White" Font-Bold="True" Font-Names="Agency FB" Font-Size="15px" ForeColor="#0033CC" Height="30px" Width="20px"></HeaderStyle>

                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>
                    <telerik:GridBoundColumn DataField="IDEN" HeaderText="CONTENEDOR" SortExpression="IDEN"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CantCntr" HeaderText="CANT.CONTENEDOR" SortExpression="CantCntr" ItemStyle-Width="20px">
<ItemStyle Width="20px"></ItemStyle>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="BL_HIJO" HeaderText="HBL" SortExpression="BL_HIJO"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="BL_MASTER" HeaderText="MBL" SortExpression="BL_MASTER"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CNTRSIZE" HeaderText="TAMAÑO" SortExpression="CNTRSIZE"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CNTRtypo" HeaderText="TIPO" SortExpression="CNTRtypo"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="codigo" HeaderText="SHIPMENT_ID (FILE)" SortExpression="codigo"></telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="REAL_ARR" HeaderText="ATA" SortExpression="REAL_ARR"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="DIAS_LIBRES" HeaderText="DIA_LIBRES" SortExpression="DIAS_LIBRES"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Dias_Mora" HeaderText="DIAS_DE_MORA" SortExpression="Dias_Mora"></telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="Eta_devolucion" HeaderText="ETA_DEVOLUCION" SortExpression="Eta_devolucion"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="ULT_MOVIM" HeaderText="MOVIMIENTO" SortExpression="ULT_MOVIM"></telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="FEC_ULTMOV" HeaderText="FECHA_MOVIMIENTO" SortExpression="FEC_ULTMOV"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="PORT_DEST" HeaderText="PUERTO_DESTINO" SortExpression="PORT_DEST"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="VOYAGE_APL" HeaderText="LINEA" SortExpression="VOYAGE_APL"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="NAV" HeaderText="BUQUE" SortExpression="NAV"></telerik:GridBoundColumn>                    
                    <telerik:GridBoundColumn DataField="nit" HeaderText="NIT" SortExpression="nit"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Nomcliente" HeaderText="CLIENTE" SortExpression="Nomcliente"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="EMAIL" HeaderText="EMAIL" SortExpression="EMAIL"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Liquido" HeaderText="LIQ" SortExpression="Liquido"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Doc_liquido" HeaderText="No_LIQUIDACIÓN" SortExpression="Doc_liquido"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Fecha_Liquida" HeaderText="FECHA_LIQ" SortExpression="Fecha_Liquida"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Dias_liquido" HeaderText="DIAS_LIQ" SortExpression="Dias_liquido"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Valor_Liquido" HeaderText="VALOR_LIQ" SortExpression="Valor_Liquido"></telerik:GridBoundColumn>

                    <%--<telerik:GridBoundColumn  HeaderText="OBSERVACION" ></telerik:GridBoundColumn>--%>

                    <%--                    <telerik:GridBoundColumn DataField="ETA" HeaderText="ETA" SortExpression="ETA"></telerik:GridBoundColumn>--%>

                    <%--                    <telerik:GridDateTimeColumn DataField="REAL" HeaderText="FECHA_ACTIVIDAD" SortExpression="REAL"></telerik:GridDateTimeColumn>--%>
                </Columns>
            </MasterTableView>
            <FilterMenu></FilterMenu>

<GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>

            <ExportSettings>
                <Pdf PageWidth="">
                </Pdf>
            </ExportSettings>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>

    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="E-mail" Behaviors="Default" Height="650px" Width="1300px">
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
    <script type="text/javascript">
        function anchoColumnas() {
            var grid = $find("<%= RadgvDemoEstima.ClientID %>");
            var columns = grid.get_masterTableView().get_columns();
            for (var i = 0; i < columns.length; i++) {
                columns[i].resizeToFit();
            }
        }
    </script>

</asp:Content>
