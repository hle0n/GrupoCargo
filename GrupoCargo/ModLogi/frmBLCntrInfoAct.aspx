<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmBLCntrInfoAct.aspx.cs" Inherits="GrupoCargo.ModLogi.frmBLCntrInfoAct" %>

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
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscarBL" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar BL"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px"
                        ImageUrl="/Images/buscar.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="Buscar">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>
                    <%--             <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscarDEMO" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar Demoras"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px"
                        ImageUrl="/Images/buscarAmari.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="BuscarDEMO">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>--%>
                    <%--                      SELECT distinct DETCARGAF.IDEN, DETCARGAf.CNTRSIZE,DETCARGAf.CNTRtypo, FILECAB.codigo, FILECAB.REAL_ARR, FILEFECH.REAL, FILECAB.DIAS_LIBRES, dateadd(d,FILECAB.DIAS_LIBRES -1,FILEFECH.REAl) as Eta_devolucion , FILECAB.PORT_DEST, filecab.VOYAGE_APL,
                     FILECAB.BL_HIJO, cntr.ULT_MOVIM--%>

                    <telerik:GridBoundColumn DataField="IDEN" HeaderText="CONTENEDOR" SortExpression="IDEN"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CNTRSIZE" HeaderText="TAMAÑO" SortExpression="CNTRSIZE"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CNTRSIZE" HeaderText="TAMAÑO" SortExpression="CNTRSIZE"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="CNTRtypo" HeaderText="TIPO" SortExpression="CNTRtypo"></telerik:GridBoundColumn>

                    <%--              <telerik:GridBoundColumn DataField="BL_ORIG" HeaderText="HBL" SortExpression="BL_ORIG"></telerik:GridBoundColumn>
                      <telerik:GridBoundColumn DataField="Viaje" HeaderText="VIAJE" SortExpression="Viaje"></telerik:GridBoundColumn>--%>
                    <telerik:GridBoundColumn DataField="codigo" HeaderText="SHIPMENT_ID (FILE)" SortExpression="codigo"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="DIAS_LIBRES" HeaderText="DIA LIBRES" SortExpression="DIAS_LIBRES"></telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="Eta_devolucion" HeaderText="ETA&nbspDEVOLUCION" SortExpression="Eta_devolucion"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="PORT_DEST" HeaderText="PUERTO&nbspDESTINO" SortExpression="PORT_DEST"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="VOYAGE_APL" HeaderText="LINEA" SortExpression="VOYAGE_APL"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="BL_HIJO" HeaderText="HBL" SortExpression="BL_HIJO"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ULT_MOVIM" HeaderText="MOVIMIENTO" SortExpression="ULT_MOVIM"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ETA" HeaderText="ETA" SortExpression="ETA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="REAL_ARR" HeaderText="ATA" SortExpression="REAL_ARR"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="DIAS_LIBRES" HeaderText="DIAS LIBRES" SortExpression="DIAS_LIBRES"></telerik:GridBoundColumn>
                    <telerik:GridDateTimeColumn DataField="REAL" HeaderText="FECHA_ACTIVIDAD" SortExpression="REAL"></telerik:GridDateTimeColumn>
                    <telerik:GridBoundColumn DataField="ULT_MOVIM" HeaderText="MOVIMIENTO" SortExpression="ULT_MOVIM"></telerik:GridBoundColumn>
                </Columns>
                   
            </MasterTableView>
            <FilterMenu></FilterMenu>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True"><Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
</asp:Content>
