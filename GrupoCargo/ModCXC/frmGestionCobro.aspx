<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmGestionCobro.aspx.cs" Inherits="GrupoCargo.ModCXC.frmGestionCobro" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="height:15px" ></div>
<asp:Panel id ="panelcabezagen" runat="server"   style="background-color: #00869E;  height: 35px !Important; border-radius: 5px; border-bottom-left-radius:15px;   color: #FFFFFF;">
           <%-- <td>--%> <asp:Label ID="lblTituloGen"  style="font-size:20px; color: #FFFFFF; left:17px ; position:relative;top:1px;display:inline-block;font-family:'Glyphicons Halflings';-webkit-font-smoothing:antialiased;font-style:normal;font-weight:normal;line-height:1" runat="server" Text="GESTION DE COBRO POR CIUDAD"  ></asp:Label><%--</td>--%>
</asp:Panel>
<%--    <div>
        <asp:Panel ID="Panel1" runat="server" Width ="100%" BackColor="#00869E">
            <asp:Label ID="Label1" runat="server" Text="Gestion de cobro por ciudad" ForeColor="White" Font-Size="14"></asp:Label>
        </asp:Panel>
    </div>--%>
    <div>
        <asp:Panel ID="panel4"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>
    <div>
        <asp:Label ID="Label5" Text="Ciudad:" runat="server" Width="100px" >
        </asp:Label>
        <telerik:RadComboBox ID="cboSUCURSAL" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Ciudad..." OnSelectedIndexChanged="cboSUCURSAL_SelectedIndexChanged" AutoPostBack="True">
        </telerik:RadComboBox>
    </div>
    <div>
        <asp:Panel ID="panelw"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="Panel2" runat="server" Width="100%" ScrollBars="Vertical">
            <telerik:RadGrid ID="FiltroCliente" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="FiltroCliente_NeedDataSource" OnItemCommand="FiltroCliente_ItemCommand" >
                <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
                <ClientSettings>
                    <Selecting AllowRowSelect="True" />
                </ClientSettings>
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Sel." >
                            <ItemTemplate>
                                <telerik:RadCheckBox ID="Sel" runat="server" Text=""  AutoPostBack="true"></telerik:RadCheckBox>
                            </ItemTemplate>
                            <HeaderStyle BackColor="#00869E" ForeColor="White"/>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn  HeaderText="Tercero" UniqueName="Tercero" DataField="TERCERO">
                            <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" />
                            <ItemStyle Width="100px" Font-Size="8pt"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn  HeaderText="Nombre" UniqueName="Cliente" DataField="CLIENTE">
                            <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt"/>
                            <ItemStyle Width="400px" Font-Size="8pt"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Telefono" UniqueName="Telefono" DataField="TELEFONO">
                            <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt"/>
                            <ItemStyle Width="150px" Font-Size="8pt"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn  HeaderText="Email" UniqueName="Email" DataField="EMAIL">
                            <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="8pt"/>
                            <ItemStyle Width="300px" Font-Size="8pt"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn HeaderText="Envia circular" >
                            <ItemTemplate>
                                <telerik:RadCheckBox ID="Envia" runat="server" Text="" UniqueName="Envia" AutoPostBack="false"></telerik:RadCheckBox>
                            </ItemTemplate>
                            <HeaderStyle BackColor="#00869E" ForeColor="White"/>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </asp:Panel>
    </div>
    <div>
        <asp:Panel ID="panel3"  runat="server" Width="100%" Height="15px"></asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="RdCartera" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnBatchEditCommand="RdCartera_BatchEditCommand">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView EditMode="Batch" CommandItemDisplay="Top" DataKeyNames="NUMERO_OBL" AllowAutomaticDeletes="False" AllowAutomaticInserts="False" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="False" CommandItemSettings-ShowRefreshButton="False" CommandItemSettings-SaveChangesText="Grabar / Actualizar">
             <Columns>
<%--                    <telerik:GridEditCommandColumn HeaderText="Editar" ButtonType="ImageButton" EditImageUrl="../Images/memobook.gif" HeaderStyle-HorizontalAlign="Center">
                        <HeaderStyle ForeColor="White" BackColor="#00869E"/>
                        <ItemStyle Width="70px" Font-Size="8pt"/>
                    </telerik:GridEditCommandColumn>--%>
                    <telerik:GridTemplateColumn  HeaderText="Dcto" >
                        <ItemTemplate>
                            <%#Eval("DOCUMENTO")%>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px" />
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Numero">
                        <ItemTemplate>
                            <%#Eval("NUMERO_OBL")%>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Fecha" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("FECHA_OBL", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="100px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Credito" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("DIAS_CRED", "{0:N2}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="No. Dias" >
                        <ItemTemplate>
                             <asp:Label runat="server" Text='<%# Eval("DIAS", "{0:N2}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="COP" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("VALORCOP", "{0:N2}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="150px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="USD" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("VALORUSD", "{0:N2}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt"  HorizontalAlign="Right" Width="150px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Comentario" UniqueName="MENSAJE">
                        <ItemTemplate>
                            <%#Eval("MENSAJE")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:textbox id="EdMensaje" runat="server" Text='<%# Bind("MENSAJE")%>'  Font-Names="verdana" Font-Size="8pt" Width="350px"></asp:textbox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="350px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="350px" />
                    </telerik:GridTemplateColumn>
                </Columns>
                <EditFormSettings>
                <EditColumn UniqueName="EditCommandColumn1" FilterControlAltText="Filter EditCommandColumn1 column"></EditColumn>
                </EditFormSettings>
            </MasterTableView>

        </telerik:RadGrid>
    </div>
    <div>
        <asp:Button ID="btnEnviaCorreo" runat="server" Text="Enviar circularizacion..." BackColor="#00869E" ForeColor="White" Width="300px" OnClick="btnEnviaCorreo_Click" />
    </div>
</asp:Content>

