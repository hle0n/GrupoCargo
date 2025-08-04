<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmActualizaDiasLibres.aspx.cs" Inherits="GrupoCargo.ModDocu.frmActualizaDiasLibres" %>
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
        <telerik:RadGrid ID="RdDetalle" AutoGenerateColumns="False" runat="server" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Font-Names="verdana" HeaderStyle-Font-Size="8pt" >
            <MasterTableView>
                 <Columns>
                        <telerik:GridTemplateColumn HeaderText="Shipment ID" DataField="CODIGO">
                            <ItemTemplate>
                                <telerik:RadLabel runat="server" ID="TxtFile" Text='<%#Eval("CODIGO")%>'></telerik:RadLabel>
                            </ItemTemplate>
                            <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                            <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="150px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Master BL" DataField="BL_MASTER">
                            <ItemTemplate>
                                <telerik:RadLabel runat="server" ID="Txtmaster" Text='<%# Eval("BL_MASTER")%>'></telerik:RadLabel>
                            </ItemTemplate> 
                            <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                            <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="150px" />
                        </telerik:GridTemplateColumn>
                         <telerik:GridTemplateColumn HeaderText="BL Hijo" DataField="BL_HIJO">
                            <ItemTemplate>
                                <telerik:RadLabel runat="server" ID="Txtmaster" Text='<%# Eval("BL_HIJO")%>'></telerik:RadLabel>
                            </ItemTemplate> 
                            <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                            <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="150px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Dias Hijo" DataField="DIAS_LIBRES">
                            <ItemTemplate>
                                <telerik:RadLabel runat="server" ID="DiashIJO" Text='<%# Eval("DIAS_LIBRES")%>'></telerik:RadLabel>
                            </ItemTemplate> 
                            <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                            <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="100px" />
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Buque" DataField="VESSEL">
                            <ItemTemplate>
                                <telerik:RadLabel runat="server" ID="DiasMaster" Text='<%# Eval("VESSEL")%>'></telerik:RadLabel>
                            </ItemTemplate> 
                            <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="200px"/>
                            <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="200px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
        </telerik:RadGrid>
    </div>
</asp:Content>
