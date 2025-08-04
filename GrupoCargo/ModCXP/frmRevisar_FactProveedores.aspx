<%@ Page  Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmRevisar_FactProveedores.aspx.cs" Inherits="GrupoCargo.ModCXP.frmRevisar_FactProveedores" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Revisar facturas de Proveedores" CodigosGen="" />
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
        <table>
        <tr>
            <td>
                <asp:Label ID="Label5" Text="Linea:" runat="server" Width="50px" >
                </asp:Label>
            </td>
            <td>
                <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" Width="300px" EnableLoadOnDemand="true"  mptyMessage="Seleccione..." OnItemsRequested="cboLinea_ItemsRequested" >
                </telerik:RadComboBox>
            </td>
            <td>
                <asp:Label ID="Label2" Text="Ciudad:" runat="server" Width="60px" >
                </asp:Label>
            </td>
            <td>
                <telerik:RadComboBox ID="cboCiudad" runat="server" AppendDataBoundItems="true" Width="300px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." AutoPostBack="true" OnItemsRequested="cboGeneral_ItemsRequested" >
                </telerik:RadComboBox>
            </td>
            <td>
                <asp:Label ID="Label3" Text="Doble pago:" runat="server" Width="100px" >
                </asp:Label>
            </td>
            <td>
                <telerik:RadCheckBox ID="ChkDoblepago" runat="server" Width="80px"  >
                </telerik:RadCheckBox>
            </td>
            <td>
                <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="120px" Font-Size="9pt">
                </asp:Label>
            </td>
            <td>
                <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" TabIndex="14"></telerik:RadDatePicker>
            </td>
            <td>
                <asp:Label ID="Label1" Text="" runat="server" Width="10px" Font-Size="9pt">
                </asp:Label>
            </td>
            <td>
            <asp:Button ID="btnConsulta" runat="server" Text="Consultar Causaciones"  Width="220px" Font-Size="9pt" Font-Names="verdana"  BackColor="#00869E" ForeColor="White" OnClick="btnConsulta_Click" />
            </td>
        </tr>
        </table>
    </div>
    <div style="height:10px">
    </div>

<%--    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
                <AjaxSettings>
                    <telerik:AjaxSetting AjaxControlID="DivGrillas">
                        <UpdatedControls>
                            <telerik:AjaxUpdatedControl ControlID="DivGrillas" LoadingPanelID="RadAjaxLoadingPanel1" />
                        </UpdatedControls>
                    </telerik:AjaxSetting>
                </AjaxSettings>
            </telerik:RadAjaxManager>

     <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" />
     <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel2" runat="server" />--%>

    <div id="DivGrillas" runat="server">
        <telerik:RadGrid ID="FiltroRevisar" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnBatchEditCommand="FiltroRevisar_BatchEditCommand" Height="400px" OnNeedDataSource="FiltroRevisar_NeedDataSource" ShowHeader="true">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView EditMode="Batch" CommandItemDisplay="Top" DataKeyNames="NUMERO_OBL" AllowAutomaticDeletes="False" AllowAutomaticInserts="False" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowRefreshButton="false" CommandItemSettings-SaveChangesText="Grabar / Actualizar">
                <Columns> 
                    <telerik:GridTemplateColumn HeaderText="Ver" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Sel" runat="server" Text="" AutoPostBack="true" OnCheckedChanged="Sel_CheckedChanged"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px"/>
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn HeaderText="Proveedor" UniqueName="ter_razons" DataField="PROVEEDOR" AllowSorting="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="300px"/>
                        <ItemStyle Width="300px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Regimen" UniqueName="REGIMEN" DataField="REGIMEN">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="7pt" Width="150px"/>
                        <ItemStyle Width="150px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="T.Contrib" UniqueName="TIPOCONTRBY" DataField="TIPOCONTRBY">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="7pt" Width="150px"/>
                        <ItemStyle Width="150px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="C.CIIU" UniqueName="COD_CIIU" DataField="COD_CIIU">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="60px"/>
                        <ItemStyle Width="60px" Font-Size="7pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn  HeaderText="Dcto" UniqueName="DOCUMENTO" DataField="DOCUMENTO" AllowSorting="true">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="Documento" Text='<%# Eval("DOCUMENTO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="50px"/>
                        <ItemStyle Width="50px" Font-Size="8pt"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn  HeaderText="Numero" UniqueName="NUMERO_CPB" DataField="NUMERO_CPB" AllowSorting="true">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="Numerocpb" Text='<%# Eval("NUMERO_CPB")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="8pt"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn  HeaderText="Obligacion" UniqueName="NUMERO_OBL" DataField="NUMERO_OBL" AllowSorting="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Left"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Fecha" AllowSorting="true" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("FECHA_OBL", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="100px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridNumericColumn HeaderText="VALOR OBL." UniqueName="TOT_CREDIT" DataField="TOT_CREDIT" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="90px" HorizontalAlign="Right"/>
                        <ItemStyle Width="90px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn  HeaderText="Dscto" UniqueName="DCTO" DataField="DCTO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E" ForeColor="White"  Font-Size="8pt" Width="50px" HorizontalAlign="Right"/>
                        <ItemStyle Width="50px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn HeaderText="SALDO" UniqueName="SALDO" DataField="SALDO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="90px" HorizontalAlign="Right"/>
                        <ItemStyle Width="90px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn HeaderText="Abono" UniqueName="TOT_DEBITO" DataField="TOT_DEBITO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" Visible="true">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="90px" HorizontalAlign="Right"/>
                        <ItemStyle Width="90px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
