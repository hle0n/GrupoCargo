<%@ Page  Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmElaboraCheque.aspx.cs" Inherits="GrupoCargo.ModBancos.frmElaboraCheque" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <asp:HiddenField ID="laEmpresa" runat="server" Value="" />
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <!-- Bootstrap Bundle JS con Popper -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <!-- DataTables CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.6/css/jquery.dataTables.min.css">

    <!-- jQuery (ya lo usas) -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- DataTables JS -->
    <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>



    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Elaboracion de cheques" CodigosGen="" FechaProceso="FECHA_CREA;DOCUMENTO" />
    </div>
    <div class="row">
        <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Horizontal"  Width="250px">
            <asp:ListItem Selected="True"  Value="1">Transferencia</asp:ListItem>
            <asp:ListItem Value="2">Cheque</asp:ListItem>
        </asp:RadioButtonList>
    </div>
    <div class="row">
            <div class="col-md-4">
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="100px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" Width="250px" TabIndex="3"></telerik:RadDatePicker>
                </asp:TableCell>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboDOCUMENTO_SelectedIndexChanged" Font-Size ="8pt">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtNUMERO_CPB" MaxLength="8" runat="server" Width="250px" ReadOnly="true" Font-Size ="8pt">
                </telerik:RadTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label3" Text="Tercero:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadComboBox ID="XcboTERCERO" runat="server" AppendDataBoundItems="true" Width="250px" AutoPostBack="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size ="8pt" >
                </telerik:RadComboBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label5" Text="Banco:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadComboBox ID="cboBCO_CODIGO" runat="server" AppendDataBoundItems="true" Width="250px" DataTextField="TAB_BCOS:BCO_CODIGO" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." 
                    OnItemsRequested="cboBCO_CODIGO_ItemsRequested" CssClass="js_BancoCod" AutoPostBack="true" Font-Size ="8pt">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label4" Text="Concepto:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadComboBox ID="cboMGE_CONCPB" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size ="8pt" >
                </telerik:RadComboBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label7" Text="Valor:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadNumericTextBox ID="XRtxnVALOR" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt" Value="0">
                </telerik:RadNumericTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label8" Text="Debitos:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadNumericTextBox ID="XRtxnDEBITO" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt">
                </telerik:RadNumericTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label9" Text="Creditos:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadNumericTextBox ID="XRtxnCREDITO" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt">
                </telerik:RadNumericTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label12" Text="Cta Banco :" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadTextBox ID="XRtxtCTABANCO__COD_CUENTA" runat="server" Width="250px" Font-Size ="8pt" CssClass="js_BancoCTA">
                </telerik:RadTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label6" Text="No. Cheque :" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadTextBox ID="RtxtCHEQUE" runat="server" Width="250px" Font-Size ="8pt" CssClass="js_BancoCST">
                </telerik:RadTextBox>
            </div>
            <div class="col-md-4">
                <asp:Label ID="Label11" Text="Diferencia:" runat="server" Width="100px" Font-Size ="8pt">
                </asp:Label>
                <telerik:RadNumericTextBox ID="XRtDiferencia" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt" >
                </telerik:RadNumericTextBox>
            </div>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label13" Text="" runat="server" Width="100px" Font-Size="8pt">
            </asp:Label>
            <telerik:RadButton ID="RdbCXC" runat="server" Text="Consultar obligaciones" Width="250px" OnClick="RdbCXC_Click" Font-Size="8pt"></telerik:RadButton><br />
        </div>
            <asp:Label ID="Label15" Text="" runat="server" Width="100px" Font-Size="8pt">
        </asp:Label>
        <div class="col-md-4">
             <button type="button" class="btn btn-outline-primary btn-sm" id="btnVerificarFac">Verificar estado facturas proveedores</button><br />
        </div>

    <div>
        <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>

        <telerik:RadWindowManager runat="server" VisibleStatusbar="False" PreserveClientState="false" Modal="True" >
            <Windows>
                <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RadWdCXC" Opacity="100" Width="700" Height="600" ShowOnTopWhenMaximized="false">
                    <ContentTemplate>
                        <div class="contButton">
                            <Table runat="server">
                                <tr>
                                    <td>
                                        <asp:Label ID="Label17" runat="server" Text="OBLIGACIONES POR PAGAR" BackColor="#dadac9"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <telerik:RadGrid ID="RdQueryCXP" runat="server" AllowSorting="True" ShowFooter="True" AutoGenerateColumns ="false">
                                            <MasterTableView EditMode="InPlace" TableLayout="Auto" Font-Size="8pt">
                                                <Columns>
                                                    <telerik:GridTemplateColumn HeaderText="Sel">
                                                        <ItemTemplate>
                                                            <telerik:RadCheckBox ID="SEL" Text="" UniqueName="SEL" runat="server" AutoPostBack ="false" ></telerik:RadCheckBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="30px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="DCTO">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="DCTO" runat="server" Text='<%# Bind("DOCUMENTO")%>' UniqueName="DOCUMENTO" DataField="DOCUMENTO" Width="50px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="OBLIGACION">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="OBLIGACION" runat="server" Text='<%# Bind("NUMERO_OBL")%>' UniqueName="NUMERO_OBL" DataField="NUMERO_OBL" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="FECHA">
                                                        <ItemTemplate>
                                                            <telerik:RadDatePicker ID="FECHA" runat="server" SelectedDate='<%# Bind("FECHA_OBL")%>' UniqueName="FECHA_OBL" DataField="FECHA_OBL" Width="110px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy"></telerik:RadDatePicker>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="110px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="110px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="LINEA">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="LNA" runat="server" Text='<%# Bind("LNA")%>' UniqueName="LNA" DataField="LNA" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="TERCERO">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="TERCERO" runat="server" Text='<%# Bind("TERCERO")%>' UniqueName="TERCERO" DataField="TERCERO" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="FILE">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="FILE" runat="server" Text='<%# Bind("FILE_NUM")%>' UniqueName="FILE_NUM" DataField="FILE_NUM" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="VALOR">
                                                        <ItemTemplate>
                                                            <telerik:RadNumericTextBox ID="VALOR" runat="server" Text='<%# Bind("VALOR")%>' UniqueName="VALOR" DataField="VALOR" NumberFormat-DecimalSeparator="," Width="100px" Font-Size="8pt"></telerik:RadNumericTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="CUENTA">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="COD_CUENTA" runat="server" Text='<%# Bind("COD_CUENTA")%>' UniqueName="COD_CUENTA" DataField="COD_CUENTA" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="C.Costo">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="CEN_COSTO" runat="server" Text='<%# Bind("CEN_COSTO")%>' UniqueName="CEN_COSTO" DataField="CEN_COSTO" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="S.Costo">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="SUB_COSTO" runat="server" Text='<%# Bind("SUB_COSTO")%>' UniqueName="SUB_COSTO" DataField="SUB_COSTO" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="CIT">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="CIT" runat="server" Text='<%# Bind("CIT")%>' UniqueName="CIT" DataField="CIT" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="Ciudad">
                                                        <ItemTemplate>
                                                            <telerik:RadTextBox ID="CIUDAD" runat="server" Text='<%# Bind("CIUDAD")%>' UniqueName="CIUDAD" DataField="CIUDAD" Width="70px" Font-Size="8pt"></telerik:RadTextBox>
                                                        </ItemTemplate>
                                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                        <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="8pt" />
                                                    </telerik:GridTemplateColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                            </Table>
                        </div>
                        <asp:Button ID="btnSalir" Text="Salir" runat="server" OnClick="btnSalir_Click"/>
                    </ContentTemplate>
                </telerik:RadWindow>
             </Windows>
        </telerik:RadWindowManager>
    </div>



    <div>
        <asp:Panel runat="server" Height="20px"></asp:Panel>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" Skin="Bootstrap" OnNeedDataSource="RdDetalle_NeedDataSource" OnUpdateCommand="RdDetalle_UpdateCommand" 
            OnInsertCommand="RdDetalle_InsertCommand" OnPreRender="RdDetalle_PreRender" OnItemCommand="RdDetalle_ItemCommand" PagerStyle-Visible="True">
            <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="Top" AllowAutomaticDeletes="False" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="true" CommandItemSettings-ShowRefreshButton="False" DataKeyNames="COD_CUENTA,NUM_ITEM" >
                <Columns> 
                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" Text="Eliminar" UniqueName="DeleteColumn" Resizable="false" ConfirmText="¿Eliminar registro de la tabla?">
                        <HeaderStyle Width="30px" Font-Size="8pt"></HeaderStyle>
                        <ItemStyle Width="30px" Font-Size="8pt" />
                    </telerik:GridButtonColumn>
                    <telerik:GridTemplateColumn UniqueName="COD_CUENTA" DataField="COD_CUENTA" HeaderText="Cuenta" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtCuenta" Text='<%# Eval("COD_CUENTA")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboCuenta" CssClass="js_cboCuenta" DropDownWidth="300px" Width="130px" Font-Size="8pt" EmptyMessage="Seleccione..." OnItemsRequested="cboCuenta_ItemsRequested"
                                 EnableLoadOnDemand="true" AppendDataBoundItems="true">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="110px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="110px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="MDE_CONCEP" DataField="MDE_CONCEP" HeaderText="Concepto" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtConcepto" Text='<%# Eval("MDE_CONCEP")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtConceptoG" CssClass="js_txtConceptoG" Width="90%" Enabled="true" Font-Size="8pt" Text='<%# Eval("MDE_CONCEP")%>' CausesValidation="false" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="250px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="300px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="TERCERO" DataField="TERCERO" HeaderText="Tercero" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtTercero" Text='<%# Eval("TERCERO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbotercero_dt" CssClass="js_cbotercero_dt" DropDownWidth="300px" Width="90%" Font-Size="8pt" CausesValidation="false" OnItemsRequested="cbotercero_dt_ItemsRequested" 
                                EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Seleccione..." AppendDataBoundItems="true" OnInit="cbotercero_dt_Init">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="120px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="120px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="LNA" DataField="LNA" HeaderText="Linea" HeaderStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtlna" Text='<%# Eval("LNA")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbolinea" DropDownWidth="300px" Width="60px" CausesValidation="false" EmptyMessage="Seleccione..." Font-Size="8pt" EnableLoadOnDemand="true" AutoPostBack="true" OnItemsRequested="cbolinea_ItemsRequested" >
                            </telerik:RadComboBox>
