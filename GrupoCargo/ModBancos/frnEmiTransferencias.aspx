<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frnEmiTransferencias.aspx.cs" Inherits="GrupoCargo.ModBancos.frnEmiTransferencias" %>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
   <div>
        <asp:Panel ID="panel2"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="Panel1" runat="server" Width ="100%" BackColor="#00869E">
            <asp:Label ID="Label1" runat="server" Text="Emitir transferencias y generar archivo del banco" ForeColor="White" Font-Size="14"></asp:Label>
        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="panel4"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div>
        <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Horizontal">
            <asp:ListItem Selected="True" Value="1">Pago a Proveedores</asp:ListItem>
            <asp:ListItem Value="2">Pago Obligaciones de Nomina</asp:ListItem>
            <asp:ListItem Value="3">Cajas Menores</asp:ListItem>
        </asp:RadioButtonList>

        <asp:Label ID="Label4" Text="Fecha Proceso:" runat="server" Width="100px" >
        </asp:Label>
        <telerik:RadDatePicker ID="RdFechaProceso" runat="server"></telerik:RadDatePicker>
        <asp:Label ID="Label2" Text="Banco:" runat="server" Width="60px" >
        </asp:Label>
        <telerik:RadComboBox ID="cboBanco" runat="server" AppendDataBoundItems="true" Width="300px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="8pt" AutoPostBack="true" OnSelectedIndexChanged="cboBanco_SelectedIndexChanged">
        </telerik:RadComboBox>
        <asp:Label ID="Label5" Text="Linea:" runat="server" Width="50px" >
        </asp:Label>
        <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" Width="220px" EnableLoadOnDemand="true"  EmptyMessage="Seleccione..." AutoPostBack="true" OnSelectedIndexChanged="cboLinea_SelectedIndexChanged" Font-Size="8pt">
        </telerik:RadComboBox>
        <asp:Label ID="Label3" Text="Total:" runat="server" Width="60px" >
        </asp:Label>
        <telerik:RadNumericTextBox ID="TotalPagar" runat="server" Width="140" EnabledStyle-HorizontalAlign="Right" Font-Size="8.5pt" EmptyMessageStyle-HorizontalAlign="Right" DisabledStyle-HorizontalAlign="Right" FocusedStyle-HorizontalAlign="Right"></telerik:RadNumericTextBox>
    </div>
    <div>
        <asp:Panel ID="panel5" ViewStateMode="Enabled"  runat="server" Width="100%" Height="10px" BackColor="#ffffff" HorizontalAlign="Left" BorderColor="#E5E5E5" EnableTheming="True">
        </asp:Panel>
        <asp:CheckBox ID="ChkPagoD" runat="server" Text=".-GENERAR COMPROBANTE CONTABLE" Font-Size="8pt" BorderStyle="Solid" TextAlign="Right" BorderColor="#00869E" BorderWidth="1pt"  Width="280px" CssClass="col-md-10"/>
        <asp:Label ID="Label6" runat="server" Text="" Width="50px"></asp:Label>
        <telerik:RadButton ID="BtnGrabar" runat="server" Text="Grabar / Actualizar" Font-Size="8pt" Height="30" Width="300" OnClick="BtnGrabar_Click" BorderStyle="None" ></telerik:RadButton>
    </div>

    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="RdDetalle_NeedDataSource">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView DataMember="Pagosdet" EditMode="InPlace" TableLayout="Auto" Font-Size="8pt">
                <Columns> 
                     <telerik:GridBoundColumn  HeaderText="Banco" UniqueName="BANCO_GI" DataField="BANCO_GI" ReadOnly="true" >
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="50px"/>
                        <ItemStyle Width="50px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Tercero" UniqueName="TERCERO" DataField="TERCERO" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Beneficiario" UniqueName="BENEFICIA" DataField="BENEFICIA" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="250px"/>
                        <ItemStyle Width="250px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Factura" UniqueName="FACTURA" DataField="FACTURA" >
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Cta" UniqueName="MODELO" DataField="MODELO" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="60px"/>
                        <ItemStyle Width="60px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn HeaderText="Valor" UniqueName="VALOR" DataField="VALOR" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="100px" HorizontalAlign="Right"/>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn HeaderText="USD" UniqueName="VAL_DESC" DataField="VAL_DESC" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" >
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="70px" HorizontalAlign="Right"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn HeaderText="Tasa" UniqueName="RENTABILID" DataField="RENTABILID" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" >
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="100px" HorizontalAlign="Right"/>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn HeaderText="USD*Tasa" UniqueName="VAL_RETE" DataField="VAL_RETE" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" >
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="100px" HorizontalAlign="Right"/>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn  HeaderText="Cta Destino" UniqueName="CUENTA_BAN" DataField="CUENTA_BAN" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Ciudad" UniqueName="CIUDAD" DataField="CIUDAD" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px"/>
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="CXP" UniqueName="CTAXPAG" DataField="CTAXPAG" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px"/>
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="LNA" UniqueName="LNA" DataField="LNA" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px"/>
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>
</asp:Content>
