<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmVisitas.aspx.cs" Inherits="GrupoCargo.ModComercial.frmVisitas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .space-between {
            margin-top: 15px;
        }

        .add {
            border-color:#007B7D;
            background-color: #007B7D;
            color: white;            
        }
        .add:hover {
            background-color: #005F5F;
        }
        .rwCommandButton {
            width: 150px; 
            height: 150px;
            font-size: 150px; 
            font-weight:bold;
            background-size: contain; 
        }
        .rwTitleBar{
            height:40px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="LBLTITULO" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="REGISTRO NUEVOS CLIENTES"></asp:Label><%--</td>--%>
    </asp:Panel>

    <asp:Button runat="server" ID="btnAgregarCliente" CssClass="btn btn-primary space-between add" Text="Agregar empresa" OnClick="btnAgregarCliente_Click" />

    <telerik:RadGrid ID="RdEmpresas" runat="server" OnNeedDataSource="RdEmpresas_NeedDataSource" AutoGenerateColumns="false" PageSize="10" AllowFilteringByColumn="true" 
        OnItemCommand="RdEmpresas_ItemCommand" AllowPaging="true" ClientSettings-Selecting-AllowRowSelect="true" >
        <GroupingSettings CaseSensitive="false" />
        <MasterTableView DataKeyNames="IdCuenta">
            <Columns>                
                <telerik:GridBoundColumn DataField="IdCuenta" HeaderText="IdCuenta" Visible="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="NombreCuenta" HeaderText="Empresa" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Nit" HeaderText="Nit" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="EMail" HeaderText="Email1" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="EMailAlternativo" HeaderText="Email2" AllowFiltering="false"></telerik:GridBoundColumn>              
                <telerik:GridBoundColumn DataField="Telefono" HeaderText="Teléfono" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Direccion" HeaderText="Dirección" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Comercial" HeaderText="Comercial" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
<%--                <telerik:GridTemplateColumn>
                    <ItemTemplate>
                        <telerik:RadComboBox ID="cboComercial" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboComercial_ItemsRequested" OnSelectedIndexChanged="cboComercial_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>--%>
                <telerik:GridButtonColumn ButtonType="ImageButton" HeaderText="Contacto" ImageUrl="~\Images\plus.png" CommandName="AgregarContacto"></telerik:GridButtonColumn>
                <telerik:GridButtonColumn ButtonType="ImageButton" HeaderText="Visita" ImageUrl="~\Images\plus.png" CommandName="AgregarVisita"></telerik:GridButtonColumn>
                <telerik:GridButtonColumn ButtonType="ImageButton" HeaderText="Editar" ImageUrl="~\Images\editar.png" Visible="true" CommandName="EditarVisita"></telerik:GridButtonColumn>
                <telerik:GridButtonColumn ButtonType="ImageButton" HeaderText="Eliminar" ImageUrl="~\Images\ImagesOLD\caneca.png" CommandName="EliminarRegistro" ConfirmText="¿Estás seguro de que deseas eliminar este registro?"
                     ConfirmDialogType="RadWindow" Visible="false"></telerik:GridButtonColumn>
                
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Title="" Behaviors="Default" OnClientClose="closeWin" CssClass="rwCloseButton" Height="730px" Width="1215px">
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <script>

        function openRadWindow() {
            var radwindow = $find('<%=RadWindow1.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadWindow1.ClientID %>');
            var radGrid = $find('<%= RdEmpresas.ClientID %>');
            radGrid.get_masterTableView().rebind();
            Wradwindow.close();
        }

        function onFilter(event) {
            var input = event.target;
            input.value = input.value.toLowerCase();
        }

    </script>

            
</asp:Content>