<%--                            <asp:RequiredFieldValidator ID="rfvlinea" runat="server" ErrorMessage="* Obligatorio"
                                ControlToValidate="cbolinea">
                            </asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CIUDAD" DataField="CIUDAD" HeaderText="Ciudad" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtciudad" Text='<%# Eval("CIUDAD")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbociudades" DropDownWidth="250px" Width="80px" Font-Size="8pt"
                                CausesValidation="false" OnItemsRequested="cbociudades_ItemsRequested" 
                                EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Seleccione...">
                            </telerik:RadComboBox>
<%--                            <asp:RequiredFieldValidator ID="rfvciudades" runat="server" ErrorMessage="* Obligatorio" Enabled="false"
                                ControlToValidate="cbociudades">
                            </asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="80px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CEN_COSTO" DataField="CEN_COSTO" HeaderText="CC" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtcosto" Text='<%# Eval("CEN_COSTO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbocosto" DropDownWidth="300px" Width="60px" EnableLoadOnDemand="true" Font-Size="8pt"
                                CausesValidation="false" EmptyMessage="Seleccione..." OnItemsRequested="cbocosto_ItemsRequested">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="SUB_COSTO" DataField="SUB_COSTO" HeaderText="S.Costo" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtsubcosto" Text='<%# Eval("SUB_COSTO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cbosubcosto" DropDownWidth="300px" Width="60px" EnableLoadOnDemand="true" Font-Size="8pt"
                                CausesValidation="false" EmptyMessage="Seleccione..." OnItemsRequested="cbosubcosto_ItemsRequested">
                            </telerik:RadComboBox>
