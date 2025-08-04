<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmDetarifa.aspx.cs" Inherits="GrupoCargo.ModLogi.frmDetarifa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Tarifas de Contenedores" CodigosGen="" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Liena maritima:" runat="server" Width="120px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" TabIndex="2">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Puerto/Ciudad:" runat="server" Width="120px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboPUERTO" runat="server" AutoPostBack="true" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged" Font-Size="8pt" TabIndex="4">
            </telerik:RadComboBox>
        </div>
    </div>
    <div>
        <asp:Panel runat="server" Height="15px"></asp:Panel>
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotification1" runat="server" Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000" Position="TopCenter" ShowCloseButton="true"> 
    </telerik:RadNotification>
    <div>
        <telerik:RadButton ID="RbSalvar" runat="server" Text="Grabar / Actualizar" Font-Size="9pt" Height="25" Width="280" OnClick="RbSalvar_Click" BorderStyle="None" ForeColor="White" BackColor="#00869E" ButtonType="SkinnedButton" Skin="Bootstrap"></telerik:RadButton>
    </div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="false" Skin="Bootstrap" OnNeedDataSource="RdDetalle_NeedDataSource" OnPreRender="RdDetalle_PreRender" OnItemCommand="RdDetalle_ItemCommand" OnInsertCommand="RdDetalle_InsertCommand" OnUpdateCommand="RdDetalle_UpdateCommand" >
            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" AllowAutomaticDeletes="False" CommandItemSettings-ShowAddNewRecordButton="true" DataKeyNames="TIPOCNTR,TAMANO,EXPOR" CommandItemSettings-ShowRefreshButton="False" >
                <Columns> 
                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Eliminar"
                        ImageUrl="~/Images/ball_redS.gif" Text="Eliminar" UniqueName="DeleteColumn"
                        Resizable="false" ConfirmText="¿Eliminar registro de la tabla?">
                        <HeaderStyle CssClass="rgHeader ButtonColumnHeader" Width="60px"></HeaderStyle>
                        <ItemStyle CssClass="ButtonColumn" Width="60px"/>
                    </telerik:GridButtonColumn>
                    <telerik:GridTemplateColumn HeaderText="Tipo Cntr" UniqueName="TIPOCNTR" DataField="TIPOCNTR" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <%--<telerik:RadTextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' Width="80px" Font-Size="8pt" ></telerik:RadTextBox>--%>
                            <telerik:RadComboBox ID="cbotipocnt" runat="server" Font-Size="8pt" Width="95%" EmptyMessage = "Seleccione..." OnInit="cbotipocntr_Init" OnItemsRequested="cbotipocntr_ItemsRequested" EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cbotipocntr" runat="server" Font-Size="8pt" Width="95%" EmptyMessage = "Seleccione..." OnInit="cbotipocntr_Init" OnItemsRequested="cbotipocntr_ItemsRequested" EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Left" Width="80px" />
                    </telerik:GridTemplateColumn>

                     <telerik:GridTemplateColumn HeaderText="Tamaño" UniqueName="TAMANO" DataField="TAMANO" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <%--<telerik:RadTextBox ID="txtTAMANO" runat="server" Text='<%# Eval("TAMANO")%>' Width="80px" Font-Size="8pt" ></telerik:RadTextBox>--%>
                            <telerik:RadComboBox ID="cbotam" runat="server" Font-Size="8pt" Width="95%" EmptyMessage = "Seleccione..." OnInit="cbotamano_Init" OnItemsRequested="cbotamano_ItemsRequested"  EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cbotamano" runat="server" Font-Size="8pt" Width="95%" EmptyMessage = "Seleccione..." OnInit="cbotamano_Init" OnItemsRequested="cbotamano_ItemsRequested"  EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </EditItemTemplate>

                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Left" Width="80px" />
                    </telerik:GridTemplateColumn>
                     <telerik:GridTemplateColumn HeaderText="Impo/Expo" UniqueName="EXPOR" DataField="EXPOR" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                              <telerik:RadTextBox ID="txtEXPOR" runat="server" Text='<%# Eval("EXPOR")%>' Width="80px" Font-Size="8pt" ></telerik:RadTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadComboBox ID="cboexpor" runat="server" Font-Size="8pt" Width="95%" EmptyMessage = "Seleccione..." OnInit="cboexpor_Init" OnItemsRequested="cboexpor_ItemsRequested"  EnableLoadOnDemand="true" DropDownWidth="300pt" ></telerik:RadComboBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="80px" Font-Size="8pt"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Left" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tarifa dia USD" UniqueName="TARIFADIAUSD" DataField="TARIFADIAUSD" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnTARIFADIAUSD" runat="server" Text='<%# Eval("TARIFADIAUSD")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnTARIFADIAUSDED" runat="server" Text='<%# Eval("TARIFADIAUSD")%>' Width="95%" Font-Size="8pt"  DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tarifa dia COP" UniqueName="TARIFADIA" DataField="TARIFADIA" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnTARIFADIA" runat="server" Text='<%# Eval("TARIFADIA")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}" >
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnTARIFADIAED" runat="server" Text='<%# Eval("TARIFADIA")%>' Width="95%" Font-Size="8pt"  DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                   <telerik:GridTemplateColumn HeaderText="Dias Libres" UniqueName="DIAS_LIB" DataField="DIAS_LIB" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDIAS_LIB" runat="server" Text='<%# Eval("DIAS_LIB")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDIAS_LIBED" runat="server" Text='<%# Eval("DIAS_LIB")%>' Width="95%" Font-Size="8pt"  DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Drop off USD" UniqueName="DROPUSD" DataField="DROPUSD" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDROPUSD" runat="server" Text='<%# Eval("DROPUSD")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDROPUSDED" runat="server" Text='<%# Eval("DROPUSD")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Drop off COP" UniqueName="DROPOFF" DataField="DROPOFF" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDROPOFF" runat="server" Text='<%# Eval("DROPOFF")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDROPOFFED" runat="server" Text='<%# Eval("DROPOFF")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Deposito" UniqueName="DEPOSITO" DataField="DEPOSITO" ItemStyle-Font-Size="8pt" >
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDEPOSITO" runat="server" Text='<%# Eval("DEPOSITO")%>' Width="80px" Font-Size="8pt" EnabledStyle-HorizontalAlign="Right" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <telerik:RadNumericTextBox ID="TxnDEPOSITOED" runat="server" Text='<%# Eval("DEPOSITO")%>' Width="95%" Font-Size="8pt" DataFormatString="{0:###,##0.00}">
                            </telerik:RadNumericTextBox>
                        </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Font-Size="8pt" Width="80px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" HorizontalAlign="Right" Width="80px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar" HeaderStyle-BackColor="#00869E" 
                        HeaderStyle-Width="5%" ItemStyle-Width="5%" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" Font-Size="8pt" />
                    </telerik:GridEditCommandColumn>
               </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>
</asp:Content>
