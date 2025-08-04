<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmCausacionGasto.aspx.cs" Inherits="GrupoCargo.ModCXP.frmCausacionGasto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .loading-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5); /* Fondo semitransparente */
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 1000; /* Asegurarse de que esté por encima de otros elementos */
        }

            .loading-overlay img {
                /* Ajusta el tamaño de la imagen si es necesario */
                width: 100px; /* Por ejemplo */
                height: 100px; /* Por ejemplo */
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%--    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CAUSACION GASTOS" llave="DOCUMENTO,NUMERO_CPB" selectquery="DOCUMENTO, NUMERO_CPB,TERCERO,FECH_FAC,TPO_PAGO" CodigosGen="011" FechaProceso="FECHA_CREA;DOCUMENTO;FECH_FAC" />
    </div>--%>
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="CAUSACIÓN GASTOS"></asp:Label>
    </asp:Panel>  
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
                EnableShadow="true" AutoCloseDelay="5000"
                Position="TopCenter" ShowCloseButton="true">
            </telerik:RadNotification>
            <asp:HiddenField ID="hdfValorUsd" runat="server" Value="0" />
            <asp:HiddenField ID="hdfValorPesos" runat="server" Value="0" />
            <div class="row" style="margin-top: 10px;">
                <telerik:RadGrid ID="RadCausacionCab" EnableHeaderContextFilterMenu="true" Font-Size="10px" AllowFilteringByColumn="True" runat="server" OnNeedDataSource="RadCausacionCab_NeedDataSource" OnItemCommand="RadCausacionCab_ItemCommand" OnItemDataBound="RadCausacionCab_ItemDataBound" ViewStateMode="Enabled" Culture="es-CO"
                    AllowSorting="True" GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true" PagerStyle-Visible="true" OnColumnCreated="RadCausacionCab_ColumnCreated"
                    Skin="Telerik" Width="100%">
                    <MasterTableView DataKeyNames="DOCUMENTO,NUMERO_CPB">

                        <Columns>
                            <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscar" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar"
                                HeaderStyle-Height="30px" FooterStyle-Height="20px"
                                ImageUrl="/Images/buscar.png"
                                ButtonType="ImageButton" Resizable="true"
                                CommandName="Buscar">
                                <ItemStyle Width="20px" Height="20px" />
                            </telerik:GridButtonColumn>
                        </Columns>
                    </MasterTableView>
                    <FilterMenu></FilterMenu>
                    <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                        <Scrolling AllowScroll="true" ScrollHeight="120px" />
                    </ClientSettings>
                </telerik:RadGrid>
            </div>
            <div class="row" id="formcab" runat="server" style="margin-top: 10px;">

                <div class="col-md-3">
                    <asp:Label ID="Label2" Text="DOCUMENTO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" DataTextField="DOCUMENT:DOCUMENTO" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDOCUMENTO_ItemsRequested" RegisterWithScriptManager="True" 
                        AutoPostBack="True">
                    </telerik:RadComboBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="Label3" Text="NUMERO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadNumericTextBox ID="RNtxNUMERO_CPB" runat="server" Width="263px" Value="0" MaxLength="2" ReadOnly="true">
                        <NumberFormat ZeroPattern="n" DecimalDigits="0" GroupSeparator=""></NumberFormat>
                    </telerik:RadNumericTextBox>

                </div>
                <div class="col-md-3">
                    <asp:Label ID="Label4" Text="TERCERO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboTERCERO" runat="server" DataTextField="HOJAPROV:TERCERO" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboTERCERO_ItemsRequested" AutoPostBack="true" ItemType="input">
                    </telerik:RadComboBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label12" Text="TASA:" runat="server" Width="100px">
                    </asp:Label>
      <%--              <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboTASA_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true" ItemType="input">
                    </telerik:RadComboBox>--%>
                    <telerik:RadNumericTextBox ID="RNtxTASA" runat="server" Width="263px" Value="0" MaxLength="10">
                        <NumberFormat ZeroPattern="n" DecimalDigits="2" GroupSeparator=""></NumberFormat>
                    </telerik:RadNumericTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label5" Text="FECH_FAC" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadDatePicker ID="RdteFECH_FAC" MaxLength="6" runat="server" AppendDataBoundItems="true" AutoPostBack="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                    </telerik:RadDatePicker>
                </div>


                <div class="col-md-3">
                    <asp:Label ID="Label10" Text="CIUDAD:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboCIUDAD" MaxLength="3" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCIUDAD_ItemsRequested">
                    </telerik:RadComboBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="Label11" Text="CEN.COST:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboCEN_COST" MaxLength="3" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cbocostos_ItemsRequested">
                    </telerik:RadComboBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label6" Text="FORMA PAGO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboTPO_PAGO__TIPO_PAGO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboTPO_PAGO__TIPO_PAGO_ItemsRequested" AutoPostBack="true">
                    </telerik:RadComboBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label8" Text="FACTURA:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadTextBox ID="RtxtNUMERO_FAC" MaxLength="8" runat="server" Width="263px">
                    </telerik:RadTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label9" Text="DESCUENTO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadNumericTextBox ID="RntxDCTO" MaxLength="3" runat="server" Value="0" AppendDataBoundItems="true" Width="263px">
                        <NegativeStyle Resize="None" />
                        <NumberFormat DecimalDigits="0" ZeroPattern="n" GroupSeparator="" />
                    </telerik:RadNumericTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label18" Text="No ORDEN:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadTextBox ID="RtxtNO_ORDEN" MaxLength="2000" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true">
                    </telerik:RadTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label14" Text="COMENTARIO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadTextBox ID="RadTextBox1" MaxLength="2000" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" TextMode="MultiLine">
                    </telerik:RadTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label16" Text="RESPONSABLE:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboRESPONSABL" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboRESPONSABL_ItemsRequested">
                    </telerik:RadComboBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label7" Text="FECH_VEN:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadDatePicker ID="RdteFECH_VEN" MaxLength="11" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" DatePopupButton-Enabled="false" DateInput-ReadOnly="true">
                    </telerik:RadDatePicker>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label17" Text="COMENTARIO:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadTextBox ID="RtxtOBSERVACIO" MaxLength="2000" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" TextMode="MultiLine">
                    </telerik:RadTextBox>
                </div>

                <div class="col-md-3">
                    <asp:Label ID="Label1" Text="FACTURA EN:" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboFACT_USD" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" AutoPostBack="true" EmptyMessage="Seleccione..." ItemType="input">
                        <Items>
                            <telerik:RadComboBoxItem Text="DOLAR" Value="D" />
                            <telerik:RadComboBoxItem Text="PESOS" Value="P" />
                        </Items>
                    </telerik:RadComboBox>
                </div>
                <div class="col-md-3">
                    <asp:Label ID="Label13" Text="APROBADO" runat="server" Width="100px">
                    </asp:Label>
                    <telerik:RadComboBox ID="cboAPROBADO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" AutoPostBack="true" EmptyMessage="Seleccione..." ItemType="input">
                        <Items>
                            <telerik:RadComboBoxItem Text="R" Value="R" />
                            <telerik:RadComboBoxItem Text="D" Value="D" />
                            <telerik:RadComboBoxItem Text="S" Value="S" />
                            <telerik:RadComboBoxItem Text="N" Value="N" />
                        </Items>
                    </telerik:RadComboBox>
                </div>
            </div>
            <div class="row" style="margin-top: 10px;">
                <div class="col-md-12">
                    <telerik:RadGrid ID="radGridCausacionCXP" runat="server" VirtualItemCount="50"
                        OnItemDataBound="radGridCausacionCXP_ItemDataBound"
                        OnItemCommand="radGridCausacionCXP_ItemCommand"
                        OnNeedDataSource="radGridCausacionCXP_NeedDataSource"
                        AllowSorting="True"
                        AllowPaging="True"
                        ShowFooter="True"
                        AllowFilteringByColumn="False"
                        PageSize="50"
                        Width="100%"
                        AutoGenerateColumns="False"
                        ShowStatusBar="true"
                        SelectedItemStyle-BackColor="Blue"
                        SelectedItemStyle-ForeColor="White">
                        <GroupingSettings RetainGroupFootersVisibility="true" />
                        <ClientSettings>
                            <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="" SaveScrollPosition="true" />
                            <Selecting UseClientSelectColumnOnly="true" AllowRowSelect="true" />
                            <Resizing ResizeGridOnColumnResize="false" ClipCellContentOnResize="true"
                                EnableRealTimeResize="false"
                                AllowResizeToFit="true" AllowColumnResize="true"></Resizing>
                        </ClientSettings>
                        <GroupingSettings CaseSensitive="false" />
                        <MasterTableView AllowMultiColumnSorting="False"
                            CommandItemDisplay="top"
                            EditFormSettings-EditColumn-AutoPostBackOnFilter="False"
                            EditMode="EditForms"
                            ShowGroupFooter="True"
                            CommandItemStyle-HorizontalAlign="Right"
                            HorizontalAlign="Center"
                            CommandItemSettings-ShowAddNewRecordButton="true"
                            EditFormSettings-EditColumn-UpdateText="Actualizar"
                            NoDetailRecordsText="No hay registros para mostrar."
                            NoMasterRecordsText="No hay registros para mostrar." DataKeyNames="DOCUMENTO,NUMERO_CPB,NUM_ITEM">
                            <CommandItemSettings ShowAddNewRecordButton="true" AddNewRecordText="Adicionar Registro"
                                ShowExportToExcelButton="False" ShowRefreshButton="False" />
                            <Columns>
                                <%--Columna de edición--%>
                                <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar"
                                    HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                                    <ItemStyle CssClass="MyImageButton" />
                                </telerik:GridEditCommandColumn>
                                <%--Columna de eliminación--%>
                                <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete"
                                    ImageUrl="~/Images/caneca.png" Text="Eliminar" UniqueName="DeleteColumn"
                                    Resizable="false" ConfirmText="¿Eliminar registro de la tabla?"
                                    HeaderStyle-Width="30px" ItemStyle-Width="30px" FooterStyle-Width="30px">
                                    <HeaderStyle CssClass="rgHeader ButtonColumnHeader"></HeaderStyle>
                                    <ItemStyle CssClass="ButtonColumn" />
                                </telerik:GridButtonColumn>
                                <%--Combo ítem y descripción--%>
                                <telerik:GridTemplateColumn DataField="DOCUMENTO" UniqueName="DOCUMENTO" HeaderText="DOCUMENTO" ItemStyle-Width="400px"
                                    FilterControlWidth="400px" FooterStyle-Width="400px" HeaderStyle-Width="400px" Visible="false">
                                    <ItemTemplate>
                                        <span style="display: none;">
                                            <%# DataBinder.Eval(Container.DataItem, "DOCUMENTO") %>
                                        </span>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadTextBox RenderMode="Lightweight" ID="txtdocumento" runat="server" Width="450px" Enabled="false">
                                        </telerik:RadTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn DataField="NUMERO_CPB" UniqueName="NUMERO_CPB" HeaderText="NUMERO_CPB" ItemStyle-Width="400px"
                                    FilterControlWidth="400px" FooterStyle-Width="400px" HeaderStyle-Width="400px" Visible="false">
                                    <ItemTemplate>
                                        <span style="display: none;">
                                            <%# DataBinder.Eval(Container.DataItem, "NUMERO_CPB") %>
                                        </span>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadTextBox RenderMode="Lightweight" ID="txtnumcpb" runat="server" Width="450px" Enabled="false">
                                        </telerik:RadTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn DataField="NUM_ITEM" UniqueName="NUM_ITEM" HeaderText="NUM_ITEM" ItemStyle-Width="400px"
                                    FilterControlWidth="400px" FooterStyle-Width="400px" HeaderStyle-Width="400px" Visible="false">
                                    <ItemTemplate>
                                        <span style="display: none;">
                                            <%# DataBinder.Eval(Container.DataItem, "NUM_ITEM") %>
                                        </span>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadTextBox RenderMode="Lightweight" ID="txtnumitem" runat="server" Width="450px" Enabled="false">
                                        </telerik:RadTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn DataField="CIT" UniqueName="CIT" HeaderText="ÍTEM GAS" ItemStyle-Width="400px"
                                    FilterControlWidth="400px" FooterStyle-Width="400px" HeaderStyle-Width="400px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "CIT")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cboitem" DropDownWidth="450px" Width="450px" AutoPostBack="true"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true"
                                            CausesValidation="false" EmptyMessage="Seleccione el ítem"
                                            OnItemsRequested="cboitem_ItemsRequested">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvdescripcion" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cboitem">
                                        </asp:RequiredFieldValidator>                
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo línea--%>
                                <telerik:GridTemplateColumn UniqueName="LNA" HeaderText="LÍNEA" ItemStyle-Width="250px"
                                    FilterControlWidth="250px" FooterStyle-Width="250px" HeaderStyle-Width="250px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "LNA")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbolinea" DropDownWidth="450px" Width="450px"
                                            CausesValidation="false" EmptyMessage="Seleccione la línea"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true" AutoPostBack="true"
                                            OnItemsRequested="cbolinea_ItemsRequested">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvlinea" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cbolinea">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo recalada--%>
                                <telerik:GridTemplateColumn UniqueName="RCL" HeaderText="RECALADA" ItemStyle-Width="100px"
                                    FilterControlWidth="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "RCL")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cborecalada" DropDownWidth="450px" Width="450px" AutoPostBack="true" CausesValidation="false"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true" OnItemsRequested="cborecalada_ItemsRequested" EmptyMessage="Seleccione la recalada">
                                        </telerik:RadComboBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--campo numérico para el valor--%>
                                <telerik:GridTemplateColumn DataField="VALOR" HeaderText="VALOR PESOS" UniqueName="VALOR" FilterControlWidth="100px"
                                    ItemStyle-Width="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px" Aggregate="Sum"
                                    FooterAggregateFormatString="Total valor: {0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle">
                                    <HeaderStyle Width="100" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "VALOR", "{0:N2}")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadNumericTextBox MinValue="0" MaxValue="99999999999999999999" NumberFormat-DecimalDigits="2"
                                            RenderMode="Lightweight" Culture="es-CO"
                                            ID="valor_pesosRd" runat="server" Width="450px" Type="Number" Value="0.0" DataFormatString="{0:N2}"
                                            NumberFormat-AllowRounding="false" AutoPostBack="true" OnTextChanged="valor_TextChanged"
                                            NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                            <EnabledStyle HorizontalAlign="Right" />
                                            <NumberFormat GroupSeparator="." DecimalDigits="2" AllowRounding="false" KeepNotRoundedValue="false"
                                                KeepTrailingZerosOnFocus="true" />
                                        </telerik:RadNumericTextBox>
                                        <asp:RequiredFieldValidator ID="rfvalor" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="valor_pesosRd">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>         
                                <telerik:GridTemplateColumn DataField="VALOR_USD" HeaderText="VALOR DOLARES" UniqueName="VALOR_USD" FilterControlWidth="100px"
                                    ItemStyle-Width="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px" Aggregate="Sum"
                                    FooterAggregateFormatString="Total valor: {0:N2}" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle">
                                    <HeaderStyle Width="100" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "VALOR_USD", "{0:N2}")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadNumericTextBox MinValue="0" MaxValue="99999999999999999999" NumberFormat-DecimalDigits="2"
                                            RenderMode="Lightweight"
                                            ID="valor_usdRd" runat="server" Width="450px" Type="Number" Value="0.0" DataFormatString="{0:N2}"
                                            NumberFormat-AllowRounding="false" AutoPostBack="true" OnTextChanged="valor_usd_TextChanged"
                                            NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                            <EnabledStyle HorizontalAlign="Right" />
                                            <NumberFormat GroupSeparator="." DecimalDigits="2" AllowRounding="true" KeepNotRoundedValue="false"
                                                KeepTrailingZerosOnFocus="true" />
                                        </telerik:RadNumericTextBox>
                                        <asp:RequiredFieldValidator ID="rfvalor_usd" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="valor_usdRd">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo centro de costos--%>
                                <telerik:GridTemplateColumn UniqueName="C_COSTO" HeaderText="CENTRO DE COSTOS" ItemStyle-Width="450px" FilterControlWidth="450px"
                                    FooterStyle-Width="450px" HeaderStyle-Width="450px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "C_COSTO")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbocostos" DropDownWidth="450px" Width="450px"
                                            AutoPostBack="true" CausesValidation="false"
                                            EmptyMessage="Seleccione el centro de costos" OnItemsRequested="cbocostos_ItemsRequested"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvcostos" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cbocostos">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--combo para el subcentro de costo--%>
                                <telerik:GridTemplateColumn UniqueName="CEN_COSTO" HeaderText="SUBCENTRO DE COSTOS" ItemStyle-Width="300px"
                                    FilterControlWidth="300px" FooterStyle-Width="300px" HeaderStyle-Width="300px">
                                    <ItemTemplate><%#DataBinder.Eval(Container.DataItem, "CEN_COSTO") %></ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbosubcosto" DropDownWidth="450px" Width="450px"
                                            CausesValidation="false" Enabled="false"
                                            EmptyMessage="Seleccione el subcentro de costos"
                                            AutoPostBack="true" OnItemsRequested="cbosubcosto_ItemsRequested"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true">
                                        </telerik:RadComboBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--combo para la ciudad de servicio--%>
                                <telerik:GridTemplateColumn UniqueName="CEN_COST" HeaderText="CIUDAD SERVICIO" ItemStyle-Width="250px"
                                    FilterControlWidth="250px" FooterStyle-Width="250px" HeaderStyle-Width="250px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "CEN_COST")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbociudades" DropDownWidth="450px" Width="450px"
                                            AutoPostBack="true" CausesValidation="false"
                                            OnItemsRequested="cboCIUDAD_ItemsRequested"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Seleccione la ciudad de servicio">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvciudes" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cbociudades">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo para el esquema--%>
                                <telerik:GridTemplateColumn UniqueName="ESQUEMA" HeaderText="ESQUEMAS" ItemStyle-Width="80px"
                                    FooterStyle-Width="80px" HeaderStyle-Width="80px">
                                    <ItemTemplate>
                                        <%# DataBinder.Eval(Container.DataItem, "ESQUEMA") %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cboesquema" DropDownWidth="450px" Width="450px"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true" CausesValidation="false"
                                            OnItemsRequested="cboesquema_ItemsRequested" EmptyMessage="Seleccione el esquema"
                                            AutoPostBack="true">
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvesque" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cboesquema">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--combo para el iva--%>
                                <telerik:GridTemplateColumn DataField="IVA" HeaderText="IVA" UniqueName="IVA" FilterControlWidth="80px"
                                    ItemStyle-Width="80px" FooterStyle-Width="80px" HeaderStyle-Width="80px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "IVA")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox RenderMode="Lightweight" ID="cboiva" runat="server" DropDownWidth="450px" Width="450px"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true">
                                            <Items>
                                                <telerik:RadComboBoxItem Text="S" Value="S" />
                                                <telerik:RadComboBoxItem Text="N" Value="N" Selected="true" />
                                            </Items>
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfviva" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cboiva">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo retefuente--%>
                                <telerik:GridTemplateColumn DataField="RTE_FTE" HeaderText="RETEFUENTE" UniqueName="RTE_FTE" FilterControlWidth="80px"
                                    ItemStyle-Width="80px" FooterStyle-Width="80px" HeaderStyle-Width="80px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "RTE_FTE")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox RenderMode="Lightweight" ID="cborterte" runat="server" DropDownWidth="450px" Width="450px"
                                            EnableLoadOnDemand="true" MarkFirstMatch="true">
                                            <Items>
                                                <telerik:RadComboBoxItem Text="S" Value="S" />
                                                <telerik:RadComboBoxItem Text="N" Value="N" Selected="true" />
                                            </Items>
                                        </telerik:RadComboBox>
                                        <asp:RequiredFieldValidator ID="rfvrtft" runat="server" ErrorMessage="* Campo Obligatorio"
                                            ControlToValidate="cborterte">
                                        </asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--campo numérico para el contador de tamaño 40--%>
                                <telerik:GridTemplateColumn DataField="CONT_40" HeaderText="CONT 40" UniqueName="CONT_40" FilterControlWidth="100px"
                                    ItemStyle-Width="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Middle">
                                    <HeaderStyle Width="100" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "CONT_40", "{0:N}")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadNumericTextBox MinValue="0" MaxValue="999999999" NumberFormat-DecimalDigits="0" RenderMode="Lightweight"
                                            ID="rntcon40" runat="server" Width="450px" Type="Number" Value="0" DataFormatString="{0:N}"
                                            NumberFormat-AllowRounding="false" ReadOnly="true" Enabled="false" DisabledStyle-BackColor="WhiteSmoke"
                                            NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                            <EnabledStyle HorizontalAlign="Right" />
                                            <NumberFormat GroupSeparator="." DecimalDigits="0" AllowRounding="true" KeepNotRoundedValue="false"
                                                KeepTrailingZerosOnFocus="true" />
                                        </telerik:RadNumericTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--campo numérico para el contador de tamaño 20--%>
                                <telerik:GridTemplateColumn DataField="CONT_20" HeaderText="CONT 20" UniqueName="CONT_20" FilterControlWidth="100px"
                                    ItemStyle-Width="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Middle">
                                    <HeaderStyle Width="100" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "CONT_20", "{0:N}")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadNumericTextBox MinValue="0" MaxValue="999999999" NumberFormat-DecimalDigits="0" RenderMode="Lightweight"
                                            ID="rntcon20" runat="server" Width="450px" Type="Number" Value="0" DataFormatString="{0:N}"
                                            NumberFormat-AllowRounding="false" ReadOnly="true" Enabled="false" DisabledStyle-BackColor="WhiteSmoke"
                                            NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                            <EnabledStyle HorizontalAlign="Right" />
                                            <NumberFormat GroupSeparator="." DecimalDigits="0" AllowRounding="true" KeepNotRoundedValue="false"
                                                KeepTrailingZerosOnFocus="true" />
                                        </telerik:RadNumericTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo código presupuesto--%>
                                <telerik:GridTemplateColumn UniqueName="COD_PRE" HeaderText="CODIGO PRESUPUESTO" ItemStyle-Width="300px"
                                    FilterControlWidth="300px" FooterStyle-Width="300px" HeaderStyle-Width="300px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "COD_PRE")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbopres" DropDownWidth="450px" Width="450px" AutoPostBack="true"
                                            Enabled="false" EnableLoadOnDemand="true" MarkFirstMatch="true"
                                            CausesValidation="false"
                                            EmptyMessage="Seleccione el código de presupuesto" OnItemsRequested="cbopres_ItemsRequested">
                                        </telerik:RadComboBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--campo numérico para el rete ica--%>
                                <telerik:GridTemplateColumn DataField="IVA2" HeaderText="RETE.ICA" UniqueName="IVA2" FilterControlWidth="100px"
                                    ItemStyle-Width="100px" FooterStyle-Width="100px" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Middle">
                                    <HeaderStyle Width="100" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "IVA2", "{0:N2}")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadNumericTextBox MinValue="0" MaxValue="999999999" NumberFormat-DecimalDigits="2" RenderMode="Lightweight"
                                            ID="rntica" runat="server" Width="450px" Type="Number" Value="0.0" DataFormatString="{0:N2}"
                                            NumberFormat-AllowRounding="false" NumberFormat-KeepNotRoundedValue="false" AllowOutOfRangeAutoCorrect="false">
                                            <EnabledStyle HorizontalAlign="Right" />
                                            <NumberFormat GroupSeparator="." DecimalDigits="2" AllowRounding="true" KeepNotRoundedValue="false"
                                                KeepTrailingZerosOnFocus="true" />
                                        </telerik:RadNumericTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Combo tercero2--%>
                                <telerik:GridTemplateColumn UniqueName="TERCERO2" HeaderText="TERCERO OBL" ItemStyle-Width="580px"
                                    FilterControlWidth="580px" FooterStyle-Width="580px" HeaderStyle-Width="580px">
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "TERCERO2")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbotercero2" DropDownWidth="450px" Width="450px"
                                            AutoPostBack="true" CausesValidation="false"
                                            OnItemsRequested="cboTERCERO_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true"
                                            EmptyMessage="Seleccione el tercero">
                                        </telerik:RadComboBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Campo para el número de factura--%>
                                <telerik:GridTemplateColumn DataField="FACTURA2" HeaderText="FACTURA" UniqueName="FACTURA2">
                                    <HeaderStyle Width="100px" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "FACTURA2")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadTextBox RenderMode="Lightweight" ID="txtfactura" runat="server" Width="450px">
                                        </telerik:RadTextBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--Campo de texto para la ciudad destino--%>
                                <telerik:GridTemplateColumn DataField="CIUDAD_DES" HeaderText="CIUDAD DESTINO" UniqueName="CIUDAD_DES">
                                    <HeaderStyle Width="100%" />
                                    <ItemTemplate>
                                        <%#DataBinder.Eval(Container.DataItem, "CIUDAD_DES")%>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <telerik:RadComboBox runat="server" ID="cbociudadest" DropDownWidth="450px" Width="450px"
                                            AutoPostBack="true" CausesValidation="false"
                                            OnItemsRequested="cboCIUDAD_ItemsRequested" EnableLoadOnDemand="true" MarkFirstMatch="true"
                                            EmptyMessage="Seleccione el tercero">
                                        </telerik:RadComboBox>
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
            <div class="auto-style1" style="float: left; margin-top: 20px;">

                <asp:Button ID="Btnuevo" runat="server" Text="Nuevo" OnClick="Btnuevo_Click" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" />
                <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClientClick="return validarCampos();" OnClick="BtnGuardar_Click" ValidationGroup="lookupedit" CausesValidation="true" />
                <div style="height: 10px"></div>
            </div>
            <telerik:RadWindowManager ID="ManejadorVentanas2" runat="server" EnableShadow="true" Behaviors="Maximize, Minimize, Move, Pin, Reload, Resize" EnableViewState="false"
                InitialBehavior="Maximize, Minimize, Move, Pin, Reload, Resize" Modal="True" VisibleStatusbar="false" OffsetElementID="OffsetImage">
            </telerik:RadWindowManager>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="BtnGuardar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress runat="server" ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="loading-overlay">
                <img src="../Images/Cargando.gif" alt="Cargando..." />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript">
        function validarCampos() {
            var comboDocumento = $find("<%= cboDOCUMENTO.ClientID %>");       
            var tercero = $find("<%= cboTERCERO.ClientID %>");      
            var ciudad = $find("<%= cboCIUDAD.ClientID %>"); 
            var cen_costo = $find("<%= cboCEN_COST.ClientID %>"); 
            var factura = $find("<%= RtxtNUMERO_FAC.ClientID %>"); 
            var aprobado = $find("<%= cboAPROBADO.ClientID %>");
            var tasa = $find("<%= RNtxTASA.ClientID %>"); 

            var esValido = true;
            var mensaje = "";

            if (!comboDocumento.get_value()) {
                mensaje += "- Debe seleccionar un DOCUMENTO.\n";
                esValido = false;
            }

            if (!tasa.get_value()) {
                mensaje += "- La TASA es obligatoria.\n";
                esValido = false;
            }

            if (!tercero.get_value()) {
                mensaje += "- Debe seleccionar un TERCERO.\n";
                esValido = false;
            }         

            if (!ciudad.get_value()) {
                mensaje += "- Debe seleccionar una CIUDAD.\n";
                esValido = false;
            }

            if (!cen_costo.get_value()) {
                mensaje += "- Debe seleccionar un CEN COSTO.\n";
                esValido = false;
            }

            if (!aprobado.get_value()) {
                mensaje += "- Debe seleccionar un APROBADO.\n";
                esValido = false;
            }
          
            if (!esValido) {
                alert("Por favor complete los siguientes campos:\n\n" + mensaje);
            }

            return esValido;
        }
    </script>

</asp:Content>
