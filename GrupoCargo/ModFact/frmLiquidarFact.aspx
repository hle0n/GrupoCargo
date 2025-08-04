<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmLiquidarFact.aspx.cs" Inherits="GrupoCargo.ModFact.frmLiquidarFact" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.min.js" integrity="sha384-0pUGZvbkm6XF6gxjEnlmuGrJXVbNuzT9qBBavbLwCsOGabYfZo0T0to5eqruptLy" crossorigin="anonymous"></script>

    <asp:HiddenField ID="hfCIT" runat="server" Value="" />
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajes" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">

        <div style="height: 15px"></div>
        <div class="col-md-12">
            <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Center">
                <asp:Label ID="lblTituloGen" runat="server" Text="PRELIQUIDAR FACTURA PROVEEDOR" Font-Names="verdana" Font-Size="12pt"></asp:Label>
            </asp:Panel>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Numero_Factura:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboNUM_FAC" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboNUM_FAC_ItemsRequested" OnSelectedIndexChanged="cboNUM_FAC_SelectedIndexChanged" EmptyMessage="Seleccione...">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AutoPostBack="true" Width="263px">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Proyecto:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadComboBox ID="cboProyecto" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboProyecto_ItemsRequested" OnSelectedIndexChanged="cboProyecto_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Valor:" runat="server" Width="100px"> </asp:Label>
            <telerik:RadNumericTextBox ID="RtxtValor" runat="server" Width="263px" Value="0" ></telerik:RadNumericTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Moneda:" runat="server"> </asp:Label>
            <asp:RadioButton ID="Rdbpesos" Text="Pesos" runat="server"  GroupName="moneda" />
            <asp:RadioButton ID="Rdbdolares" Text="Dolares" runat="server" GroupName="moneda" />
        </div>
    </div>

    <asp:Panel ID="Panel1" runat="server" Height="15px"></asp:Panel>
    <div>
        <asp:GridView ID="grvItemsFile" runat="server" AutoGenerateColumns="False" DataKeyNames="NUM_ITEM" CssClass="table" CellPadding="4" ForeColor="#006699" GridLines="None" OnRowCommand="grvItemsFile_RowCommand">
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
            <Columns>
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <asp:CheckBox ID="SelAdOpc" runat="server" OnCheckedChanged="SelAdOpc_CheckedChanged" AutoPostBack="true" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image" ></asp:ButtonField>
                <asp:TemplateField HeaderText="File" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCODIGO" runat="server" Text='<%# Eval("CODIGO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCODIGO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("DESCRIP")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Costo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCOSTO" runat="server" Text='<%# Eval("COST_PRP")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Venta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtVENTA" runat="server" Text='<%# Eval("VENT_PRP")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nro" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="NItem" runat="server" Text='<%# Eval("NUM_ITEM")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCARGO" runat="server" Text='<%# Eval("CGO")%>' CssClass="form-control" Font-Size="10px" BackColor="#e1e1e1" Visible="false" >
                        </asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

    </div>
    <div style="height: 10px"></div>
    <div>
        <telerik:RadGrid ID="RgvCausacion" runat="server" AutoGenerateColumns="false" OnNeedDataSource="RgvCausacion_NeedDataSource" Font-Size="8pt">
            <MasterTableView>
                <Columns>
                    <telerik:GridTemplateColumn UniqueName="Eliminar">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkquitar" runat="server"  AutoPostBack="true" Checked='<%#Convert.ToBoolean(Eval("Eliminar"))%>' OnCheckedChanged="chkquitar_CheckedChanged"/>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="NUM_FILE" HeaderText="NUM_FILE" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="Kg" HeaderText="Kg" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="Kg/" HeaderText="Kg/" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="M³" HeaderText="M³" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="OPERACION" HeaderText="OPERACION" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="PORCENTAJE%" HeaderText="PORCENTAJE%" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="VALOR" HeaderText="VALOR" ItemStyle-Font-Size="8pt" />  
                    <telerik:GridBoundColumn DataField="LINEA" HeaderText="LINEA" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="DESCRIP" HeaderText="Cargo" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="CODIGO_CT" HeaderText="Codigo"  ItemStyle-Font-Size="8pt"/>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

    <div>
        <asp:Label ID="Label80" Text="Agregar:" runat="server">
        </asp:Label>
        <asp:ImageButton ID="IBtnAgregaInfo" runat="server" ImageUrl="~/Images/curvaabajo2.JPEG" Height="17px" Width="20px" ToolTip="Agregar Datos" OnClick="IBtnAgregaInfo_Click" />
    </div>
    <div>
        <telerik:RadGrid ID="RgvCausaUltimo" runat="server" AutoGenerateColumns="false" ShowFooter="true" OnItemDataBound="RgvCausaUltimo_ItemDataBound" OnNeedDataSource="RgvCausaUltimo_NeedDataSource" OnDeleteCommand="RgvCausaUltimo_DeleteCommand" >
            <MasterTableView DataKeyNames="ITEM" >
                <Columns>
                    <telerik:GridButtonColumn CommandName="Delete" Text="Delete" UniqueName="DeleteColumn" ButtonType="ImageButton" ImageUrl="~/Images/ball_redS.gif" />

                    <telerik:GridBoundColumn DataField="NUM_FILE" HeaderText="NUM_FILE" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="Kg" HeaderText="Kg" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="Kg/" HeaderText="Kg/" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="M³" HeaderText="M³" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="OPERACION" HeaderText="OPERACION" ItemStyle-Font-Size="8pt" />
                    <telerik:GridBoundColumn DataField="PORCENTAJE%" HeaderText="PORCENTAJE%" ItemStyle-Font-Size="8pt" />

                    <telerik:GridBoundColumn DataField="GASTOS" HeaderText="GASTOS" />
                    <telerik:GridTemplateColumn UniqueName="Templateval" HeaderText="VALOR" FooterStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Size="8pt">
                        <ItemTemplate  >
                            <telerik:RadNumericTextBox ID="RtxtVALOR" Text='<% #Eval("VALOR") %>' runat="server" ItemStyle-Font-Size="8pt"></telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label runat="server" Text="Total:" Font-Bold="true"></asp:Label>
                            <telerik:RadNumericTextBox  runat="Server" ID="Rtxtfooter" BackColor="#e1ffe1" Enabled="false" ItemStyle-Font-Size="8pt">
                            </telerik:RadNumericTextBox>
                        </FooterTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="LINEA" HeaderText="LINEA" ItemStyle-Font-Size="8pt" />
                     <telerik:GridBoundColumn DataField="CODIGO_CT" HeaderText="Cod.Tarifa"  ItemStyle-Font-Size="8pt"/>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

    <div style="height: 5px"></div>
    <div class="auto-style1" style="float: left">
        <asp:Button ID="BtnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGuardar_Click" CausesValidation="true" />
        <asp:Button ID="BtnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnNuevo_Click" CausesValidation="true" />
    </div>


