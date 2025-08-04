<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_Preliquidacion.aspx.cs" Inherits="GrupoCargo.ModFact.frm_Preliquidacion" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server" >
<div class="row">

    <div style ="height:15px"></div>
    <div class="col-md-12">
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Center">
            <asp:Label ID="lblTituloGen" runat="server" Text="Preliquidacion de Facturas de Fletes" Font-Names="verdana" Font-Size="12pt"></asp:Label>
        </asp:Panel>
    </div>

    <div class="form-group col-md-12">
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label2" runat="server" Text="No. FILE" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadComboBox ID="cboFILE_NUM" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboFILE_NUM_ItemsRequested" OnSelectedIndexChanged="cboFILE_NUM_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label3" runat="server" Text="Transporte" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxtTransporte" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label4" runat="server" Text="Cliente" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxtTercero" runat="server" Width="200px"></telerik:RadTextBox>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label9" runat="server" Text="T. CostoUSD" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnCostoUSD" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label5" runat="server" Text="T.VentaUSD" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RtnVentaUSD" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label6" runat="server" Text="t.MargenUSD " Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnMargenUSD" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label1" runat="server" Text="T. CostoCOP" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnCostoCOP" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label10" runat="server" Text="T.VentaCOP" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RtnVentaCOP" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label11" runat="server" Text="t.MargenCOP " Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnMargenCOP" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label7" runat="server" Text="T.Peso KG" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnPesoKG" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label8" runat="server" Text="T.Volumen M3" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RtnVolM3" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label12" runat="server" Text="T.Paquetes " Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnPaquetes" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label14" runat="server" Text="Peso/1000" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RtnPesoDiv" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label15" runat="server" Text="Volum/6000 " Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnVolmDiv" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label13" runat="server" Text="Valor Mercancia" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnMercancia" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label16" runat="server" Text="Cant Cntr" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RtnCantCntr" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label17" runat="server" Text="Costo Modif" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnCostoModif" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label18" runat="server" Text="Venta Modif" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadNumericTextBox ID="RtnVentaModif" runat="server" NumberFormat-DecimalSeparator="," EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="2"></telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>

            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label20" runat="server" Text="Shipper" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadTextBox ID="RtxShipper" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label21" runat="server" Text="Consignee" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxConsignee" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label22" runat="server" Text="Notify" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxNotify" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>

            <asp:TableRow>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label23" runat="server" Text="Origen" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt" VerticalAlign="Middle">
                    <telerik:RadTextBox ID="RtxOrigen" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label24" runat="server" Text="Destino" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxDestino" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <asp:Label ID="Label25" runat="server" Text="BL/Guia Aerea" Font-Names="verdana" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                    <telerik:RadTextBox ID="RtxBlGuia" runat="server"></telerik:RadTextBox>
                </asp:TableCell>
                <asp:TableCell Height="25pt">
                </asp:TableCell>
            </asp:TableRow>

        </asp:Table>
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotification1" runat="server" Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000" Position="TopCenter" ShowCloseButton="true"> 
    </telerik:RadNotification>
    <div>
        <telerik:RadButton ID="RbSalvar" runat="server" Text="Grabar / Actualizar" Font-Size="9pt" Height="25" Width="280" OnClick="RbSalvar_Click" BorderStyle="None" ForeColor="White" BackColor="#00869E" ButtonType="SkinnedButton" Skin="Bootstrap"></telerik:RadButton>
    </div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" Skin="Bootstrap" OnNeedDataSource="RdDetalle_NeedDataSource" OnPreRender="RdDetalle_PreRender" HeaderStyle-HorizontalAlign="Center" OnItemCommand="RdDetalle_ItemCommand" OnInsertCommand="RdDetalle_InsertCommand" OnUpdateCommand="RdDetalle_UpdateCommand" >
            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" AllowAutomaticDeletes="False" CommandItemSettings-ShowAddNewRecordButton="true" DataKeyNames="CODIGO,NUM_ITEM" CommandItemSettings-ShowRefreshButton="False" >
                <Columns> 
                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Eliminar"
                        ImageUrl="~/Images/ball_redS.gif" Text="Eliminar" UniqueName="DeleteColumn"
                        Resizable="false" ConfirmText="¿Eliminar registro de la tabla?">
                        <HeaderStyle CssClass="rgHeader ButtonColumnHeader"></HeaderStyle>
                        <ItemStyle CssClass="ButtonColumn" />
                    </telerik:GridButtonColumn>
                    <telerik:GridTemplateColumn HeaderText="Codigo" UniqueName="CODIGO" DataField="CODIGO" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                              <telerik:RadTextBox ID="txtCodigo" runat="server" Text='<%# Bind("CODIGO")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cboCodigo" runat="server" Font-Size="8pt" Width="40pt" EmptyMessage = "Seleccione..." OnInit="cboCodigo_Init" OnItemsRequested="cboCodigo_ItemsRequested" OnSelectedIndexChanged="cboCodigo_SelectedIndexChanged"  EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="5%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Left" Width="5%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Cargo" UniqueName="NOMBRE" DataField="NOMBRE" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxNombreCgo" runat="server" Text='<%# Eval("NOMBRE")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="RtxNombreCgoed" runat="server" Text='<%# Bind("NOMBRE")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="16%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="16%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Costo" UniqueName="COST_PRP" DataField="COST_PRP" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnCosto" runat="server" Text='<%# Eval("COST_PRP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnCostoed" runat="server" Text='<%# Bind("COST_PRP")%>' Width="95%" Font-Size="8pt" ClientEvents-OnValueChanged="demo.valueChanged" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="8%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="8%" />
                    </telerik:GridTemplateColumn>

                   <telerik:GridTemplateColumn HeaderText="Venta" UniqueName="VENT_PRP" DataField="VENT_PRP" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnVenta" runat="server" Text='<%# Eval("VENT_PRP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnVentaed" runat="server" Text='<%# Bind("VENT_PRP")%>' Width="95%" Font-Size="8pt" ClientEvents-OnValueChanged="demo.valueChanged" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="8%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="8%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Margen" UniqueName="MARG_PRP" DataField="MARG_PRP" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMargen" runat="server" Text='<%# Eval("MARG_PRP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMargened" runat="server" Text='<%# Bind("MARG_PRP")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="8%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="8%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Moneda" UniqueName="MONEDA" DataField="MONEDA" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxMoneda" runat="server" Text='<%# Eval("MONEDA")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="RtxMonedaed" runat="server" Text='<%# Bind("MONEDA")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="5%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="5%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Cobro por" UniqueName="COBRO_POR" DataField="COBRO_POR" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxCobroPor" runat="server" Text='<%# Eval("COBRO_POR")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cboCobro" runat="server" Font-Size="8pt" Width="60pt" EmptyMessage = "Seleccione..." OnInit="cboCobro_Init" OnItemsRequested="cboCobro_ItemsRequested" EnableLoadOnDemand="true" DropDownWidth="200pt" ></telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="7%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="7%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="IVA" UniqueName="IVA" DataField="IVA" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxIVA" runat="server" Text='<%# Eval("IVA")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="RtxIVAed" runat="server" Text='<%# Bind("IVA")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="5%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="5%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Vr Mercancia" UniqueName="MCIA" DataField="MCIA" ItemStyle-Font-Size="8pt" Visible ="false" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMercancia" runat="server" Text='<%# Eval("MCIA")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMercanciaed" runat="server" Text='<%# Bind("MCIA")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="1%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="1%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Tasa" UniqueName="TASA" DataField="TASA" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="Txntasa" runat="server" Text='<%# Eval("TASA")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="Txntasaed" runat="server" Text='<%# Bind("TASA")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="6%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="7pt" HorizontalAlign="Right" Width="6%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Ing" UniqueName="INGRESO" DataField="INGRESO" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxIng" runat="server" Text='<%# Eval("INGRESO")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="RtxInged" runat="server" Text='<%# Bind("INGRESO")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="5%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="5%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>
                    
                   <telerik:GridTemplateColumn HeaderText="Minima" UniqueName="MINIMA" DataField="MINIMA" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMinima" runat="server" Text='<%# Eval("MINIMA")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMinimaed" runat="server" Text='<%# Bind("MINIMA")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="10%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="10%" />
                    </telerik:GridTemplateColumn>

                     <telerik:GridTemplateColumn HeaderText="Observacion" UniqueName="COMENT" DataField="COMENT" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="RtxComent" runat="server" Text='<%# Eval("COMENT")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadTextBox ID="RtxComented" runat="server" Text='<%# Bind("COMENT")%>' Width="95%" Font-Size="8pt" ></telerik:RadTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="20%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="20%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

                     <telerik:GridTemplateColumn HeaderText="No" UniqueName="NUM_ITEM" DataField="NUM_ITEM" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnItem" runat="server" Text='<%# Eval("NUM_ITEM")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnItem" runat="server" Text='<%# Bind("NUM_ITEM")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="2%" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="2%" HorizontalAlign="Left" />
                    </telerik:GridTemplateColumn>