<%--                    <telerik:GridBoundColumn  HeaderText="Observacion" UniqueName="OBSERVACION" DataField="OBSERVACION" Visible="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="200px"/>
                        <ItemStyle Width="200px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>--%>
<%--                    <telerik:GridTemplateColumn HeaderText="Revisado" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Review" runat="server" Text="" UniqueName="Revisado"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White"/>
                    </telerik:GridTemplateColumn>--%>
                    <telerik:GridBoundColumn  HeaderText="Tercero" UniqueName="TERCERO" DataField="TERCERO" Visible="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px"/>
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="ActEco" UniqueName="ACT_ECO" DataField="ACT_ECO" Visible="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px"/>
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridNumericColumn HeaderText="Tasa" UniqueName="TASA" DataField="TASA" DataType="System.Decimal" DataFormatString="{0:###,##0.00}">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="5px" HorizontalAlign="Right"/>
                        <ItemStyle Width="5px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>

        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True"  OnUpdateCommand="RdDetalle_UpdateCommand" OnNeedDataSource="RdDetalle_NeedDataSource" >
            <MasterTableView EditMode="InPlace" TableLayout="Fixed" EditFormSettings-EditColumn-ItemStyle-Font-Size="8pt" EditFormSettings-EditColumn-ItemStyle-BackColor="#ddc8a2" ShowFooter="true">
                <Columns> 
                    <telerik:GridTemplateColumn  HeaderText="Cuenta Nom." UniqueName="CUENTA_NOM" DataField="CUENTA_NOM" >
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtCuenta" Text='<%# Eval("CUENTA_NOM")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="200px"/>
                        <ItemStyle Width="200px" Font-Size="8pt"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="COD_CUENTA" DataField="COD_CUENTA" HeaderText="Cta Contable" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="cod_cuenta" Text='<%# Eval("COD_CUENTA")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="90px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="90px" HorizontalAlign="Left"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="LNA" DataField="LNA" HeaderText="LNA" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="lna" Text='<%# Eval("LNA")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px" HorizontalAlign="Left"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CIT" DataField="CIT" HeaderText="CIT" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="cit" Text='<%# Eval("CIT")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="40px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="40px" HorizontalAlign="Left"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="BASE" DataField="BASE" HeaderText="Base" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox runat="server" ID="rnBase" Text='<%# Eval("BASE")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneBase" runat="server" Width="90%" Text='<%# Eval("BASE")%>' Value="0" ReadOnly="true" DataFormatString="{0:###,##0.00}">
                                <EnabledStyle HorizontalAlign="Right"/>
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="110px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="110px" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CSERVICIO" DataField="CSERVICIO" HeaderText="Ciudad" HeaderStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#ddc8a2">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtciudad" Text='<%# Eval("CSERVICIO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbociudades" DropDownWidth="120px" Width="80px" Font-Size="8pt"
                                CausesValidation="false" OnItemsRequested="cbociudades_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cbociudades_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridNumericColumn HeaderText="%IVA" UniqueName="PORC_IVA" DataField="PORC_IVA" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" >
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="40px" HorizontalAlign="Right"/>
                        <ItemStyle Width="40px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridTemplateColumn HeaderText="Iva" UniqueName="VALOR_IVA" DataField="VALOR_IVA" DataType="System.Decimal" Aggregate="Sum" FooterText="T.IVA: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                                <telerik:RadNumericTextBox runat="server" ID="rnValoriva" Text='<%# Eval("VALOR_IVA")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneValoriva" runat="server" Width="90px" Text='<%# Eval("VALOR_IVA")%>' Value="0">
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="90px" HorizontalAlign="Right"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Reteiva" UniqueName="VALOR_RTEIVA" DataField="VALOR_RTEIVA" DataType="System.Decimal" Aggregate="Sum" FooterText="T.RTIVA: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                                <telerik:RadNumericTextBox runat="server" ID="rnVlrtiva" Text='<%# Eval("VALOR_RTEIVA")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneVlrtiva" runat="server" Width="90px" Text='<%# Eval("VALOR_RTEIVA")%>' Value="0">
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="70px" HorizontalAlign="Right"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridNumericColumn HeaderText="%RFTE" UniqueName="PORC_RETFTE" DataField="PORC_RETFTE" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" >
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="40px" HorizontalAlign="Right"/>
                        <ItemStyle Width="40px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridTemplateColumn HeaderText="Rte Fuente" UniqueName="VALOR_RTEFTE" DataField="VALOR_RTEFTE" DataType="System.Decimal" Aggregate="Sum" FooterText="T.RTFTE: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                                <telerik:RadNumericTextBox runat="server" ID="rnVlRteFte" Text='<%# Eval("VALOR_RTEFTE")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneVlRteFte" runat="server" Width="120px" Text='<%# Eval("VALOR_RTEFTE")%>' Value="0">
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="100px" HorizontalAlign="Right"/>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="PORC_ICA" DataField="PORC_ICA" HeaderText="%ICA" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                                <telerik:RadTextBox runat="server" ID="rnPorcica" Text='<%# Eval("PORC_ICA")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right">
                                </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rnePorcica" runat="server" Width="40px" Text='<%# Eval("PORC_ICA")%>' Value="0">
                                    <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="VALOR_ICA" DataField="VALOR_ICA" HeaderText="Ica" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" FooterText="T.ICA: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                                <telerik:RadNumericTextBox runat="server" ID="rneValorica" Text='<%# Eval("VALOR_ICA")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneValorica" runat="server" Width="90px" Text='<%# Eval("VALOR_ICA")%>' Value="0">
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="90px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="90px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="VALORTOTAL" DataField="VALORTOTAL" HeaderText="Subtotal" HeaderStyle-HorizontalAlign="Center" Aggregate="Sum" FooterText="Total: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox runat="server" ID="rnSubtotal" Text='<%# Eval("VALORTOTAL")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneSubTotal" runat="server" Width="120px" Text='<%# Eval("VALORTOTAL")%>' Value="0" DataFormatString="{0:###,##0.00}" >
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="110px" BackColor="#00869E" ForeColor="White"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="110px" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridNumericColumn HeaderText="Abono" UniqueName="VALORDSCTO" DataField="VALORDSCTO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" ReadOnly ="true">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="70px" HorizontalAlign="Right"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn HeaderText="CREE" UniqueName="VALOR_CREE" DataField="VALOR_CREE" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" ReadOnly ="true">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="70px" HorizontalAlign="Right"/>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>
                    <telerik:GridTemplateColumn HeaderText="Valor USD" UniqueName="VALOR_USD" DataField="VALOR_USD" DataType="System.Decimal" Aggregate="Sum" FooterText="T.USD: " FooterAggregateFormatString="{0:###,##0.00}">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox runat="server" ID="rnValusd" Text='<%# Eval("VALOR_USD")%>' Width="90%" Font-Size="8pt" HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="rneValusd" runat="server" Width="90px" Text='<%# Eval("VALOR_USD")%>' Value="0" DataFormatString="{0:###,##0.00}" >
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="90px" HorizontalAlign="Right"/>
                        <ItemStyle Width="90px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn  HeaderText="" UniqueName="CIT" DataField="CIT">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="" UniqueName="REGIMEN" DataField="REGIMEN">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn  HeaderText="" UniqueName="ACT_ECO" DataField="ACT_ECO">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn  HeaderText="" UniqueName="DOCUMENTO" DataField="DOCUMENTO">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="IDocumento" Text='<%# Eval("DOCUMENTO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn  HeaderText="" UniqueName="NUMERO_CPB" DataField="NUMERO_CPB">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="Inumero_cpb" Text='<%# Eval("NUMERO_CPB")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="" UniqueName="NUM_ITEM" DataField="NUM_ITEM">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox runat="server" ID="rnNitem" Text='<%# Eval("NUM_ITEM")%>' Width="90%" Font-Size="8pt" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="5px" HorizontalAlign="Right"/>
                        <ItemStyle Width="5px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
