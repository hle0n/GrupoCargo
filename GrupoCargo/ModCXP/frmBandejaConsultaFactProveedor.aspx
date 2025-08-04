<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmBandejaConsultaFactProveedor.aspx.cs" Inherits="GrupoCargo.ModCXP.frmBandejaConsultaFactProveedor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .container{
            max-width:98% !important;
        }
    </style>
    <script type="text/javascript">
         function openRadWindow() {
             var radwindow = $find('<%=RadWindow1.ClientID %>');
             radwindow.show();
         }
         function closeWin() {
             var Wradwindow = $find('<%=RadWindow1.ClientID %>');
           <%-- var btnsalir = $find('<%=BtnGenerar.ClientID %>');--%>

             btnsalir.click();
             Wradwindow.close();
         }
    </script>
</asp:Content>
<asp:Content ID="BandejaFacProvee" ContentPlaceHolderID="MainContent" runat="server">
   <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server">
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false"  EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" InitialBehaviors="Maximize" >
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
   <div>
       <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Consulta Facturas de Proveedores" CodigosGen="" />
   </div>
    <div class="row">
        <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
            EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
        </telerik:RadNotification>
        <asp:HiddenField ID="hdfNota" runat="server" />
        <div class="col-md-2 col-md-offset-1">
            <asp:Label ID="lblDocumento" runat="server" Text="DOCUMENTO"></asp:Label>
           <telerik:RadTextBox runat="server" ID="txtDOCUMENTO" Width="100%"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="lblNUMERO_CPB" Text="NUMERO_CPB" runat="server"></asp:Label>
           <telerik:RadTextBox runat="server" ID="txtFACTURA" Width="100%"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="lblTERCERO" runat="server" Text="TERCERO"></asp:Label>
           <telerik:RadTextBox runat="server" ID="txtTERCERO" Width="100%"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="lblFACTPROVEE" runat="server" Text="NUMERO DE FACTURA"></asp:Label>
           <telerik:RadTextBox runat="server" ID="txtFACTPROVEE" Width="100%"></telerik:RadTextBox>
        </div>
        <div class="col-md-2">
            <asp:Label ID="lblFECHA" Text="FECHA" runat="server"></asp:Label>
           <asp:TextBox ID="txtFECHA" runat="server" CssClass="form-control" Width="100%" TextMode="Date">
             </asp:TextBox>
        </div>       
    </div>
    <div class="row" style="margin-top: 20px">
            <div class="col-md-4" style="align-content: center">
            </div>
            <div class="col-md-4" style="align-content: center">
                <asp:Button ID="btnConsultar" runat="server" CssClass="btn btn-primary" Text="Consultar" Width="100%" OnClick="btnConsultar_Click" />
            </div>
            <div class="col-md-4" style="align-content: center">
            </div>
        </div>
    <div class="row">
            <div class="col-md-2" style="align-content: flex-start">
            <asp:ImageButton ID="Imbexcel" ImageUrl="~/Images/DsExcel.png" OnClick="Imbexcel_Click" runat="server"/>
            </div>
        </div>
     <div class="row" style="margin-top: 20px">
           <telerik:RadGrid ID="radGridBandejaFacProvee" runat="server" VirtualItemCount="10"
                OnNeedDataSource="radGridBandejaFacProvee_NeedDataSource"
                OnItemCommand="radGridBandejaFacProvee_ItemCommand"
                OnDeleteCommand="radGridBandejaFacProvee_DeleteCommand"
                AllowSorting="True"
                AllowPaging="True"
                Width="110%"
                AllowFilteringByColumn="True"
                AutoGenerateColumns="false">
                <GroupingSettings CaseSensitive="false" />
                <ExportSettings Excel-Format="Biff" IgnorePaging="true"></ExportSettings>
                <ClientSettings>                    
                    <Scrolling AllowScroll="true"  UseStaticHeaders="true"/>
                </ClientSettings>
                <MasterTableView AllowMultiColumnSorting="True"
                    DataKeyNames="DOCUMENTO,NUMERO_CPB,NUMERO_FAC"
                    EditFormSettings-EditColumn-AutoPostBackOnFilter="true"
                    ShowFooter="true"
                    CommandItemStyle-HorizontalAlign="Right"
                    EditMode="InPlace"
                    HorizontalAlign="Center"
                    Width="100%"
                    CommandItemSettings-AddNewRecordText="Agregar"
                    CommandItemSettings-RefreshText="Actualizar"
                    NoDetailRecordsText="No hay registros para mostrar."
                    NoMasterRecordsText="No hay registros para mostrar." CommandItemSettings-ExportToExcelText="Exportar a Excel" CommandItemSettings-ShowExportToExcelButton="true">
                    <Columns>
                        <telerik:GridButtonColumn HeaderStyle-Width="30px" UniqueName="btnBuscar" ItemStyle-Width="30px" ItemStyle-Height="30px" HeaderTooltip="Consultar"
                            HeaderStyle-Height="20px" FooterStyle-Height="20px"
                            ImageUrl="../Images/buscar.png"
                            ButtonType="ImageButton" Resizable="true"
                            CommandName="VerFactura">
                            <ItemStyle Width="20px" Height="20px" />
                        </telerik:GridButtonColumn>
                        <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Delete" FilterControlAltText="Filter DeleteColumn column" HeaderStyle-Width="30px" ItemStyle-Width="30px" FooterStyle-Width="30px"
                            Text="Eliminar" UniqueName="DeleteColumn" ImageUrl="~/Images/caneca.png" ConfirmText="Desea eliminar el registro?" Resizable="false">
                            <HeaderStyle CssClass="rgHeader ButtonColumnHeader"></HeaderStyle>
                            <ItemStyle CssClass="ButtonColumn" />
                        </telerik:GridButtonColumn>
                        <telerik:GridBoundColumn DataField="DOCUMENTO" HeaderText="DOCUMENTO" ItemStyle-Font-Size="Small" HeaderStyle-Width="150px" ItemStyle-Width="150px" FooterStyle-Width="150px" AutoPostBackOnFilter="true" UniqueName="DOCUMENTO" FilterControlWidth="100px"  Aggregate="Count" FooterText="Total: "/>              
                        <telerik:GridBoundColumn DataField="NUMERO_CPB" HeaderText="NUMERO_CPB" ItemStyle-Font-Size="Small" HeaderStyle-Width="100px" ItemStyle-Width="100px" FooterStyle-Width="100px" AutoPostBackOnFilter="true" UniqueName="NUM_FAC" FilterControlWidth="30px" />
                        <telerik:GridBoundColumn DataField="FECH_FAC" HeaderText="FECH_FAC" ItemStyle-Font-Size="Small" HeaderStyle-Width="100px" ItemStyle-Width="100px" FooterStyle-Width="100px" AutoPostBackOnFilter="true" UniqueName="FECH_FAC" FilterControlWidth="30px" />
                        <telerik:GridBoundColumn DataField="LNA" HeaderText="LINEA" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="80px" FooterStyle-Width="80px" AutoPostBackOnFilter="true" UniqueName="LNA" FilterControlWidth="30px" />
                        <telerik:GridBoundColumn DataField="NUMERO_FAC" HeaderText="NUMERO_FAC" ItemStyle-Font-Size="Small" HeaderStyle-Width="100px" ItemStyle-Width="100px" FooterStyle-Width="100px" AutoPostBackOnFilter="true" UniqueName="NUMERO_FAC" FilterControlWidth="60px" />
                        <telerik:GridBoundColumn DataField="TERCERO" HeaderText="TERCERO" ItemStyle-Font-Size="Small" HeaderStyle-Width="250px" ItemStyle-Width="250px" FooterStyle-Width="250px" AutoPostBackOnFilter="true" UniqueName="TERCERO" FilterControlWidth="170px" />
                        <telerik:GridBoundColumn DataField="VALOR" HeaderText="VALOR" ItemStyle-Font-Size="Small" HeaderStyle-Width="100px" ItemStyle-Width="100px" FooterStyle-Width="100px" AutoPostBackOnFilter="true" UniqueName="VALOR" FilterControlWidth="50px" DataFormatString="{0:C0}"/>
                        <telerik:GridBoundColumn DataField="NUM_ITEM" HeaderText="NUM_ITEM" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="NUM_ITEM" FilterControlWidth="80px" />
                        <telerik:GridBoundColumn DataField="CIUDAD" HeaderText="CIUDAD" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="CIUDAD" FilterControlWidth="80px" />    
                        <telerik:GridBoundColumn DataField="FECH_VEN" HeaderText="FECH_VEN" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="FECH_VEN" FilterControlWidth="80px" />
                        <telerik:GridBoundColumn DataField="ESTADO" HeaderText="ESTADO" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="ESTADO" FilterControlWidth="80px" />
                        <telerik:GridBoundColumn DataField="NOMBRE" HeaderText="RESPONSABLE APROBACIÓN" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="NOMBRE" FilterControlWidth="80px" />  
                        <telerik:GridBoundColumn DataField="SALDO" HeaderText="SALDO" ItemStyle-Font-Size="Small" HeaderStyle-Width="80px" ItemStyle-Width="100px" FooterStyle-Width="200px" AutoPostBackOnFilter="true" UniqueName="SALDO" FilterControlWidth="80px" />   
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
     <script type="text/javascript">
         function openInNewTab() {
             window.document.forms[0].target = '_blank';
             setTimeout(function () { window.document.forms[0].target = ''; }, 0);
         }
</script>
</asp:Content>
