<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmMovContable.aspx.cs" Inherits="GrupoCargo.ModContab.frmMovContable" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="encabezado">
        <asp:Label ID="lblTitulo" runat="server" Text="Movimiento Contable"></asp:Label>
    </h3>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>
    <telerik:RadNotification ID="RadNotification1" runat="server" Position="Center" AutoCloseDelay="5000"></telerik:RadNotification>
    <asp:HiddenField ID="laEmpresa" runat="server" Value="" />
    <asp:HiddenField ID="CodCta" runat="server" Value="" />
    <asp:HiddenField ID="CodTercero" runat="server" Value="" />
    <asp:HiddenField ID="Codlna" runat="server" Value="" />
    <asp:HiddenField ID="CCosto" runat="server" Value="" />
    <div class="row" runat="server">
        <div class="col-md-3" runat="server">
            <asp:TableCell Height="22pt">
                <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="100px" Font-Size="8pt"></asp:Label>
            </asp:TableCell>
            <asp:TableCell Height="22pt">
                <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" Width="250px" TabIndex="3"></telerik:RadDatePicker>
            </asp:TableCell>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDOCUMENTO_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboDOCUMENTO_SelectedIndexChanged" Font-Size ="8pt">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_CPB" MaxLength="8" runat="server" Width="250px" Font-Size ="8pt" AutoPostBack="true" OnTextChanged="RtxtNUMERO_CPB_TextChanged">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Tercero:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadComboBox ID="XcboTERCERO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="XcboTERCERO_ItemsRequested" Font-Size ="8pt" >
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row" runat="server">
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Concepto:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadComboBox ID="cboMGE_CONCPB" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size ="8pt" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Debitos:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnDEBITO" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Creditos:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtxnCREDITO" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Diferencia:" runat="server" Width="100px" Font-Size ="8pt">
            </asp:Label>
            <telerik:RadNumericTextBox ID="XRtDiferencia" runat="server" Width="250px" NumberFormat-DecimalSeparator="," Font-Size ="8pt" >
            </telerik:RadNumericTextBox>
        </div>
    </div>
    <asp:Panel runat="server" Height="20px"></asp:Panel>
    <div class="row ">
        <asp:Button ID="AdicReg" runat="server" Text="Adicionar Registro" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="AdicReg_Click" BorderWidth="0px" />
        <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Pantalla" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="btnLimpiar_Click" BorderWidth="0px" />
    </div>
    <div>

        <asp:Panel runat="server" Height="20px"></asp:Panel>
            <asp:GridView runat="server" ID="DetalleMov" AutoGenerateColumns="False" DataKeyNames="NUM_ITEM" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="DetalleMov_RowCommand" OnRowDataBound="DetalleMov_RowDataBound" >
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="8pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <Columns>
                    <asp:ButtonField CommandName="Eliminar" Text="Borrar" ItemStyle-ForeColor="Red">
                    </asp:ButtonField>
                    <asp:TemplateField HeaderText="Cuenta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCuenta" runat="server" Text='<%# Eval("COD_CUENTA")%>'  CssClass="form-control" onkeyup = "SetEmpCuenta(this)" Font-Size="8pt" Width="150px"
                                 OnTextChanged="txtCuenta_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaCuentas"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtCuenta" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" HeaderStyle-Width="70px" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtConcepto" Text='<%# Eval("MDE_CONCEP")%>' Width="250px"  CssClass="form-control" Font-Size="8pt" MaxLength="60"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tercero" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtTercero" runat="server" Text='<%# Eval("TERCERO")%>'  CssClass="form-control" onkeyup = "SetEmpTerceros(this)" Font-Size="8pt"  Width="150px"
                                 OnTextChanged="txtTercero_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaTerceros"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtTercero" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="linea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtLinea" runat="server" Text='<%# Eval("LNA")%>'  CssClass="form-control" onkeyup = "SetEmpLinea(this)" Font-Size="8pt"  Width="150px" OnTextChanged="txtLinea_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaLinea"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtLinea" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CCosto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCCosto" runat="server" Text='<%# Eval("CEN_COSTO")%>'  CssClass="form-control" onkeyup = "SetEmpCCosto(this)" Font-Size="8pt"  Width="150px" OnTextChanged="txtCCosto_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaCCosto"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtCCosto" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SCosto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtSCosto" runat="server" Text='<%# Eval("SUB_COSTO")%>'  CssClass="form-control" onkeyup = "SetEmpSCosto(this)" Font-Size="8pt" Width="150px" ></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaSCosto"
                                MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtSCosto" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CIT" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCIT" runat="server" Text='<%# Eval("CIT")%>'  CssClass="form-control" onkeyup = "SetEmpCIT(this)" Font-Size="8pt"  Width="100px" ></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaCIT"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtCIT" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="No File" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtFile" runat="server" Text='<%# Eval("FILE_NUM")%>'  CssClass="form-control" onkeyup = "SetEmpFile(this)" Font-Size="8pt"  Width="100px" ></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaFile"
                                MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtFile" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DctoRef" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDctoRef" runat="server" Text='<%# Eval("MDE_DOCRE1")%>'  CssClass="form-control" onkeyup = "SetEmpDctoRef(this)" Font-Size="8pt"  Width="180px" OnTextChanged="txtDctoRef_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaDctoRef"
                                MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtDctoRef" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ref2" ItemStyle-Font-Names="verdana" HeaderStyle-Width="50px" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtCDctoRef2" Text='<%# Eval("MDE_DOCRE2")%>'  Width="70px"  CssClass="form-control" Height="28px"  Font-Size="8pt" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="D/C" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:DropDownList ID="txtDC" runat="server" Text='<%# Eval("MDE_TMVTO")%>'  CssClass="form-control" Font-Size="8pt"  Width="100px" OnSelectedIndexChanged="txtDC_TextChanged" AutoPostBack="true">
                                  <asp:ListItem Selected="True" Value="">Seleccione...</asp:ListItem>
                                  <asp:ListItem Value="C">Crédito</asp:ListItem>
                                  <asp:ListItem Value="D">Débito</asp:ListItem>
                            </asp:DropDownList>
                            <%--<asp:TextBox ID="txtDC" runat="server" Text='<%# Eval("MDE_TMVTO")%>'  CssClass="form-control" onkeyup = "SetEmpDC(this)" Font-Size="8pt"  Width="100px" ></asp:TextBox>--%>
