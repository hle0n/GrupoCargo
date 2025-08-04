<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmCarga_Tarifas_dinam.aspx.cs" Inherits="GrupoCargo.ModFact.frmCarga_Tarifas_dinam" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .textbox-sm {
            font-size: 10px;
            padding: 2px 4px;
        }

        .form-label {
            font-size: 9pt;
            margin-bottom: 2px;
            display: block;
        }

        .form-group {
            margin-bottom: 6px;
        }
    </style>

    <script type="text/javascript">
        function toggleCheckgrdFCL(source) {
            var grid = document.getElementById('<%= GrdTarFCL.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdAIR(source) {
            var grid = document.getElementById('<%= GrdTarAIR.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdLCL(source) {
            var grid = document.getElementById('<%= GrdTarLCL.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdADU(source) {
            var grid = document.getElementById('<%= GrdTarADU.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdSEG(source) {
            var grid = document.getElementById('<%= GrdTarSEG.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdEXW(source) {
            var grid = document.getElementById('<%= GrdTarEXW.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdTRT(source) {
            var grid = document.getElementById('<%= GrdTarTRT.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        function toggleCheckgrdADC(source) {
            var grid = document.getElementById('<%= GrdTarADC.ClientID %>');
            var checkboxes = grid.querySelectorAll("input[id*='chkSel']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }
    </script>

    <telerik:RadNotification ID="rdNotificacion" runat="server" Text="" Position="Center"></telerik:RadNotification>
    <div class="row g-6">
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Tipo  Tarifa" Font-Size="9pt"></asp:label>
            <asp:DropDownList ID="cboTipoTarifa" runat="server" CssClass="form-control" AutoPostBack="true" Font-Size="9pt" Width="250px" OnSelectedIndexChanged="cboTipoTarifa_SelectedIndexChanged">
                <asp:ListItem Text="Seleccione..." Value="" Selected="True" />
                <asp:ListItem Text="Aereas" Value="1" />
                <asp:ListItem Text="Aduana" Value="2" />
                <asp:ListItem Text="Cargos ExWorks Org/Dest" Value="3" />
                <asp:ListItem Text="Seguro Internacional" Value="4" />
                <asp:ListItem Text="Tarifas FCL" Value="6" />
                <asp:ListItem Text="Tarifas LCL" Value="7" />
                <asp:ListItem Text="Terrestres DTA" Value="8" />
                <asp:ListItem Text="Terrestres NACIONALIZADO" Value="10" />
                <asp:ListItem Text="Terrestres OTM" Value="11" />
                <asp:ListItem Text="Terrestres URBANO" Value="12" />
                <asp:ListItem Text="Zip Code" Value="9" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Impo-Expo" Font-Size="9pt"></asp:label>
            <asp:DropDownList ID="cboInbound" runat="server" CssClass="form-control" AutoPostBack="true" Font-Size="9pt" Width="250px">
                <asp:ListItem Text="Seleccione..." Value="" Selected="True" />
                <asp:ListItem Text="IMPORTACION" Value="1" />
                <asp:ListItem Text="EXPORTACION" Value="0" />
                <asp:ListItem Text="TRIANGULACION" Value="2" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Tipo Cargo" Font-Size="9pt"></asp:label>
            <asp:DropDownList ID="cboTipoCargo" runat="server" CssClass="form-control" AutoPostBack="true"  Font-Size="9pt" Width="250px" OnSelectedIndexChanged="cboTipoCargo_SelectedIndexChanged">
                <asp:ListItem Text="Seleccione..." Value="" Selected="True" />
                <asp:ListItem Text="CARGOS FIJOS /OPCIONALES" Value="1" />
                <asp:ListItem Text="FLETE / PRINCIPAL" Value="2" />
            </asp:DropDownList>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel1" runat="server" Text="Pais"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboTrayecto" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboTrayecto_ItemsRequested" Font-Size="9pt" AutoPostBack="true" Width="250px">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel9" runat="server" Text="Originador de Tarifa"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboProveedor" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" OnItemsRequested="cboProveedor_ItemsRequested" Width="250px">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel2" runat="server" Text="Linea Maritima/ Aerolinea"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" OnItemsRequested="cboLinea_ItemsRequested" Width="250px">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row g-6">
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel5" runat="server" Text="Origen (Aeropuerto/Ciudad/Puerto)"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboPtoOrigen" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoOrigen_ItemsRequested" Font-Size="9pt" Width="250px">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel6" runat="server" Text="Destino (Aeropuerto/Ciudad/Puerto)"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboPtoDestino" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoDestino_ItemsRequested" Font-Size="9pt" Width="250px">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel10" runat="server" Text="Cliente de la Tarifa"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboCliente" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" Width="250px" OnItemsRequested="cboCliente_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel8" runat="server" Text="Tipo CNTR"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cbotipoCntr" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" Width="250px">
                <Items>
                    <telerik:RadComboBoxItem Text="FLAT RACK" Value="FR" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="OPEN TOP" Value="OT" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="REFER" Value="RF" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="STANDAR" Value="ST" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="NOR" Value="NOR" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="LTL" Value="LTL" Font-Size="10pt" Font-Names="verdana" />
                </Items>
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <telerik:RadLabel CssClass="form-label" ID="RadLabel3" runat="server" Text="Tamano CNTR"  Font-Size="9pt"></telerik:RadLabel>
            <telerik:RadComboBox ID="cboTamano" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" CheckBoxes="true" Width="250px">
                <Items>
                    <telerik:RadComboBoxItem Text="20 PIES" Value="20" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="40 PIES" Value="40" Font-Size="10pt" Font-Names="verdana" />
                    <telerik:RadComboBoxItem Text="40HC" Value="40HC" Font-Size="10pt" Font-Names="verdana" />
                     <telerik:RadComboBoxItem Text="45 PIES" Value="45" Font-Size="10pt" Font-Names="verdana" />
                </Items>
            </telerik:RadComboBox>
        </div>
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Tipo Contrato" Font-Size="9pt"></asp:label>
            <asp:DropDownList ID="cboTipoContrato" runat="server" CssClass="form-control" AutoPostBack="true"  Font-Size="9pt" Width="250px">
                <asp:ListItem Text="Seleccione..." Value="" Selected="True" />
                <asp:ListItem Text="FAK" Value="FAK" />
                <asp:ListItem Text="NAC" Value="NAC" />
            </asp:DropDownList>
        </div>
    </div>
    <div class="row g-6">
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Fecha Inicia" Font-Size="9pt"></asp:label>
            <telerik:RadDatePicker ID="rdFechaInicia" runat="server"  Font-Size="9pt"  Width="250px"></telerik:RadDatePicker>
        </div>
        <div class="col-md-2 form-group">
            <asp:label CssClass="form-label" runat="server" Text="Fecha Finaliza" Font-Size="9pt"></asp:label>
            <telerik:RadDatePicker ID="rdFechaTermina" runat="server"  Font-Size="9pt"  Width="250px"></telerik:RadDatePicker>
        </div>
        <div class="col-md-2 form-group">
            <asp:label ID="lblmodalidad" CssClass="form-label" runat="server" Text="Modalidad" Font-Size="9pt" Visible="false"></asp:label>
            <asp:DropDownList ID="cboModalidad" runat="server" CssClass="form-control" AutoPostBack="true"  Font-Size="9pt" Width="250px"  Visible="false">
                <asp:ListItem Text="Seleccione..." Value="" Selected="True" />
                <asp:ListItem Text="AEREO" Value="AIR" />
                <asp:ListItem Text="FCL" Value="FCL" />
                <asp:ListItem Text="LCL" Value="LCL" />
            </asp:DropDownList>
        </div>
    </div>
    
    
    <div class="row">
        <div class="col-md-2 form-group">
            <asp:Button ID="btnConsultar" CssClass="btn" ForeColor="White" BackColor="steelblue" runat="server" Text="Consultar..." OnClick="btnConsultar_Click" Width="250px" />
        </div>
        <div class="col-md-2 form-group">
            <asp:Button ID="btnAdiciona" CssClass="btn" ForeColor="White" BackColor="steelblue" runat="server" Text="Nuevo Registro..." OnClick="btnAdiciona_Click"  Width="250px"/>
        </div>
        <div class="col-md-2 form-group">
            <asp:Button ID="btnGrabarTarifa" CssClass="btn" ForeColor="White" BackColor="steelblue" runat="server" Text="Grabar Tarifas" OnClick="btnGrabarTarifa_Click"  Width="250px"/>
        </div>
    </div>
    <asp:Panel runat="server" Height="10px"></asp:Panel>
    <asp:Panel runat="server" ScrollBars="Horizontal" Width="100%" style="overflow-x:auto;">
        <div  style="min-width: 100px;">
            <asp:Gridview runat="server" ID="GrdTarFCL" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                    OnRowCommand="GrdTarFCL_RowCommand" OnRowDataBound="GrdTarFCL_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleCheckgrdFCL(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Linea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLINEA" Width="140px" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tam" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTAMANO" Width="50px" runat="server" Text='<%# Eval("TAMANO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTIPOCNTR" Width="50px" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" Width="90px" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SGRD", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Profit" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtPROFIT" Width="70px" runat="server" Text='<%# Eval("PROFIT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BL Release" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtBLRELEASE" Width="70px" runat="server" Text='<%# Eval("BL_RELEASE", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="D.Libres" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtDLIBRES" Width="80px"  runat="server" Text='<%# Eval("D_LIBRES")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contrato" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCONTRATO" Width="80px"  runat="server" Text='<%# Eval("CONTRATO")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Frecuencia (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtFRECU" Width="80px"  runat="server" Text='<%# Eval("FRCIA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Via Pasa por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtVIA_PASAPOR" Width="120px"  runat="server" Text='<%# Eval("VIA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="D.Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDIASTRA" Width="70px"  runat="server" Text='<%# Eval("D_TRANSITO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                    </Columns>
            </asp:Gridview>
        </div>
        <div>
            <asp:Gridview runat="server" ID="GrdTarAIR" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarAIR_RowCommand" OnRowDataBound="GrdTarAIR_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <HeaderTemplate>
                            <input type="checkbox" id="chkAll" onclick="toggleCheckgrdAIR(this);" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSel" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                    <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Linea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtLINEA" Width="120px" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MRG_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="KG45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtKG45" Width="60px" runat="server" Text='<%# Eval("KG45", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg KG45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_KG45" Width="60px" runat="server" Text='<%# Eval("MRG_KG45", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="KG100" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtKG100" Width="60px" runat="server" Text='<%# Eval("KG100", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg KG100" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_KG100" Width="60px" runat="server" Text='<%# Eval("MRG_KG100", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="KG300" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtKG300" Width="60px" runat="server" Text='<%# Eval("KG300", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg KG300" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_KG300" Width="60px" runat="server" Text='<%# Eval("MRG_KG300", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="KG500" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtKG500" Width="60px" runat="server" Text='<%# Eval("KG500", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg KG500" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_KG500" Width="60px" runat="server" Text='<%# Eval("MRG_KG500", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="KG1000" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtKG1000" Width="60px" runat="server" Text='<%# Eval("KG1000", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg KG1000" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_KG1000" Width="60px" runat="server" Text='<%# Eval("MRG_KG1000", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Profit" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtPROFIT" Width="60px" runat="server" Text='<%# Eval("PROFIT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Frecuencia (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtFRCIA" runat="server" Text='<%# Eval("FRCIA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="D.Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtD_TRANSITO" runat="server" Text='<%# Eval("D_TRANSITO")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
<%--                    <asp:TemplateField HeaderText="Via Pasa por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtVIA_PASAPOR" runat="server" Text='<%# Eval("VIA_PASAPOR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Notas Comercial" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:Gridview>
        </div>
        <div >
            <asp:Gridview runat="server" ID="GrdTarLCL" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarLCL_RowCommand" OnRowDataBound="GrdTarLCL_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <HeaderTemplate>
                            <input type="checkbox" id="chkAll" onclick="toggleCheckgrdLCL(this);" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSel" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                    <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Linea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" SortExpression="LINEA">
                        <ItemTemplate>
                            <asp:TextBox ID="txtLINEA" Width="120px" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MRG_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="W5_TON8" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtW5_TON8" runat="server" Text='<%# Eval("W5_TON8", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg W5TON8" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_W5TON8" runat="server" Text='<%# Eval("MRG_W5TON8", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="W6_TON14" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtW6_TON14" runat="server" Text='<%# Eval("W6_TON14", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg W6TON14" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_W614" runat="server" Text='<%# Eval("MRG_W614", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="WT_MAYOR_14" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtWT_MAYOR_14" runat="server" Text='<%# Eval("WT_MAYOR_14", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg MY614" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MY614" runat="server" Text='<%# Eval("MRG_MY614", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Frecuencia (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtFRECU" runat="server" Text='<%# Eval("FRCIA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="D.Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDIASTRA" runat="server" Text='<%# Eval("D_TRANSITO")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contrato" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCONTRATO" runat="server" Text='<%# Eval("CONTRATO")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="VIA" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtPASAPOR" runat="server" Text='<%# Eval("VIA_PASAPOR")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:Gridview>
        </div>
        <div >
            <asp:Gridview runat="server" ID="GrdTarADU" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarADU_RowCommand" OnRowDataBound="GrdTarADU_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <HeaderTemplate>
                            <input type="checkbox" id="chkAll" onclick="toggleCheckgrdADU(this);" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSel" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                    <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Modalidad" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMODALIDAD" runat="server" Text='<%# Eval("MODALIDAD")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="VENTA_PORC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtVENTA_PORC" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Sugerido" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Modalidad" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCOBROPOR" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:Gridview>
        </div>
        <div >
            <asp:Gridview runat="server" ID="GrdTarSEG" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarSEG_RowCommand" OnRowDataBound="GrdTarSEG_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <HeaderTemplate>
                            <input type="checkbox" id="chkAll" onclick="toggleCheckgrdSEG(this);" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkSel" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                    <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Modalidad" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCOBROPOR" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="VENTA_PORC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtVENTA_PORC" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Sugerido" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:Gridview>
        </div>
        <div>
            <asp:Gridview runat="server" ID="GrdTarEXW" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarEXW_RowCommand" OnRowDataBound="GrdTarEXW_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleCheckgrdEXW(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Modo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtMODALIDAD" runat="server" Text='<%# Eval("MODALIDAD")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:DropDownList ID="cboCargoFO" runat="server" CssClass="form-control" Text='<%# Eval("CARGO_FIJO")%>' AutoPostBack="true" Font-Size="10px" Width="70px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="FIJO" Value="1" />
                                    <asp:ListItem Text="OPC" Value="0" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" Width="70px" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="150px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tam" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTAMANO" Width="50px" runat="server" Text='<%# Eval("TAMANO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTIPOCNTR" Width="50px" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
            </asp:Gridview>
        </div>
        <div>
            <asp:Gridview runat="server" ID="GrdTarTRT" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarTRT_RowCommand" OnRowDataBound="GrdTarTRT_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleCheckgrdTRT(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                        <asp:TemplateField HeaderText="Proveedor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtPROVEEDOR" runat="server" Text='<%# Eval("PROVEEDOR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
<%--                        <asp:TemplateField HeaderText="Modalidad" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:DropDownList ID="cbomodo" runat="server" CssClass="form-control" Text='<%# Eval("MODO")%>' AutoPostBack="true" Font-Size="9pt" Width="250px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="DTA" Value="DTA" />
                                    <asp:ListItem Text="NACIONAL" Value="NAC" />
                                    <asp:ListItem Text="OTM" Value="NAC" />
                                    <asp:ListItem Text="URBANO" Value="URB" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" Width="70px" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="T.Transporte" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:DropDownList ID="cboTipo" runat="server" CssClass="form-control" Text='<%# Eval("TIPO")%>' AutoPostBack="true" Font-Size="10px" Width="250px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="EXPRESO" Value="EXP" />
                                    <asp:ListItem Text="CONSOLIDADO" Value="CON" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tam" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTAMANO" Width="50px" runat="server" Text='<%# Eval("TAMANO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Peso Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtPESOH" runat="server" Text='<%# Eval("PESO_HASTA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Medida" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMEDIDA" Width="50px" runat="server" Text='<%# Eval("MEDIDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBROPOR" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="150px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
            </asp:Gridview>
        </div>
        <div  style="min-width: 100px;">
            <asp:Gridview runat="server" ID="GrdTarZPC" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarZPC_RowCommand" OnRowDataBound="GrdTarZPC_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleCheckgrdZPC(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>
                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtORIGEN" Width="120px" runat="server" Text='<%# Eval("ORIGEN")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDESTINO" Width="120px" runat="server" Text='<%# Eval("DESTINO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Linea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLINEA" Width="140px" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Zip Code" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtZIPCODE" Width="120px" runat="server" Text='<%# Eval("ZIPCODE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Door" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDOOR" Width="120px" runat="server" Text='<%# Eval("DOOR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delivery" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDELIVERY" Width="120px" runat="server" Text='<%# Eval("DELIVERY")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" Width="120px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tam" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTAMANO" Width="50px" runat="server" Text='<%# Eval("TAMANO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTIPOCNTR" Width="50px" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" Width="90px" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SGRD", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Profit" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtPROFIT" Width="70px" runat="server" Text='<%# Eval("PROFIT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BL Release" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtBLRELEASE" Width="70px" runat="server" Text='<%# Eval("BL_RELEASE", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="D.Libres" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtDLIBRES" Width="80px"  runat="server" Text='<%# Eval("D_LIBRES")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contrato" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCONTRATO" Width="80px"  runat="server" Text='<%# Eval("CONTRATO")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Frecuencia (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtFRECU" Width="80px"  runat="server" Text='<%# Eval("FRCIA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="D.Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtVIA_PASAPOR" Width="120px"  runat="server" Text='<%# Eval("VIA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="D.Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDIASTRA" Width="70px"  runat="server" Text='<%# Eval("D_TRANSITO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                    </Columns>
            </asp:Gridview>
        </div>
        <div>
            <asp:Gridview runat="server" ID="GrdTarADC" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" EnableViewState="true" Visible="false" 
                OnRowCommand="GrdTarADC_RowCommand" OnRowDataBound="GrdTarADC_RowDataBound">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="7pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <input type="checkbox" id="chkAll" onclick="toggleCheckgrdADC(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/memobook.gif" ButtonType="Image"></asp:ButtonField>

                        <asp:TemplateField HeaderText="Proveedor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtPROVEEDOR" runat="server" Text='<%# Eval("PROVEEDOR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCLIENTE" runat="server" Text='<%# Eval("CLIENTE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Nombre Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" Width="300px" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:DropDownList ID="cboCargoFO" runat="server" CssClass="form-control" Text='<%# Eval("CARGO_FIJO")%>' AutoPostBack="true" Font-Size="10px" Width="70px" >
                                    <asp:ListItem Text="Seleccione..." Value="" />
                                    <asp:ListItem Text="FIJO" Value="1" />
                                    <asp:ListItem Text="OPC" Value="0" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
<%--                        <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtMODALIDAD" runat="server" Text='<%# Eval("MODALIDAD")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" Width="50px" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMINIMA" Width="60px" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mrg Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                        <ItemTemplate>
                            <asp:TextBox ID="txtMRG_MINIMA" Width="60px" runat="server" Text='<%# Eval("MRG_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                            </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" Width="100px" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_SUGERIDO" Width="70px" runat="server" Text='<%# Eval("MARGEN_SGRD", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBRO" Width="80px" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Lugar Cgo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLUGARCGO" Width="120px" runat="server" Text='<%# Eval("LUGARCGO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Comercial" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCMR" runat="server" Text='<%# Eval("NOTAS_COMERCIAL")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOTASCLT" runat="server" Text='<%# Eval("NOTAS_CLIENTE")%>' CssClass="form-control" Font-Size="8px" Width="200px" TextMode="MultiLine" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tam" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTAMANO" Width="50px" runat="server" Text='<%# Eval("TAMANO")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtTIPOCNTR" Width="50px" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="7pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
            </asp:Gridview>
        </div>
    </asp:Panel>
</asp:Content>
