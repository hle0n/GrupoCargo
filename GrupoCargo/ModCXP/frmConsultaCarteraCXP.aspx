<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmConsultaCarteraCXP.aspx.cs" Inherits="GrupoCargo.ModCXP.frmConsultaCarteraCXP" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Consulta de Cartera de Proveedores" CodigosGen="" />
    </div>
    <div class="container-fluid">
        <asp:Table runat="server">
            <asp:TableRow>
                <asp:TableCell>
                        <asp:Label ID="Label18" Text="Tercero" runat="server" Width="100px" >
                        </asp:Label>
                </asp:TableCell>
                <asp:TableCell>
                        <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="350px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" DropDownWidth="300" >
                        </telerik:RadComboBox>
                </asp:TableCell>
                <asp:TableCell>
                        <asp:Label ID="Label1" Text="Nro Obligacion" runat="server" Width="100px">
                        </asp:Label>
                </asp:TableCell>
                <asp:TableCell>
                        <asp:TextBox ID="txtObligacion" runat="server" Width="200px"></asp:TextBox>
                </asp:TableCell>
                <asp:TableCell>
                        <asp:Label ID="Label2" Text="" runat="server" Width="100px">
                        </asp:Label>
                </asp:TableCell>
                <asp:TableCell>
                    <asp:Button ID="btnConsulta" runat="server" Text="Consultar Informacion..." OnClick="btnConsulta_Click" Font-Size="9pt" Width="200px" CssClass="btn btn-default active" />
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </div>
    <div>
         <asp:Panel runat="server" Height="15px" ></asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="FiltroRevisar" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnItemCommand="FiltroRevisar_ItemCommand" 
                MasterTableView-CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false">
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView CommandItemDisplay="Top" CommandItemSettings-ShowExportToExcelButton="true" >
                <Columns> 
                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Selected" ImageUrl="/Images/buscar.png" UniqueName="SelectColumn"
                        Resizable="false"> 
                        <HeaderStyle Width="30px" Font-Size="8pt" ForeColor="white" HorizontalAlign="Center" ></HeaderStyle>
                        <ItemStyle Width="30px" Font-Size="8pt" />
                    </telerik:GridButtonColumn>
                    <telerik:GridBoundColumn HeaderText="Dcto" UniqueName="DOCUMENTO" DataField="DOCUMENTO" AllowSorting="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="40px"/>
                        <ItemStyle Width="40px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="No Dcto" UniqueName="NUMERO_CPB" DataField="NUMERO_CPB">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Obligacion" UniqueName="NUMERO_OBL" DataField="NUMERO_OBL">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Fecha" UniqueName="FECHA" DataField="FECHA" DataFormatString="{0:dd MMM yyyy}">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="90px"/>
                        <ItemStyle Width="90px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Tercero" UniqueName="TERCERO" DataField="TERCERO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Cuenta" UniqueName="COD_CUENTA" DataField="COD_CUENTA">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="LNA" UniqueName="LNA" DataField="LNA">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="50px"/>
                        <ItemStyle Width="50px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="File" UniqueName="WFILE" DataField="WFILE">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="90px"/>
                        <ItemStyle Width="90px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn HeaderText="Saldo" UniqueName="SALDO" DataField="SALDO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="120px" HorizontalAlign="Right"/>
                        <ItemStyle Width="120px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True">
                <Scrolling AllowScroll="true" ScrollHeight="350px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
    <div>
        <asp:Panel runat="server" Height="15px"></asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" >
            <MasterTableView EditMode="InPlace" TableLayout="Fixed" CommandItemSettings-ShowExportToExcelButton="true" >
                <Columns> 
                     <telerik:GridBoundColumn HeaderText="Dcto" UniqueName="DOCUMENTO" DataField="DOCUMENTO" AllowSorting="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="40px"/>
                        <ItemStyle Width="40px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="No Dcto" UniqueName="NUMERO_CPB" DataField="NUMERO_CPB">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Concepto" UniqueName="CONCEPTO" DataField="CONCEPTO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="200px"/>
                        <ItemStyle Width="200px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Obligacion" UniqueName="NUMERO_OBL" DataField="NUMERO_OBL">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Fecha" UniqueName="FECHA" DataField="FECHA" DataFormatString="{0:dd MMM yyyy}">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="90px"/>
                        <ItemStyle Width="90px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="File" UniqueName="WFILE" DataField="WFILE">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="90px"/>
                        <ItemStyle Width="90px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="D/C" UniqueName="MVOCD" DataField="MVOCD">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn HeaderText="Saldo" UniqueName="SALDO" DataField="SALDO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="120px" HorizontalAlign="Right"/>
                        <ItemStyle Width="120px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                </Columns>
                <FooterStyle BackColor="#FFFFCC" ForeColor="Black" Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" />
            </MasterTableView>
        </telerik:RadGrid>
    </div>
</asp:Content>