<%--                            <asp:RequiredFieldValidator ID="rfvSubcosto" runat="server" ErrorMessage="* Obligatorio"  ControlToValidate="cbosubcosto">
                            </asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="MDE_DOCRE1" DataField="MDE_DOCRE1" HeaderText="Ref.1" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtdocre1" Text='<%# Eval("MDE_DOCRE1")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboRef01" DropDownWidth="250px" Width="80px" EnableLoadOnDemand="true" Font-Size="8pt"
                                CausesValidation="false" Visible="true" Enabled="true" EmptyMessage="Seleccione..." OnItemsRequested="cboRef01_ItemsRequested" OnClientSelectedIndexChanged ="demo.selectedIndexChanged">
                            </telerik:RadComboBox>

                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="80px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="MDE_DOCRE2" DataField="MDE_DOCRE2" HeaderText="Ref.2" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtdocre2" Text='<%# Eval("MDE_DOCRE2")%>' Width="60px" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtRef2" Width="60px" Font-Size="8pt" Text='<%# Eval("MDE_DOCRE2")%>'></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="MDE_TMVTO" DataField="MDE_TMVTO" HeaderText="D/C" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtmvto" Text='<%# Eval("MDE_TMVTO")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboMovimiento" DropDownWidth="60px" Width="60px" Font-Size="8pt" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboMovimiento_ItemsRequested">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn DataField="MDE_VALOR" HeaderText="Valor" UniqueName="MDE_VALOR" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="txnValor" runat="server" Text='<%# Eval("MDE_VALOR")%>' Width="90%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" NumberFormat-DecimalDigits="2" RenderMode="Lightweight" Font-Size="8pt"
                                ID="txtValorG" CssClass="js_txtValorG" runat="server" Width="110px" Type="Number" DataFormatString="{0:C}" Text='<%# Eval("MDE_VALOR")%>'
                                NumberFormat-AllowRounding="false" Value="0" NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                <EnabledStyle HorizontalAlign="Right" />
                                <NumberFormat GroupSeparator="." DecimalDigits="2" AllowRounding="true" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="true" />
                            </telerik:RadNumericTextBox>
