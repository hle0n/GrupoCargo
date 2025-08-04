<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmCargaExcel_KN.aspx.cs" Inherits="GrupoCargo.ModLogi.frmCargaExcel_KN" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div>
    <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Cargar archivo de Excel" CodigosGen="" />
</div>
<div class="form-group col-md-12">
     <asp:Table CssClass="table table-striped" runat="server">
         <asp:TableRow>
             <asp:TableCell>
                 <asp:Label ID="Label1" runat="server" Text="Buscar Archivo Excel:" Font-Size="10px"></asp:Label>
             </asp:TableCell>
             <asp:TableCell>
                <asp:FileUpload ID="FileUploadControl" runat="server" Font-Size="10px">
                </asp:FileUpload>
             </asp:TableCell>
             <asp:TableCell>
                 <asp:Button ID="BtnEnviar" runat="server" Font-Size="10px" Text="Cargar informacion" OnClick="BtnEnviar_Click" ButtonType="SkinnedButton" Width="240px" BackColor="#00869E" ForeColor="White"/>
             </asp:TableCell>
         </asp:TableRow>
     </asp:Table>
</div>
<div>
    <telerik:RadLabel runat="server" ID="Txtmessg" Text="" Font-Names="Tahoma" Font-Size="14px"></telerik:RadLabel>
</div>
<div>
    <telerik:RadGrid ID="RdDetalle" AutoGenerateColumns="False" runat="server" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Font-Names="verdana" HeaderStyle-Font-Size="8pt" AllowPaging="True" PageSize="30">
        <MasterTableView>
             <Columns>
                    <telerik:GridTemplateColumn HeaderText="Shipment ID" DataField="CODIGO">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="TxtFile" Text='<%#Eval("CODIGO")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Master BL" DataField="BL_MASTER">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="Txtmaster" Text='<%# Eval("BL_MASTER")%>'></telerik:RadLabel>
                        </ItemTemplate> 
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="ETA" DataField="EST_ARRIVE">
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("EST_ARRIVE", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="110px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="110px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Pto Origen" DataField="PORT_ORIG">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("PORT_ORIG")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Pto Destino" DataField="PORT_DEST">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("PORT_DEST")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="40px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Aer Origen" DataField="AIR_ORIG">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("AIR_ORIG")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Aer Destino" DataField="AIR_DEST">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("AIR_DEST")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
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
                    <telerik:GridTemplateColumn HeaderText="Shipment ID" DataField="CODIGO">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="TxtFile" Text='<%#Eval("CODIGO")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Master BL" DataField="BL_MASTER">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="Txtmaster" Text='<%# Eval("BL_MASTER")%>'></telerik:RadLabel>
                        </ItemTemplate> 
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="120px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="120px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="ETA" DataField="EST_ARRIVE">
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("EST_ARRIVE", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="110px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="110px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Viaje" DataField="VOYAGE">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("VOYAGE")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Sitio Descargue" DataField="SITIO_DESCARGUE">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("SITIO_DESCARGUE")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="40px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Buque" DataField="VESSEL">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" Text='<%# Eval("VESSEL")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
    </telerik:RadGrid>
</div>
</asp:Content>
