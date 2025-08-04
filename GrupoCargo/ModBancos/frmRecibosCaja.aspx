<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.master" AutoEventWireup="true" CodeBehind="frmRecibosCaja.aspx.cs" Inherits="GrupoCargo.ModBancos.frmRecibosCaja" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Recibos de caja" CodigosGen="" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Documento:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" TabIndex="2">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Numero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO" runat="server" Width="200px" ReadOnly="true" Font-Size="8pt" TabIndex="4">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Banco:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboBANCO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="300pt" TabIndex="6">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Tercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboTERCERO_SelectedIndexChanged" Font-Size="8pt" AutoPostBack="true" DropDownWidth="300pt" TabIndex="8">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Moneda:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCURRENCY" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true" TabIndex="10">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Tasa:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true" OnSelectedIndexChanged="cboTASA_SelectedIndexChanged" TabIndex="12">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" TabIndex="14"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Valor del pago:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnValor" runat="server" Width="200px" TabIndex="16"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="SubTotal Items:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnSubtotal" runat="server" Width="200px" TabIndex="18"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Diferencia:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnDiferencia" runat="server" Width="200px" TabIndex="20"></telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="RTEFTE:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboRTEFTE" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true"  EmptyMessage="Seleccione..." AutoPostBack="true" ItemType="input" DropDownWidth="300" Font-Size="8pt" TabIndex="22">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <telerik:RadCheckBox ID="RadchkICA" runat="server" Text="Retencion ICA"  Width="100px"></telerik:RadCheckBox>
        </div>
        <div class="col-md-3">
            <telerik:RadCheckBox ID="RadchkIVA" runat="server" Text="Retencion IVA"  Width="100px"></telerik:RadCheckBox>
        </div>
    </div>
    <div>
        <telerik:RadButton ID="RadSalvarInfo" runat="server" Text="Grabar recibos de caja" OnClick="RadSalvarInfo_Click" BackColor="#006699" Width="200px"></telerik:RadButton>
    </div>
    <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>
    <div>
        <telerik:RadGrid ID="RdCartera" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="RdCartera_NeedDataSource" OnUpdateCommand="RdCartera_UpdateCommand" OnItemDataBound="RdCartera_ItemDataBound" OnPreRender="RdCartera_PreRender">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" DataKeyNames="DOCUMENTO,NUM_FAC" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="False" CommandItemSettings-ShowRefreshButton="False" CommandItemSettings-SaveChangesText="Grabar / Actualizar">
             <Columns>
                    <telerik:GridTemplateColumn HeaderText="Sel" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Sel" runat="server" Text="" AutoPostBack="false" OnCheckedChanged="Sel_CheckedChanged"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px"/>
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Dcto">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="TxtDocumento" Text='<%#Eval("DOCUMENTO")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox id="EdDocumento" runat="server" Text='<%# Bind("DOCUMENTO")%>'  Font-Names="verdana" Font-Size="8pt" Width="40px" ReadOnly="true"></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="40px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="40px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Numero">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="TxtNumfac" Text='<%#Bind("NUM_FAC")%>'></telerik:RadLabel>
                        </ItemTemplate> 
                        <EditItemTemplate>
                            <telerik:RadTextBox id="EdNumero" runat="server" Text='<%# Bind("NUM_FAC")%>'  Font-Names="verdana" Font-Size="8pt" Width="60px" ReadOnly="true"></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Fecha" >
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Eval("FECH_FAC", "{0:MMM-dd-yyyy}")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="90px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="90px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="File">
                        <ItemTemplate>
                            <%#Eval("FILE_NUM")%>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Linea">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="Linea" Text='<%#Bind("LNA")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox id="EdLinea" runat="server" Text='<%# Bind("LNA")%>'  Font-Names="verdana" Font-Size="8pt" Width="60px" ReadOnly="true"></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="40px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="40px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tasa Fct" >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="TasaFact" Text='<%# Eval("TASA_FACT", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Moneda" UniqueName="MONEDA" DataField="MONEDA">
                        <ItemTemplate>
                            <telerik:RadComboBox ID="cboMoneda" runat="server" DataValueField="MONEDA"  Width="60px" Font-Size="8pt" DropDownWidth="60pt">
                            </telerik:RadComboBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cboMonedaed" runat="server" DataValueField="MONEDA" OnInit="cboMonedaed_Init" Width="60px" EmptyMessage="Seleccione..." Font-Size="8pt" DropDownWidth="60pt">
                            </telerik:RadComboBox>                                            
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="60px" />
                        <ItemStyle HorizontalAlign="Center" Width="60px" Font-Size="8pt" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tasa ULS" >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="ValtasaULS" Text='<%# Eval("TASA_ULS", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox id="EdtasaULS" runat="server" Text='<%# Bind("TASA_ULS", "{0:N2}")%>'  Font-Names="verdana" Font-Size="8pt" Width="70px"></telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Center" Width="60px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="V.Propio" UniqueName="SALDO_PROPIO" DataField="SALDO_PROPIO" ReadOnly="true">
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="SALDO_PROPIO" Text='<%# Eval("SALDO_PROPIO", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt"  HorizontalAlign="Right" Width="60px"/>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="USD" UniqueName="USD" DataField="USD" >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="USD" Text='<%# Eval("USD", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="60px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt"  HorizontalAlign="Right" Width="60px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Valor Obl." >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="valObliga" Text='<%# Bind("VALOR", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="100px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Abono USD" UniqueName="ABONOUSD" DataField="ABONOUSD" >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="Abonousd" Text='<%# Eval("ABONOUSD", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox id="EdAbonousd" runat="server" Text='<%# Bind("ABONOUSD", "{0:N2}")%>'  Font-Names="verdana" Font-Size="8pt" Width="70px"></telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt"  HorizontalAlign="Right" Width="100px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Abono COP" UniqueName="ABONOCOP" DataField="ABONOCOP" >
                        <ItemTemplate>
                            <telerik:RadLabel runat="server" ID="Abonocop" Text='<%# Bind("ABONOCOP", "{0:N2}")%>'></telerik:RadLabel>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox id="EdAbonoCOP" runat="server" Text='<%# Bind("ABONOCOP", "{0:N2}")%>'  Font-Names="verdana" Font-Size="8pt" Width="100px"></telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="100px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt"  HorizontalAlign="Right" Width="100px"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Abrir" >
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Descomponer" runat="server" Text="" OnCheckedChanged="Descomponer_CheckedChanged"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px"/>
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar" HeaderStyle-BackColor="#00869E" 
                        HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" Font-Size="8pt" />
                    </telerik:GridEditCommandColumn>
                </Columns>
            </MasterTableView>

        </telerik:RadGrid>
    </div>

   <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" OnAjaxRequest="RadAjaxManager1_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="RadAjaxManager1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RdDescompone" LoadingPanelID="gridLoadingPanel"></telerik:AjaxUpdatedControl>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="RdDescompone">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RdDescompone" LoadingPanelID="gridLoadingPanel"></telerik:AjaxUpdatedControl>
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel runat="server" ID="gridLoadingPanel"></telerik:RadAjaxLoadingPanel>

    <telerik:RadWindowManager RenderMode="Lightweight" runat="server" DestroyOnClose="false" >
        <Windows>
            <telerik:RadWindow  RenderMode="Lightweight" runat="server" ID="RadWdCXC" Opacity="100" Width="750px" Height="600px" Behaviors="None" ShowContentDuringLoad="false">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Label ID="Label8" Text="Dcoumento:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadTextBox ID="TxtDcto" runat="server" Width="100px" ReadOnly="true" Font-Size="9pt">
                            </telerik:RadTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label7" Text="Numero:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadTextBox ID="TxtFactura" runat="server" Width="100px" ReadOnly="true" Font-Size="9pt">
                            </telerik:RadTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label21" Text="Linea:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadTextBox ID="txtLinea" runat="server" Width="100px" ReadOnly="true" Font-Size="9pt">
                            </telerik:RadTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label9" Text="Valor Propio:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="txnValPropio" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label11" Text="Valor Oblg:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="txnValOblg" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label12" Text="Valor Abono:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="txnValAbono" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label13" Text="Tasa ULS:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="txnValtasauls" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label15" Text="Abono USD:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="WtxnValorUSD" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label16" Text="Oblig USD:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="WtxnOblUSD" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label17" Text="tasa Fact:" runat="server" Width="100px" Font-Size="9pt">
                            </asp:Label>
                            <telerik:RadNumericTextBox ID="txnFcttasa" runat="server" Width="100px"></telerik:RadNumericTextBox>
                        </div>
                    </div>

                    <div>
                        <telerik:RadGrid ID="RdDescompone" runat="server" AllowSorting="True" AutoGenerateColumns="false" OnNeedDataSource="RdDescompone_NeedDataSource" OnPreRender="RdDescompone_PreRender" OnInsertCommand="RdDescompone_InsertCommand" OnUpdateCommand="RdDescompone_UpdateCommand">
                            <MasterTableView CommandItemSettings-ShowAddNewRecordButton="true" CommandItemSettings-ShowSaveChangesButton="true" CommandItemSettings-ShowRefreshButton="false" CommandItemDisplay="Top" EditMode="InPlace" DataKeyNames="CODCAUSA" AutoGenerateColumns="false" CommandItemSettings-SaveChangesText="Grabar / Actualizar" >
                                <Columns>
                                    <telerik:GridTemplateColumn HeaderText="Causal" UniqueName="CODCAUSA" DataField="CODCAUSA">
                                        <ItemTemplate>
                                            <telerik:RadComboBox ID="cboCausal" runat="server" DataValueField="CODCAUSA"  Width="200px" Font-Size="8pt" DropDownWidth="250pt">
                                            </telerik:RadComboBox>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <telerik:RadComboBox ID="cboCausaled" runat="server" DataValueField="CODCAUSA" OnInit="cboCausaled_Init" Width="200px" EmptyMessage="Seleccione..." Font-Size="8pt" DropDownWidth="300pt" OnSelectedIndexChanged="cboCausaled_SelectedIndexChanged" AutoPostBack="true">
                                            </telerik:RadComboBox>                                            
                                        </EditItemTemplate>
                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="200px" />
                                        <ItemStyle HorizontalAlign="Center" Width="200px" Font-Size="8pt" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Diferencia" UniqueName="VALPROPIO" DataField="VALPROPIO">
                                        <ItemTemplate>
                                            <telerik:RadNumericTextBox ID="RtxnValPrp" runat="server" Text='<%# Bind("VALPROPIO", "{0:N2}")%>'  NumberFormat-DecimalSeparator="," Width="100px" Font-Size="8pt"></telerik:RadNumericTextBox>
                                        </ItemTemplate>
                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                        <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="8pt" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="VALOR" UniqueName="VALOR" DataField="VALOR" >
                                        <ItemTemplate >
                                            <telerik:RadNumericTextBox ID="RtxnValCau" runat="server" Text='<%# Bind("VALOR", "{0:N2}")%>' NumberFormat-DecimalSeparator="," Width="100px" Font-Size="8pt" MinValue="-9999999"></telerik:RadNumericTextBox>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <telerik:RadNumericTextBox id="EdValCau" runat="server" Text='<%# Bind("VALOR", "{0:N2}")%>'  Font-Names="verdana" Font-Size="8pt" Width="100px"></telerik:RadNumericTextBox>
                                        </EditItemTemplate>
                                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                        <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="8pt" />
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar" HeaderStyle-BackColor="#00869E" 
                                        HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="20px">
                                        <ItemStyle CssClass="MyImageButton" Font-Size="8pt" />
                                    </telerik:GridEditCommandColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>

                        <asp:Button ID="btnSalir" Text="Salir" runat="server" OnClick="btnSalir_Click"/>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
         </Windows>
    </telerik:RadWindowManager>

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
    <div>
        <telerik:RadGrid ID="RdCausas" runat="server" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Font-Names="verdana" HeaderStyle-Font-Size="8pt"></telerik:RadGrid>
    </div>


    <script type="text/javascript"> 

        $(document).ready(function () {
            /* Aquí podría filtrar que controles necesitará manejar,
             * en el caso de incluir un dropbox $('input, select');
             */
            tb = $('input,select');

            $(tb).keydown(enter2tab);
        });

        function enter2tab(e) {
            if (e.keyCode == 13) {
                cb = parseInt($(this).attr('tabindex'));

                if ($(':input[tabindex=\'' + (cb + 2) + '\']') != null) {
                    $(':input[tabindex=\'' + (cb + 2) + '\']').focus();
                    $(':input[tabindex=\'' + (cb + 2) + '\']').select();
                    e.preventDefault();
                    return false;
                }
            }
        }
    </script> 
</asp:Content>


