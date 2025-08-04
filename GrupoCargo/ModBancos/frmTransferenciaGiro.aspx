<%@ Page  Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmTransferenciaGiro.aspx.cs" Inherits="GrupoCargo.ModBancos.frmTransferenciaGiro" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Traslados y giros" llave="TIPDOC,NUMDOC" selectquery="TIPDOC,NUMDOC,AGT" CodigosGen="027,026" FechaProceso="FECDOC;TIPDOC" />
    </div>
    <div class="row">
        <div class="col-md-4">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboTIPDOC" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="cboTIPDOC_SelectedIndexChanged" AutoPostBack="true" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMDOC" MaxLength="8" runat="server" Width="250px" ReadOnly="true" Font-Size="9pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label19" Text="Fecha Proceso:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" Width="250px" TabIndex="3"></telerik:RadDatePicker>
        </div>
    </div>
    <div class="row">
        <div class="col-md-4">
            <asp:Label ID="Label3" Text="Tercero:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboAGT" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label5" Text="Banco:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboBCO_CODIGO" runat="server" AppendDataBoundItems="true" Width="250px" DataTextField="TAB_BCOS:BCO_CODIGO" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboGeneral_SelectedIndexChanged" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label9" Text="Linea Maritima:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboLNA__LNA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label4" Text="Ciudad:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCIUDAD" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Ciudad..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label6" Text="Centro Costo:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboCEN_COSTO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Ciudad..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="9pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label12" Text="Cta Banco :" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCOD_CUENTB__COD_CUENTA" runat="server" Width="250px" Font-Size="9pt">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label16" Text="Valor Real" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnVALORREAL" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label14" Text="Tasa negocia:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTASA" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label15" Text="Tasa IVA:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnTASAIVA" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt" OnTextChanged="XRtxnTASAIVA_TextChanged" AutoPostBack="true">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label7" Text="USD * TNegc." runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnTOTAL" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt" >
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label8" Text="Total CXP" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnTOTCXP" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label13" Text="Total CXC" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnTOTCXC" runat="server" Width="250px" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="." Font-Size="9pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label10" Text="Diferencia" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnDIFERENCIA" runat="server" Width="250px" NumberFormat-DecimalSeparator="." Font-Size="9pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-4">
            <asp:Label ID="Label11" Text="" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadButton ID="RdbCXC" runat="server" Text="Consultar obligaciones" Width="250px" OnClick="RdbCXC_Click" Font-Size="9pt"></telerik:RadButton>
        </div>
    </div>
    <div class="row">

    </div>