<%--                            <asp:RequiredFieldValidator ID="rfvValor" runat="server" ErrorMessage="* Obligatorio"
                                ControlToValidate="txtValorG">
                            </asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="110px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="110px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="FILE_NUM" DataField="FILE_NUM" HeaderText="File" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtfile" Text='<%# Eval("FILE_NUM")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboFile_num" DropDownWidth="100px" Width="80px" EmptyMessage="Seleccione..." Font-Size="8pt"
                                OnItemsRequested="cboFile_num_ItemsRequested" EnableLoadOnDemand="true" >
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="80px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="CIT" DataField="CIT" HeaderText="CIT" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtcit" Text='<%# Eval("CIT")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboitem" DropDownWidth="250px" Width="70px" CausesValidation="false" EmptyMessage="Seleccione..." Font-Size="8pt" 
                                OnItemsRequested="cboitem_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true" >
                            </telerik:RadComboBox>
<%--                            <asp:RequiredFieldValidator ID="rfvitem" runat="server" ErrorMessage="* Obligatorio" Enabled="false"
                                ControlToValidate="cboitem">
                            </asp:RequiredFieldValidator>--%>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="70px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn UniqueName="COD_PRE" DataField="COD_PRE" HeaderText="Cod.Ppto" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadTextBox runat="server" ID="txtcodpres" Text='<%# Eval("COD_PRE")%>' Width="90%" Font-Size="8pt">
                            </telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox runat="server" ID="cboPresupuesto" DropDownWidth="250px" Width="80px" Font-Size="8pt" 
                                CausesValidation="false" OnItemsRequested="cboPresupuesto_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true"
                                EmptyMessage="Seleccione...">
                            </telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="80px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn DataField="NUM_ITEM" HeaderText="Valor" UniqueName="NUM_ITEM" ItemStyle-HorizontalAlign="Right" Visible ="false" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="txnitem" runat="server" Text='<%# Eval("NUM_ITEM")%>' Width="90%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox MinValue="0" Font-Size="8pt" ID="txtnumitem" runat="server" Width="30px" Text='<%# Eval("NUM_ITEM")%>' Value="0">
                                <EnabledStyle HorizontalAlign="Right" />
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle Font-Size="8pt" Width="110px"></HeaderStyle>
                        <ItemStyle Font-Size="8pt" Width="110px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar"
                        HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" />
                    </telerik:GridEditCommandColumn>
                 </Columns>
            </MasterTableView>
        </telerik:RadGrid>
        <div>
            <asp:Button ID="btnGrabar" runat="server" Text="Grabar / Actualizar" BackColor="#00869E" Width="200pt" Height="28pt" ForeColor="White" OnClick="btnGrabar_Click" />
            <telerik:RadImageButton ID="RdPrinter" runat="server" Image-Url="~/Images/prinreport.png" Height="28pt" Width="28pt" Image-Sizing="Stretch" OnClick="RdPrinter_Click" ></telerik:RadImageButton>
         </div>
    </div> 

    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false"  EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" Width="1350px" Height="600px">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>

    <!-- Modal -->
