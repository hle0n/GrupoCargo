<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmGeneraXML.aspx.cs" Inherits="GrupoCargo.ModDocu.frmGeneraXML" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Generar archivos XML DIAN" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <asp:Panel ID="panel5" ViewStateMode="Enabled"  runat="server" Width="100%" Height="10px" BackColor="#ffffff" HorizontalAlign="Left" BorderColor="#E5E5E5" EnableTheming="True">
    </asp:Panel>
    <div class="form-group col-md-12">
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label2" Text="Viaje :" runat="server" Width="60px" Font-Size="8pt" ></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadTextBox ID="RtxtViaje" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label1" Text="" runat="server" Width="60px" Font-Size="8pt" ></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Button ID="btnConsultar" runat="server" Text="Consultar BLs..." BackColor="#0066CC" ForeColor="White"  OnClick="btnConsultar_Click" Width="200px"/>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label4" Text="Cantidad Codigos DIAN :" runat="server" Width="130px" Font-Size="8pt" ></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadNumericTextBox ID="rdnCodDIAN" runat="server" Value="0" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label5" Text="Codigos 1166 :" runat="server" Width="100px" Font-Size="8pt" ></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadTextBox ID="txtCodigos1166" runat="server" TextMode="MultiLine" Width="600px"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                   <asp:Label ID="Label3" Text="" runat="server" Width="60px" Font-Size="8pt" ForeColor="White"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Button ID="btnGenerar" runat="server" Text="Generar archivo XML..." BackColor="#0066CC" ForeColor="White" OnClick="btnGenerar_Click" Width="200px"/>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </div>
    <div>
         <asp:Label ID="lblRespuesta" Text="" runat="server"></asp:Label>
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotification1" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="RdDetalle_NeedDataSource">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView DataMember="Pagosdet" TableLayout="Fixed" Font-Size="8pt">
                <Columns> 
                    <telerik:GridTemplateColumn HeaderText="S/N" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Sel" runat="server" Text="" AutoPostBack="false"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px"/>
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn  HeaderText="Bl Master" UniqueName="BLMASTER" DataField="BLMASTER" ReadOnly="true" >
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="50px"/>
                        <ItemStyle Width="50px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Buque" UniqueName="NAV" DataField="NAV" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="200px"/>
                        <ItemStyle Width="200px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="File" UniqueName="NEGOCIO" DataField="NEGOCIO" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="120px"/>
                        <ItemStyle Width="120px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Puerto" UniqueName="PTO" DataField="PTO" >
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Linea" UniqueName="LINEA" DataField="LINEA" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="90px"/>
                        <ItemStyle Width="90px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Shipper" UniqueName="SHIPPER" DataField="SHIPPER" >
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="250px"/>
                        <ItemStyle Width="250px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

</asp:Content>


