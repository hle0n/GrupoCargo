<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_AnticipoEsquema.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_AnticipoEsquema" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
    </telerik:RadNotification>

    <asp:HiddenField ID="laEmpresa" runat="server" Value="" />
    <asp:HiddenField ID="CodCta" runat="server" Value="" />
    <asp:HiddenField ID="CodTercero" runat="server" Value="" />
    <asp:HiddenField ID="Codlna" runat="server" Value="" />
    <asp:HiddenField ID="CCosto" runat="server" Value="" />

    <h3 class="encabezado" style="background-color:cornsilk; border-block-color:darkgoldenrod;height:45px;margin-left:10px;">
        <asp:Label ID="lblTitulo" runat="server" Text="Recibos de Caja - ANTICIPO Y ESQUEMAS"></asp:Label>
    </h3>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="lblFechaProceso" Text="Fecha proceso" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadDatePicker ID="rdpFechaProceso" runat="server" Width="250px"></telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lbllinea" Text="Línea" runat="server"  Width="150px">
            </asp:Label>
            <telerik:RadComboBox runat="server" ID="cbolinea" Width="250px" EnableLoadOnDemand="true" MarkFirstMatch="true" DropDownWidth="250px"  OnItemsRequested="cbolinea_ItemsRequested"
                EmptyMessage="Seleccione la línea" >
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="lblCliente" Text="Cliente" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadComboBox runat="server" ID="cboCliente" Width="250px" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Digite el cliente"
                DropDownWidth="450px" OnItemsRequested="cboCliente_ItemsRequested" >
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="lblBanco" Text="Banco" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadComboBox runat="server" ID="cboBanco" Width="250px" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Digite el banco"
                OnItemsRequested="cboBanco_ItemsRequested" OnSelectedIndexChanged="cboBanco_SelectedIndexChanged" DropDownAutoWidth="Enabled">
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="lblPuerto" Text="Puerto factura" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadComboBox runat="server" ID="cboPuerto" Width="250px" EnableLoadOnDemand="true" MarkFirstMatch="true" DropDownAutoWidth="Enabled"
                EmptyMessage="Digite el puerto" Filter="Contains" OnItemsRequested="cboPuerto_ItemsRequested" >
            </telerik:RadComboBox>
        </div>
       
        <div class="col-md-3">
            <asp:Label ID="Label20" Text="RteFte:" runat="server" Width="150px"></asp:Label>
            <telerik:RadComboBox ID="cboRTEFTE" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true"  EmptyMessage="Seleccione..." ItemType="input" DropDownWidth="300" Font-Size="8pt" >
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="lblmoneda" Text="Moneda" runat="server" Width="150px">
            </asp:Label>
            <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="cbomoneda" Width="250px"
                DropDownWidth="260px" EmptyMessage="Digite la moneda" AutoPostBack="true" OnSelectedIndexChanged="cbomoneda_SelectedIndexChanged"
                Filter="Contains" OnItemsRequested="cbomoneda_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label19" Text="Tasa:" runat="server" Width="150px"></asp:Label>
            <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" OnItemsRequested ="cboTASA_ItemsRequested" EmptyMessage="Seleccione..." >
            </telerik:RadComboBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="lblDeposito" Text="Valor Deposito" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadNumericTextBox ID="txtDeposito" runat="server" CssClass="form-control" Width="250px" Type="Number" EmptyMessage="0.0">
                <EnabledStyle HorizontalAlign="Right" />
                <NumberFormat DecimalDigits="2" />
            </telerik:RadNumericTextBox>
        </div> 
        <div class="col-md-3">
            <asp:Label ID="lblDiferenciaTotal" Text="Diferencia" runat="server" CssClass="text-left" Width="150px"></asp:Label>
            <telerik:RadNumericTextBox runat="server" ID="txtDiferenciaTotal" Value="0" Width="250px"></telerik:RadNumericTextBox>
        </div>        
    </div>  
    <div >
        <asp:Panel runat="server" Height="15px"></asp:Panel>            
    </div>
    <div class="row ">
        <div class="col-md-3">
            <asp:Button ID="AdicReg" runat="server" Text="Adicionar Registro" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="AdicReg_Click" BorderWidth="0px" />
        </div>
        <div class="col-md-3">
            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Pantalla" BackColor="#00869E" Width="200pt" Height="25px" ForeColor="White" OnClick="btnLimpiar_Click" BorderWidth="0px" />
        </div>
    </div>

    <div >
        <asp:Panel runat="server" Height="15px"></asp:Panel>            
    </div>
    <div>
        <asp:GridView runat="server" ID="RdCartera" AutoGenerateColumns="False" DataKeyNames="NUM_ITEM" CellPadding="4" ForeColor="#333333" GridLines="None">
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="8pt" Font-Names="verdana"  HorizontalAlign="Center"/>
            <RowStyle HorizontalAlign="Right" />
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:ButtonField CommandName="Eliminar" Text="Borrar" ItemStyle-ForeColor="Red" ImageUrl="~/Images/ball_redS.gif">
                </asp:ButtonField>
                <asp:TemplateField HeaderText="CIT" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <asp:TextBox ID="txtCIT" runat="server" Text='<%# Eval("CIT")%>'  CssClass="form-control" onkeyup = "SetEmpCIT(this)" Font-Size="8pt"  Width="300px" ></asp:TextBox>
                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaCIT"
                            MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                            TargetControlID="txtCIT" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                    <asp:TemplateField HeaderText="No File" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <asp:TextBox ID="txtFile" runat="server" Text='<%# Eval("FILE_NUM")%>'  CssClass="form-control" onkeyup = "SetEmpFile(this)" Font-Size="8pt"  Width="150px" ></asp:TextBox>
                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" runat="server" ServicePath="~/WSConsultaDatos/ConsultaDatos.asmx" ServiceMethod="ConsultaFile"
                            MinimumPrefixLength="2" CompletionInterval="100" EnableCaching="true" CompletionSetCount="10" ValidateRequestMode="Inherit" UseContextKey = "true"
                            TargetControlID="txtFile" FirstRowSelected="false" ></ajaxToolkit:AutoCompleteExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Valor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" > 
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtValor" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Width="150px" Font-Size="8pt" style=" user-select:text; text-align: right" 
                            OnTextChanged="txtValor_TextChanged" AutoPostBack="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="NUM_ITEM" HeaderText="No" HeaderStyle-Width="30px"/>
            </Columns>
        </asp:GridView>
    </div>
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
    <div>
        <asp:Button ID="btnGrabar" runat="server" Text="Grabar / Actualizar" BackColor="#00869E" Width="200pt" Height="28pt" ForeColor="White" OnClick="btnGrabar_Click" />
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="false"></telerik:ReportViewer>
    </div>
</asp:Content>