<!-- Modal -->
<div class="modal fade" id="modalTablaONP" tabindex="-1" aria-labelledby="modalTablaONPLabel" aria-hidden="true">
  <div class="modal-dialog modal-xl">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title" id="modalTablaONPLabel">Resultado de búsqueda</h5>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
      </div>
      <div class="modal-body">
        <!-- Input y botón dentro del modal -->
        <div class="container" id="containerInputVje">
          <div class="row mb-3">
            <div class="col-md-2">
              <input type="text" class="form-control" id="inputFac" placeholder="N° Obligación" />
            </div>
            <div class="col-md-2">
              <button type="button" class="btn btn-primary" id="btnConsultarFac">Consultar</button>
            </div>
          </div>
          <label for="x"> </label>
        </div>

        <!-- Tabla -->
        <table id="TablaONP" class="display" style="width:100%">
          <thead>
            <tr>
              <th>FACTURA</th>
              <th>TERCERO</th>
              <th>OBLIGACIÓN</th>
              <th>ORDEN DE NO PAGO</th>
              <th>OPERATIVO</th>
              <th>COMENTARIO</th>
              <th></th>
            </tr>
          </thead>
        </table>
      </div>
    </div>
  </div>
</div>


    <script type="text/javascript">
        function pageLoad() {
        }
        (function () {
            var demo = window.demo = {};
            demo.selectedIndexChanged = function (sender, args) {

                var campovalor = $('#<%= this.RdDetalle.ClientID %>').find('input:text[id$="txtValorG"]');
                var valDrop = sender._text;
                var wvalor = valDrop.split("-");
                var elvalor = wvalor[1].trim();
                elvalor = elvalor.trim();
                $(".js_txtValorG").val(parseFloat(elvalor));
            };

        })();


        $(".js_cboCuenta").change(function () {
            changeAccount();

        });
        function changeAccount() {
            let txtConcep = $(".js_cboMGE_CONCPB");
            let wtxConcp = txtConcep.val();
            $(".js_txtConceptoG").val(wtxConcp);

        }
          
        $(".js_BancoCod").change(function () {
            changeBanco();

        });
        function changeBanco() {
            let cadena = $(".js_BancoCod").val();
            var wcad = cadena.split("*");
            let val1 = wcad[1].trim();
            var val2 = wcad[2].trim();
            $(".js_BancoCTA").val(val1);
            $(".js_BancoCST").val(val2);

        }

    </script>

   <script type="text/javascript">
            function openRadWindow() {
                var radwindow = $find('<%=RadWdCXC.ClientID %>');
                radwindow.show();
            }
            function closeWin() {
                var Wradwindow = $find('<%=RadWdCXC.ClientID %>');
                var btnsalir = $find('<%=btnSalir.ClientID %>');
                btnsalir.click();
                Wradwindow.close();
            }
   </script>


    <script>
        const lang = {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "No hay contenido disponible para este usuario.",
            "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
            "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Filtrar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            },
            "buttons": {
                "copy": "Copiar",
                "colvis": "Visibilidad"
            }
        };

        $(document).ready(function () {
            $('#btnVerificarFac').on('click', function () {
                var modal = new bootstrap.Modal(document.getElementById('modalTablaONP'));
                modal.show();
                $('#inputFac').val('');
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;
                llenarTablaCosto('',wempresa)
            });

            $('#btnConsultarFac').on('click', function () {
                var wOBLIGACION = $('#inputFac').val().trim();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;
                llenarTablaCosto(wOBLIGACION, wempresa);
            });
        });



        function llenarTablaCosto(wOBLIGACION, laempresa) {

            var wempresa = $get("<%=laEmpresa.ClientID%>").value;
            $.ajax({
                url: '/api/ConsultaDatosAPI/TraerONPVisual',
                type: 'POST',
                //beforeSend: sf.setModuleHeaders,
                contentType: 'application/json',
                data: JSON.stringify({ OBLIGACION_VISUAL: wOBLIGACION, empresa: laempresa }),
                contentType: 'application/json',
                success: function (data) {

                    if (data.error) {
                        console.error(data.message);
                        return;
                    }

                    if ($.fn.DataTable.isDataTable('#TablaONP')) {
                        $('#TablaONP').DataTable().clear().destroy();
                    }
                    $('#TablaONP').DataTable({
                        /*dom: 'Blfrtip',*/
                        data: data,
                        responsive: true,
                        destroy: true,
                        columns: [
                            {
                                title: "FACTURA",
                                data: 'FACTURA',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "TERCERO",
                                data: 'PROVEEDOR',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "OBLIGACIÓN",
                                data: 'OBLIGACION',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "ORDEN NO PAGO",
                                data: 'ORDEN_PAGO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "OPERATIVO",
                                data: 'OPERATIVO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "COMENTARIO",
                                data: 'COMENTARIO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                        ],
                        language: lang
                    });


                },

                error: function (xhr, status, error) {
                    console.error("Error en la solicitud:", error);
                }
            });
        };
    </script>


</asp:Content>
