<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmCargaTarifas.aspx.cs" Inherits="GrupoCargo.ModLogi.frmCargaTarifas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div>
    <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Cargar archivo de Excel" CodigosGen="" />
</div>
<div class="row">
    <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="10" Font-Size="9pt" RepeatDirection="Horizontal" Width="100%" >
        <asp:ListItem Value="1">Tarifas Aereas</asp:ListItem>
        <asp:ListItem Value="2">Tarifas FCL</asp:ListItem>
        <asp:ListItem Value="3">Tarifas LCL</asp:ListItem>
        <asp:ListItem Value="4">Tarifas Terrestres</asp:ListItem>
        <asp:ListItem Value="5">Seguro Internacional</asp:ListItem>
        <asp:ListItem Value="6">Aduana</asp:ListItem>
        <asp:ListItem Value="7">Tarifas Cargos Adicionales</asp:ListItem>
        <asp:ListItem Value="8">Cargos ORIGEN/DESTINO</asp:ListItem>
        <asp:ListItem Value="9">Tarifas Zip Code</asp:ListItem>
    </asp:RadioButtonList>
</div>
<div>
  <asp:table class="table table-sm" runat="server">
         <asp:TableRow>
             <asp:TableCell>
                 <asp:Label ID="Label1" runat="server" Text="Buscar Archivo Excel:" Font-Size="10pt" Width="130px"></asp:Label>
             </asp:TableCell>
             <asp:TableCell>
                <asp:FileUpload ID="FileUploadControl" runat="server" Font-Size="10pt" Height="28px" Width="320px">
                </asp:FileUpload>
             </asp:TableCell>
             <asp:TableCell>
                 <asp:Button ID="BtnEnviar" runat="server" CssClass="btn btn-info" Font-Size="10pt" Text="Cargar informacion" OnClick="BtnEnviar_Click"  Width="240px" BackColor="#00869E" ForeColor="White"/>
             </asp:TableCell>
         </asp:TableRow>
     </asp:Table>
</div>
<div>
    <telerik:RadLabel runat="server" ID="Txtmessg" Text="" Font-Names="Tahoma" Font-Size="14px"></telerik:RadLabel>
</div>
<div>
    <telerik:RadGrid ID="RdDetalle" AutoGenerateColumns="True" runat="server" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Font-Names="verdana" HeaderStyle-Font-Size="8pt" AllowPaging="True" PageSize="30">
    </telerik:RadGrid>
</div>
<div>
    <asp:Panel ID="Panel1" runat="server" Height="22px" BackColor="#0059DF" >
        <telerik:RadLabel ID="RadLabel1" Text="Shipment ID - Repetidos" runat="server" ForeColor="White" Font-Bold="True" Font-Names="verdana" Font-Size="8pt"></telerik:RadLabel>
    </asp:Panel>
</div>
<div>
    <telerik:RadGrid ID="RdRepetidos" AutoGenerateColumns="False" runat="server" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Font-Names="verdana" HeaderStyle-Font-Size="8pt" AllowPaging="True" PageSize="30">
        <MasterTableView>
            <Columns>
                <telerik:GridTemplateColumn HeaderText="PORT OF LOAD" DataField="PORT_OF_LOAD">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtPortLoad" Text='<%#Eval("PORT OF LOAD")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="PORT OF DISCHARGE" DataField="PORT_OF_DISCHARGE">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtPORT_OF_DISCHARGE" Text='<%# Eval("PORT OF DISCHARGE")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="CARRIER" DataField="CARRIER">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtCARRIER" Text='<%# Eval("CARRIER")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="AGENT" DataField="AGENT">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtAGENT" Text='<%# Eval("AGENT")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="CONTRACT" DataField="CONTRACT">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtCONTRACT" Text='<%# Eval("CONTRACT")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="20ST" DataField="20ST">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtF6" Text='<%# Eval("20ST")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="40ST" DataField="40ST">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtF7" Text='<%# Eval("40ST")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="40HC" DataField="40HC">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="Txt40HC" Text='<%# Eval("40HC")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="NOR" DataField="NOR">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtNOR" Text='<%# Eval("NOR")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="PROFIT AGENT" DataField="PROFIT_AGENT">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtPROFIT_AGENT" Text='<%# Eval("PROFIT AGENT")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="MBL RELEASE" DataField="MBL_RELEASE">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="TxtMBL_RELEASE" Text='<%# Eval("MBL RELEASE")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="FREE DAYS 20" DataField="FREE_DAYS_20">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtFREE_DAYS_20" Text='<%# Eval("FREE DAYS 20")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="FREE DAYS 40" DataField="FREE_DAYS_40">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtFREE_DAYS_40" Text='<%# Eval("FREE DAYS 40")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="FREE DAYS NOR" DataField="FREE_DAYS_NOR">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtFREE_DAYS_NOR" Text='<%# Eval("FREE DAYS NOR")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="VALIDITY FROM" DataField="VALIDITY_FROM">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtVALIDITY_FROM" Text='<%# Eval("VALIDITY FROM")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="VALIDITY END" DataField="VALIDITY_END">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtVALIDITY_END" Text='<%# Eval("VALIDITY END")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="THC DESTINATION" DataField="THC_DESTINATION">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtTHC_DESTINATION" Text='<%# Eval("THC DESTINATION")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="ISPS" DataField="ISPS">
                    <ItemTemplate>
                        <telerik:RadLabel runat="server" ID="txtISPS" Text='<%# Eval("ISPS")%>'></telerik:RadLabel>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px" />
                    <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                </telerik:GridTemplateColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
</div>
</asp:Content>
