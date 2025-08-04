<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmBLnfoAct.aspx.cs" Inherits="GrupoCargo.ModDocu.frmBLInfoAct" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="LBLTITULO" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="ADMINISTRAR DEMORAS CONTENEDORES"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="height: 5px"></div>

    <div class="row">
        <div class="col-md-3" style="border-style: solid; border-color: white; width: 450px;">
            <asp:Label ID="Label1" Text="FECHA DE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHADE" DateInput-Width="450px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true" AutoPostBack="true" OnSelectedDateChanged="RdteFECHADE_SelectedDateChanged"></telerik:RadDatePicker>

        </div>
        <div class="col-md-3" style="border-style: solid; border-color: white; width: 450px;">
            <asp:Label ID="Label22" Text="FECHA&nbspHASTA:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHASTA" DateInput-ReadOnly="true" DateInput-Width="500px" runat="server" Width="272px" MinDate="1899-01-01" MaxDate="2599-12-31" AutoPostBack="true" OnSelectedDateChanged="RdteFECHASTA_SelectedDateChanged"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3" style="border-style: solid; border-color: #2E9AFE; width: 550px; background-color: #E6E6E6">
            <asp:Label ID="Label18" Text="ACTIVIDAD" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboACTIVIDAD" runat="server" AppendDataBoundItems="true" Width="300px" EmptyMessage="Seleccione..." AutoPostBack="true" Culture="es-CO" EnableLoadOnDemand="true" OnSelectedIndexChanged="cboACTIVIDAD_SelectedIndexChanged" OnItemsRequested="cboACTIVIDAD_ItemsRequested">
            </telerik:RadComboBox>
            <telerik:RadCheckBox ID="RtxtChkNoContieneAct" runat="server" Checked="false" Text="No Contiene" OnCheckedChanged="RtxtChkNoContieneAct_CheckedChanged"></telerik:RadCheckBox>
        </div>
    </div>
    <div style="height: 10px"></div>
    <div runat="server" id="divButton" visible="true" style="text-align: right; width: 99%">
        <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server" />

    </div>
    <div>
        <telerik:RadGrid ID="RadgvFILE" Font-Size="10px" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" Height="600px" OnItemDataBound="RadgvFILE_ItemDataBound"
            AllowSorting="True"
            GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true" PagerStyle-Visible="true" OnItemCommand="RadgvFILE_ItemCommand" OnNeedDataSource="RadgvFILE_NeedDataSource"
            Skin="Telerik" Width="100%">
            <MasterTableView AutoGenerateColumns="false">
                <Columns>
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscarBL" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderText="BL" HeaderTooltip="Consultar BL"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px" HeaderStyle-BackColor="#ffffff" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#0033cc" HeaderStyle-Font-Names="Agency FB" HeaderStyle-Font-Size="15px"
                        ImageUrl="/Images/lupaazulclar.jpg"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="BuscarBL">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscarDEMO" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderText="LD" HeaderTooltip="Consultar Demoras"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px" HeaderStyle-BackColor="#ffffff" HeaderStyle-Font-Bold="true" HeaderStyle-ForeColor="#0033cc" HeaderStyle-Font-Names="Agency FB" HeaderStyle-Font-Size="15px"
                        ImageUrl="/Images/buscarAmari.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="BuscarDEMO">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>

                    <telerik:GridBoundColumn DataField="BL_ORIG" HeaderText="HBL" SortExpression="BL_ORIG"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Viaje" HeaderText="VIAJE" SortExpression="Viaje"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Shipment_ID" HeaderText="SHIPMENT_ID (FILE)" SortExpression="Shipment_ID"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Linea" HeaderText="LINEA" SortExpression="Linea"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="BUQUE" HeaderText="BUQUE" SortExpression="BUQUE"></telerik:GridBoundColumn>
                    <%-- <telerik:GridBoundColumn DataField="DOCUMENTOS" HeaderText="DOCUMENTOS" SortExpression="DOCUMENTOS"></telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="ETA" HeaderText="ETA" SortExpression="ETA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ATA" HeaderText="ATA" SortExpression="ATA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="DIAS_LIBRES" HeaderText="DIAS LIBRES" SortExpression="DIAS_LIBRES"></telerik:GridBoundColumn>
                    <%--    <telerik:GridBoundColumn DataField="OTM" HeaderText="OTM" SortExpression="OTM"></telerik:GridBoundColumn>--%>
                    <%--         <telerik:GridBoundColumn DataField="Transp" HeaderText="TRANSPO" SortExpression="Transp"></telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="Origen" HeaderText="ORIGEN" SortExpression="Origen"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Destino" HeaderText="DESTINO" SortExpression="Destino"></telerik:GridBoundColumn>
                    <%--      <telerik:GridBoundColumn DataField="SERVICE_LEVEL" HeaderText="SERVICE" SortExpression="SERVICE_LEVEL"></telerik:GridBoundColumn>--%>
                    <%--        <telerik:GridBoundColumn DataField="HBL" HeaderText="HBL" SortExpression="HBL"></telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="MBL" HeaderText="MBL" SortExpression="MBL"></telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="SITIO_DESCARGUE" HeaderText="MUELLE DESCARGUE" SortExpression="SITIO_DESCARGUE"></telerik:GridBoundColumn>

                    <telerik:GridDateTimeColumn DataField="Fecha_Creacion" HeaderText="FECHA_CREACION" SortExpression="Fecha_Creacion"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="Actividad" HeaderText="ACTIVIDAD" SortExpression="Actividad">
                        <HeaderStyle Width="800px" />
                        <ItemStyle Width="800px" />
                    </telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="Fecha_Actividad" HeaderText="FECHA_ACTIVIDAD" SortExpression="Fecha_Actividad"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="CantCntr" HeaderText="Cant.Contededores" SortExpression="CantCntr"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Nit_cliente" HeaderText="NIT CLIENTE" SortExpression="Nit_cliente"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Nombre_Cliente" HeaderText="NOMBRE CLIENTE" SortExpression="Nombre_Cliente"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="EMAIL" HeaderText="EMAIL" SortExpression="EMAIL"></telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
            <FilterMenu></FilterMenu>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
</asp:Content>