<%--                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaDevCre"
                                MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                                TargetControlID="txtDC" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Valor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" > 
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtValor" Text='<%# Eval("MDE_VALOR", "{0:N2}")%>' Width="150px" Height="28px" Font-Size="8pt" style=" user-select:text; text-align: right" 
                                OnTextChanged="txtValor_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="NUM_ITEM" HeaderText="No" HeaderStyle-Width="30px"/>
               </Columns>
           </asp:GridView>
        </div>
		 
		<telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false"  EnableViewState="false">
			<Windows>
				<telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" Width="1350px" Height="600px">
				</telerik:RadWindow>
			</Windows>
		</telerik:RadWindowManager>

    <script type = "text/javascript">
        function SetEmpCuenta(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtCuenta', 'AutoCompleteExtender1');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpTerceros(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtTercero', 'AutoCompleteExtender2');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpLinea(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtLinea', 'AutoCompleteExtender3');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpCCosto(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtCCosto', 'AutoCompleteExtender4');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpCIT(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtCIT', 'AutoCompleteExtender5');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpFile(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtFile', 'AutoCompleteExtender6');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

        function SetEmpDctoRef(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var cadena = $get("<%=laEmpresa.ClientID%>").value + "-" + $get("<%=CodCta.ClientID%>").value + "-" + $get("<%=CodTercero.ClientID%>").value + "-" + $get("<%=Codlna.ClientID%>").value;
            var nameobj = elobjeto.replace('txtDctoRef', 'AutoCompleteExtender7');
            $find(nameobj).set_contextKey(cadena);
        }

        function SetEmpSCosto(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var cadena = $get("<%=laEmpresa.ClientID%>").value + "-" + $get("<%=CCosto.ClientID%>").value;
            var nameobj = elobjeto.replace('txtSCosto', 'AutoCompleteExtender8');
            $find(nameobj).set_contextKey(cadena);
        }

        function SetEmpDC(objref) {

            var row = objref.parentNode;
            const elobjeto = objref.id;
            var nameobj = elobjeto.replace('txtDC', 'AutoCompleteExtender9');
            $find(nameobj).set_contextKey($get("<%=laEmpresa.ClientID%>").value);
        }

    </script>
            </ContentTemplate>
<%--            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="txtValor" EventName="TextChanged" />
                <asp:AsyncPostBackTrigger ControlID="txtCCosto" EventName="TextChanged" />
                <asp:AsyncPostBackTrigger ControlID="txtLinea" EventName="TextChanged" />
            </Triggers>--%>
    </asp:UpdatePanel>
        <div>
            <asp:Button ID="btnGrabar" runat="server" Text="Grabar / Actualizar" BackColor="#00869E" Width="200pt" Height="28pt" ForeColor="White" OnClick="btnGrabar_Click" />
            <telerik:RadImageButton ID="RdPrinter" runat="server" Image-Url="~/Images/prinreport.png" Height="28pt" Width="28pt" Image-Sizing="Stretch" OnClick="RdPrinter_Click" ></telerik:RadImageButton>
         </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="false"></telerik:ReportViewer>
    </div>
</asp:Content>