<%--    <div class="container">
       <div class="modal" id="mdCargos" tabindex="-1">
          <div class="modal-dialog">
            <div class="modal-content">
              <div class="modal-header">
                <h5 class="modal-title">CARGOS FIJOS (GASTOS TOTALIZADOS)</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
              </div>
              <div class="modal-body">
                  <asp:GridView ID="grvCargosT" runat="server">
                      <Columns>
                          <asp:BoundField DataField="NOMBRE" HeaderText="Cargo" ControlStyle-CssClass="form-control" />
                          <asp:BoundField DataField="LINEA" HeaderText="Linea" ControlStyle-CssClass="form-control" />
                          <asp:BoundField DataField="MONEDA" HeaderText="Moneda" ControlStyle-CssClass="form-control" />
                          <asp:BoundField DataField="VALOR" HeaderText="Valor" ControlStyle-CssClass="form-control" />
                      </Columns>
                  </asp:GridView>
                  <asp:Label ID="Label5" runat="server" Text="Total Cargos"></asp:Label>
                  <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control"></asp:TextBox>
              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
              </div>
            </div>
          </div>
        </div>
    </div>--%>

     <telerik:RadWindowManager runat="server"  VisibleStatusbar="False" PreserveClientState="false" Modal="True" Width="700px" Height="550px" >
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RdCargos" Opacity="100" Modal="true">
                <ContentTemplate>
                    <asp:Panel runat="server" Height="30px"></asp:Panel>
                    <asp:GridView ID="grvCargosT" runat="server" CssClass="table" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="NOMBRE" HeaderText="Cargo" ControlStyle-CssClass="form-control" />
                            <asp:BoundField DataField="LINEA" HeaderText="Linea" ControlStyle-CssClass="form-control"  ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"/>
                            <asp:BoundField DataField="MONEDA" HeaderText="Moneda" ControlStyle-CssClass="form-control"  ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"/>
                            <asp:BoundField DataField="VALOR" HeaderText="Valor" ControlStyle-CssClass="form-control" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"/>
                        </Columns>
                    </asp:GridView>  
                      <asp:Label ID="Label5" runat="server" Text="Total Cargos"></asp:Label>
                      <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control"></asp:TextBox>                    
                    <asp:Panel runat="server" Height="30px"></asp:Panel>
                    <asp:Button ID="btnSalir" Text="Cerrar" runat="server" class="btn btn-primary" Width="100px" OnClick="btnSalir_Click" />

                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    
    <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RdCargos.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RdCargos.ClientID %>');
           var btnsalir = $find('<%=btnSalir.ClientID %>');
            btnsalir.click();
            Wradwindow.close();
        }
    </script>
</asp:Content>