<%--                    <telerik:GridTemplateColumn HeaderText="Venta COP" UniqueName="VENTACOP" DataField="VENTACOP" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnVentaCOP" runat="server" Text='<%# Eval("VENTACOP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnVentaCOPed" runat="server" Text='<%# Bind("VENTACOP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="10%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="10%" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Margen COP" UniqueName="MARGENCOP" DataField="MARGENCOP" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMargenCOP" runat="server" Text='<%# Eval("MARGENCOP")%>' Width="95%" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnMargenCOPed" runat="server" Text='<%# Bind("MARGENCOP")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Font-Size="8pt" Width="10%"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="10%" />
                    </telerik:GridTemplateColumn>--%>

                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar" HeaderStyle-BackColor="#00869E" 
                        HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" Font-Size="8pt" />
                    </telerik:GridEditCommandColumn>
               </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

    <div>
        <telerik:RadGrid ID="RdCarga" runat="server" AutoGenerateColumns="False" CellSpacing="-1" Skin="Bootstrap" HeaderStyle-HorizontalAlign="Center" >
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView Font-Names="verdana" Font-Size="8">
                <Columns> 
                     <telerik:GridBoundColumn DataField="DESCRIPC" FilterControlAltText="Filter column column" HeaderText="Descripcion" UniqueName="DESCRIPC" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridNumericColumn DataField="PQT" DecimalDigits="2" FilterControlAltText="Filter column1 column" HeaderText="Pqt" UniqueName="PQT" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="PESO" DecimalDigits="2" FilterControlAltText="Filter column1 column" HeaderText="Peso KG" UniqueName="PESO" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="VOLUMEN" DecimalDigits="2" FilterControlAltText="Filter column1 column" HeaderText="Vol M3" UniqueName="VOLUMEN" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridBoundColumn DataField="ESTC" FilterControlAltText="Filter column column" HeaderText="Modalidad" UniqueName="ESTC" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="TIPOCARGA" FilterControlAltText="Filter column column" HeaderText="Tipo" UniqueName="TIPOCARGA" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="IMO" FilterControlAltText="Filter column column" HeaderText="IMO" UniqueName="IMO" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="EQUIPO" FilterControlAltText="Filter column column" HeaderText="Equipo" UniqueName="EQUIPO" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="TAMANO" FilterControlAltText="Filter column column" HeaderText="Tam" UniqueName="TAMANO" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
               </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>
    <div class="col-md-12">
        <asp:Panel ID="pnCambio" runat="server" Style="background-color: #00869E; height: 20px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Center" Visible="false">
            <asp:Label ID="Label19" runat="server" Text="Cargos que cambiaron (Cobro por)" Font-Names="verdana" Font-Size="9pt"></asp:Label>
        </asp:Panel>
    </div>
   <div>
        <telerik:RadGrid ID="RdModifica" runat="server" AutoGenerateColumns="False" CellSpacing="-1" Skin="Bootstrap" HeaderStyle-HorizontalAlign="Center">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <MasterTableView Font-Names="verdana" Font-Size="8">
                <Columns> 
                     <telerik:GridBoundColumn DataField="CODIGO" HeaderText="Codigo" UniqueName="CODIGO" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="NOMBRE" HeaderText="Nombre" UniqueName="NOMBRE" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-Font-Size="8pt">
                     </telerik:GridBoundColumn>
                     <telerik:GridNumericColumn DataField="COST_PRP" DecimalDigits="2" HeaderText="Costo" UniqueName="COST_PRP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="VENT_PRP" DecimalDigits="2" HeaderText="Venta" UniqueName="VENT_PRP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="MARG_PRP" DecimalDigits="2" HeaderText="Margen" UniqueName="MARG_PRP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="COSTOCOP" DecimalDigits="2" HeaderText="Costo COP" UniqueName="COSTOCOP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="VENTACOP" DecimalDigits="2" HeaderText="Venta COP" UniqueName="VENTACOP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="MARGENCOP" DecimalDigits="2" HeaderText="Margen COP" UniqueName="MARGENCOP" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" ItemStyle-Font-Size="8pt">
                     </telerik:GridNumericColumn>
               </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

</div>

    <script type="text/javascript">
        function pageLoad() {
        }
        (function () { 
            var demo = window.demo = {};
            demo.valueChanged = function (sender, args) {

                var headerdolar = $('#<%= this.RdDetalle.ClientID %>').find('input:text[id$="TxnVentaed"]');
                var res = sender._clientID.split("_");
                var IdVenta = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_TxnVentaed";
                var IdCosto = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_TxnCostoed";
                var Idmargen = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_TxnMargened";
                if (headerdolar.length > 0)
                {
                    var wventa = $find(IdVenta);
                    var wCosto = $find(IdCosto);
                    var total = wventa._value - wCosto._value;

                    document.getElementById(Idmargen).value = Math.round(total, 0);
                }

            };
            
        })();


    </script>
</asp:Content>