<%--                    <telerik:GridNumericColumn HeaderText="Descuento" UniqueName="VALORDSCTO" DataField="VALORDSCTO" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" ReadOnly ="true">
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="5px" HorizontalAlign="Right"/>
                        <ItemStyle Width="5px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridNumericColumn>--%>
                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar" HeaderStyle-BackColor="#00869E" 
                        HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" Font-Size="8pt" />
                    </telerik:GridEditCommandColumn>
                </Columns>
                <FooterStyle BackColor="#FFFFCC" ForeColor="Black" Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" />
            </MasterTableView>
        </telerik:RadGrid>
        <table>
            <tr>
                <td>
                    <telerik:RadLabel ID="RadLabel6" Text="Ciudad" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadComboBox runat="server" ID="cbo_Ciudad" DropDownWidth="120px" Width="80px" Font-Size="8pt"
                                CausesValidation="false"  OnItemsRequested="cboGeneral_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cbo_Ciudad_SelectedIndexChanged" AutoPostBack="true">
                    </telerik:RadComboBox>                    
                </td>
                <td>
                    <telerik:RadLabel ID="RadLabel1" Text="Valor obligacion" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="rnTotObligacion" runat="server" Value ="0" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" Width="150px" Font-Size="8pt" Font-Names="verdana"></telerik:RadNumericTextBox>
                </td>
                <td>
                    <telerik:RadLabel ID="RadLabel4" Text="Abonos" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="rnAbono" runat="server" Value ="0" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" Width="150px" Font-Size="8pt" Font-Names="verdana"></telerik:RadNumericTextBox>
                </td>
                <td>
                    <telerik:RadLabel ID="RadLabel2" Text="Subtotal Cargos" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="rnSubtotalDet" runat="server" Value ="0" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right"  Width="150px" Font-Size="8pt" Font-Names="verdana"></telerik:RadNumericTextBox>
                </td>
                <td>
                    <telerik:RadLabel ID="RadLabel5" Text="Total USD" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="rnDolares" runat="server" Value ="0" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right"  Width="150px" Font-Size="8pt" Font-Names="verdana"></telerik:RadNumericTextBox>
                </td>
                <td>
                    <telerik:RadLabel ID="RadLabel3" Text="Diferencia" runat="server" Font-Size="8pt" ></telerik:RadLabel>
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="rnDiferencia" runat="server" Value ="0" DataType="System.Decimal" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right"  Width="150px" Font-Size="8pt" Font-Names="verdana"></telerik:RadNumericTextBox>
                </td>
                <td>
                    <asp:Button ID="btnGrabar" runat="server" Text="Grabar Revision"  Width="220px" Font-Size="9pt" Font-Names="verdana"  BackColor="#00869E" ForeColor="White" OnClick="btnGrabar_Click"/>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