<%--    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="027,026" TipoDocument="TIPDOC:NUMDOC" CampXDefect="BLOQUEAR=0;ANULADO=0;CIT=613;FECHA=?D;DSCI=;TRC=;CNTR=;MONEDA=;CAUSAS=;RCL=;BL=;CODCAT=;FECHA_TASA=?D;TASA_LNA=0" CampXDefectcab="BLOQUEAR=0;CJA_CODIGO=;COD_CUENTA=;BANCO=;NO_TRAN=;FOR_TRAN=;ANULADO=0;SUCURSAL=;PREFIJO=;CANCELA=D;SUB_COSTO=;CURRENCY=TRM;FEC_CONSIG=?D" FechaProceso="FECDOC;TIPDOC"/>
    </div>--%>
    <div>
    <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>

    <telerik:RadWindowManager runat="server" VisibleStatusbar="False" PreserveClientState="false" Modal="True">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RadWdCXC" Opacity="100" Width="700" Height="600" >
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
                                    <telerik:RadGrid ID="RdQueryCXP" runat="server" AllowSorting="True" ShowFooter="True" AutoGenerateColumns="false" >
                                        <MasterTableView EditMode="InPlace" TableLayout="Auto" Font-Size="9pt">
                                            <Columns>
                                                <telerik:GridTemplateColumn HeaderText="Sel">
                                                    <ItemTemplate>
                                                        <telerik:RadCheckBox ID="SEL" Text="" UniqueName="SEL" runat="server" AutoPostBack ="false" ></telerik:RadCheckBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="30px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="DCTO">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="DCTO" runat="server" Text='<%# Bind("DOCUMENTO")%>' UniqueName="DOCUMENTO" DataField="DOCUMENTO" Width="50px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="OBLIGACION">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="OBLIGACION" runat="server" Text='<%# Bind("NUMERO_OBL")%>' UniqueName="NUMERO_OBL" DataField="NUMERO_OBL" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="LINEA">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="LNA" runat="server" Text='<%# Bind("LNA")%>' UniqueName="LNA" DataField="LNA" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="VALOR">
                                                    <ItemTemplate>
                                                        <telerik:RadNumericTextBox ID="VALOR" runat="server" Text='<%# Bind("VALOR")%>' UniqueName="VALOR" DataField="VALOR" NumberFormat-DecimalSeparator="," Width="100px" Font-Size="9pt"></telerik:RadNumericTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="USD">
                                                    <ItemTemplate>
                                                        <telerik:RadNumericTextBox ID="USD" runat="server" Text='<%# Bind("USD")%>' UniqueName="USD" DataField="USD" NumberFormat-DecimalSeparator="," Width="100px" Font-Size="9pt"></telerik:RadNumericTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="FILE">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="FILE" runat="server" Text='<%# Bind("FILE_NUM")%>' UniqueName="FILE_NUM" DataField="FILE_NUM" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="CUENTA">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="COD_CUENTA" runat="server" Text='<%# Bind("COD_CUENTA")%>' UniqueName="COD_CUENTA" DataField="COD_CUENTA" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label18" runat="server" Text="OBLIGACIONES POR COBRAR" BackColor="#dadac9"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="RdQueryCXC" runat="server" AllowSorting="True" ShowFooter="True" AutoGenerateColumns="false" >
                                        <MasterTableView EditMode="InPlace" TableLayout="Auto" Font-Size="9pt">
                                            <Columns>
                                                <telerik:GridTemplateColumn HeaderText="Sel">
                                                    <ItemTemplate>
                                                        <telerik:RadCheckBox ID="SEL" Text="" UniqueName="SEL" runat="server" AutoPostBack ="false"></telerik:RadCheckBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="30px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="DCTO">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="DCTO" runat="server" Text='<%# Bind("DOCUMENTO")%>' UniqueName="DOCUMENTO" DataField="DOCUMENTO" Width="50px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="OBLIGACION">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="OBLIGACION" runat="server" Text='<%# Bind("NUMERO_OBL")%>' UniqueName="NUMERO_OBL" DataField="NUMERO_OBL" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="LINEA">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="LNA" runat="server" Text='<%# Bind("LNA")%>' UniqueName="LNA" DataField="LNA" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="VALOR">
                                                    <ItemTemplate>
                                                        <telerik:RadNumericTextBox ID="VALOR" runat="server" Text='<%# Bind("VALOR")%>' UniqueName="VALOR" DataField="VALOR" NumberFormat-DecimalSeparator="," Width="100px" Font-Size="9pt"></telerik:RadNumericTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="USD">
                                                    <ItemTemplate>
                                                        <telerik:RadNumericTextBox ID="USD" runat="server" Text='<%# Bind("USD")%>' UniqueName="USD" DataField="USD" NumberFormat-DecimalSeparator="," Width="100px" Font-Size="9pt"></telerik:RadNumericTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="100px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="100px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="FILE">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="FILE" runat="server" Text='<%# Bind("FILE_NUM")%>' UniqueName="FILE_NUM" DataField="FILE_NUM" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="CUENTA">
                                                    <ItemTemplate>
                                                        <telerik:RadTextBox ID="COD_CUENTA" runat="server" Text='<%# Bind("COD_CUENTA")%>' UniqueName="COD_CUENTA" DataField="COD_CUENTA" Width="70px" Font-Size="9pt"></telerik:RadTextBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle BackColor="#00869E" ForeColor="White" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="70px" Font-Size="9pt" />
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
    <div>
        <asp:Panel Height="15px" runat="server"></asp:Panel>
    </div>
    <div>
        <asp:Button ID="AdicReg" runat="server" Text="Adicionar Registro" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="AdicReg_Click" BorderWidth="0px" />
        <asp:Button ID="btnGrabar" runat="server" Text="Grabar / Actualizar" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="btnGrabar_Click" BorderWidth="0px" />
    </div>         
    <div>
        <asp:Panel Height="15px" runat="server"></asp:Panel>
    </div>        
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
            <asp:GridView runat="server" ID="RdIngPago" AutoGenerateColumns="False" DataKeyNames="COD_BANCO" CellPadding="4" ForeColor="#333333" GridLines="None" PagerStyle-Wrap="False" BorderStyle="None" BorderWidth="0px" OnPreRender="RdIngPago_PreRender">
                <EditRowStyle BackColor="#7C6F57" />
                <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Height="22px" Font-Names="verdana"  HorizontalAlign="Center" Font-Bold="False"/>
                <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle HorizontalAlign="Right" Height="25px" BackColor="#E3EAEB" BorderStyle="None" BorderWidth="0px" />
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                     <asp:TemplateField HeaderText="Banco a Trasnferir" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="9pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:DropDownList ID="drpBanco" runat="server" Width="370px" OnInit="drpBanco_Init" OnSelectedIndexChanged="drpBanco_SelectedIndexChanged" AutoPostBack="true" Height="25px"></asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Cuenta Bco" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="9pt" ItemStyle-HorizontalAlign="Right" >
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtCtaBanco" Text='<%# Eval("NUMERO")%>'  Width="200px" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Valor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="9pt" ItemStyle-HorizontalAlign="Right" >
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="Abonocop" Text='<%# Eval("VALOR", "{0:#,##0.00}")%>'  Width="150px" OnTextChanged="Abonocop_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                 </Columns>
                <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#F8FAFA" />
                <SortedAscendingHeaderStyle BackColor="#246B61" />
                <SortedDescendingCellStyle BackColor="#D4DFE1" />
                <SortedDescendingHeaderStyle BackColor="#15524A" />
            </asp:GridView>
            </ContentTemplate>
            <Triggers>
               <asp:AsyncPostBackTrigger ControlID="AdicReg" EventName="Click" />
           </Triggers>
        </asp:UpdatePanel>
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>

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
    </div>
</asp:Content>

