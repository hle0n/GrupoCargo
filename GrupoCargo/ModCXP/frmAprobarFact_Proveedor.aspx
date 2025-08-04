<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmAprobarFact_Proveedor.aspx.cs" Inherits="GrupoCargo.ModCXP.frmAprobarFact_Proveedor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:Panel ID="panel2"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>
    <div>
        <div style="height:15px" ></div>
<asp:Panel id ="panelcabezagen" runat="server"   style="background-color: #00869E;  height: 35px !Important; border-radius: 5px; border-bottom-left-radius:15px;   color: #FFFFFF;">
           <%-- <td>--%> <asp:Label ID="lblTituloGen"  style="font-size:20px; color: #FFFFFF; left:17px ; position:relative;top:1px;display:inline-block;font-family:'Glyphicons Halflings';-webkit-font-smoothing:antialiased;font-style:normal;font-weight:normal;line-height:1" runat="server" Text="APROBAR FACTURAS PROVEEDOR"></asp:Label><%--</td>--%>
</asp:Panel>

<%--        <asp:Panel ID="Panel1" runat="server" Width ="100%" BackColor="#00869E">
            <asp:Label ID="Label1" runat="server" Text="Aprobar facturas de Proveedores" ForeColor="White" Font-Size="14"></asp:Label>
        </asp:Panel>--%>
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
        <asp:Label ID="Label5" Text="Responsable:" runat="server" Width="100px" >
        </asp:Label>
        <telerik:RadComboBox ID="cboResponsable" runat="server" AppendDataBoundItems="true" Width="350px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Ciudad..." AutoPostBack="true" OnSelectedIndexChanged="cboResponsable_SelectedIndexChanged" >
        </telerik:RadComboBox>
    </div>
    <div>
        <asp:Panel ID="panelw"  runat="server" Width="100%" Height="15px">
        </asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="FiltroAprobar" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="FiltroAprobar_NeedDataSource" OnBatchEditCommand="FiltroAprobar_BatchEditCommand" OnItemCommand="FiltroAprobar_ItemCommand" >
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView EditMode="Batch" CommandItemDisplay="Top" DataKeyNames="NUMERO_FAC" AllowAutomaticDeletes="False" AllowAutomaticInserts="False" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="False" CommandItemSettings-ShowRefreshButton="False" CommandItemSettings-SaveChangesText="Grabar / Actualizar">
                <Columns> 
                    <telerik:GridTemplateColumn HeaderText="Ver" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Sel" runat="server" Text="" AutoPostBack="true"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn  HeaderText="Dcto" UniqueName="Documento" DataField="DOCUMENTO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7.5pt" Width="50px"/>
                        <ItemStyle Width="50px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Numero" UniqueName="Numero_cpb" DataField="NUMERO_CPB">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7.5pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Fecha" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("FECH_FAC", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="7.5pt" HorizontalAlign="Center" Width="100px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn HeaderText="File" UniqueName="Numfile" DataField="NUMFILE">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7.5pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Factura" UniqueName="Numero_fac" DataField="NUMERO_FAC">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="7.5pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="Cred" UniqueName="TPO_PAGO" DataField="TPO_PAGO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt" Width="40px"/>
                        <ItemStyle Width="40px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Tercero" UniqueName="Tercero" DataField="TERCERO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt" Width="80px"/>
                        <ItemStyle Width="80px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Proveedor" UniqueName="ter_razons" DataField="TER_RAZONS">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt" Width="220px"/>
                        <ItemStyle Width="220px" Font-Size="7.5pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Aprobar" UniqueName="APROBADO" DataField="APROBADO" ItemStyle-Font-Size="7.5pt">
                        <ItemTemplate>
                            <telerik:RadComboBox ID="Aprobado" runat="server" Text='<%#Eval("APROBADO")%>' Width="100px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" Font-Size="7.5pt" >
                                <Items>
                                    <telerik:RadComboBoxItem runat="server" Text="SIN APROBAR" Value="N" Font-Names="verdana" Font-Size="7.5pt" Width="100px" />
                                    <telerik:RadComboBoxItem runat="server" Text="APROBADO" Value="S" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="RECHAZADO" Value="R" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="PARA DEVOLVER" Value="D" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="RECOBRAR" Value="C" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                </Items>
                            </telerik:RadComboBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="Aprobado" runat="server" Text='<%# Bind("APROBADO")%>' Width="100px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" >
                                <Items>
                                    <telerik:RadComboBoxItem runat="server" Text="SIN APROBAR" Value="N" Font-Names="verdana" Font-Size="7.5pt" Width="100px" />
                                    <telerik:RadComboBoxItem runat="server" Text="APROBADO" Value="S" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="RECHAZADO" Value="R" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="PARA DEVOLVER" Value="D" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                    <telerik:RadComboBoxItem runat="server" Text="RECOBRAR" Value="C" Font-Names="verdana" Font-Size="7.5pt" Width="100px"/>
                                </Items>
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="7.5pt" Width="100px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Comentario" UniqueName="OBSERVACIO">
                        <ItemTemplate>
                            <telerik:RadTextBox id="Observacion" runat="server" Text='<%# Bind("OBSERVACIO")%>' Font-Names="verdana" Font-Size="7.5pt" Width="250px"></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:textbox id="EdMensaje" runat="server" Text='<%# Bind("OBSERVACIO")%>'  Font-Names="verdana" Font-Size="7.5pt" Width="250px"></asp:textbox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="250px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="7.5pt" Width="250px" />
                    </telerik:GridTemplateColumn>
                </Columns>
            <EditFormSettings>
            <EditColumn UniqueName="EditCommandColumn1" FilterControlAltText="Filter EditCommandColumn1 column"></EditColumn>
            </EditFormSettings>
            </MasterTableView>
        </telerik:RadGrid>

    </div>
    <div>
        <asp:Panel ID="panel3"  runat="server" Width="100%" Height="15px"></asp:Panel>
    </div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" >
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView >
             <Columns>  
                <telerik:GridBoundColumn  HeaderText="Dcto" UniqueName="Documento" DataField="DOCUMENTO">
                    <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7.5pt" />
                    <ItemStyle Width="50px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn  HeaderText="Numero" UniqueName="Numero_cpb" DataField="NUMERO_CPB">
                    <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7.5pt"/>
                    <ItemStyle Width="80px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn HeaderText="CIT" UniqueName="CIT" DataField="CIT">
                    <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt" Width="60px"/>
                    <ItemStyle Width="60px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn HeaderText="Item" UniqueName="Descripcion" DataField="DESCRIPCION">
                    <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="7.5pt"/>
                    <ItemStyle Width="200px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn  HeaderText="Linea" UniqueName="Linea" DataField="LINEA">
                    <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt"/>
                    <ItemStyle Width="80px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn  HeaderText="File" UniqueName="FILE_NUM" DataField="FILE_NUM">
                    <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7.5pt"/>
                    <ItemStyle Width="80px" Font-Size="7.5pt"/>
                </telerik:GridBoundColumn>
                <telerik:GridTemplateColumn HeaderText="Valor COP" >
                    <ItemTemplate>
                        <asp:Label runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                    <ItemStyle Font-Names="verdana" Font-Size="7.5pt" HorizontalAlign="Right" Width="150px" />
                </telerik:GridTemplateColumn>
            </Columns>
            </MasterTableView>

        </telerik:RadGrid>
    </div>
</asp:Content>
