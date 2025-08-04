<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmCntrOperaciones.aspx.cs"  Inherits="GrupoCargo.ModLogi.frmCntrOperaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Reporte operaciones" CodigosGen="" />
    </div>

    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div class="row">
        <div class="col-md-4">
            <label for="FcInicial" style="font: bold">Fecha Inicial</label>
            <telerik:RadDatePicker ID="FcInicial" runat="server"
                CssClass="form-control"
                Width="250px"
                DateInput-EmptyMessage="Select a date..."
                Calendar-Skin="Metro">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-4" style="margin-bottom: 10px">
            <label for="FcFinal" style="font: bold">Fecha Final</label>
            <telerik:RadDatePicker ID="FcFinal" runat="server"
                CssClass="form-control"
                Width="250px"
                DateInput-EmptyMessage="Select a date..."
                Calendar-Skin="Metro">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-4" style="margin-bottom: 10px">           
            <asp:Button runat="server" ID="btn_filtrar" OnClick="btn_filtrar_Click" CssClass="btn btn-primary" Text="Filtrar por fechas" />
        </div>
    </div>
    <div style="text-align: right;">
        <asp:ImageButton ID="btnExport" runat="server" ImageUrl="~/Images/Excel_xls.jpg" Width="40px" Height="40px" OnClick="btnExport_Click" />
    </div>
    <telerik:RadGrid ID="RdContenedores" runat="server" OnNeedDataSource="RdContenedores_NeedDataSource" AutoGenerateColumns="false" PageSize="15" AllowFilteringByColumn="true" 
        AllowPaging="true">
        <MasterTableView>
            <Columns>
                <telerik:GridBoundColumn DataField="Codigo" HeaderText="Codigo" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Tercero" HeaderText="Tercero" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Origen" HeaderText="Origen" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Destino" HeaderText="Destino" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="FechaCreacion" HeaderText="Fecha Creacion" AllowFiltering="true"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="BlMaster" HeaderText="BlMaster" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="BlHijo" HeaderText="BlHijo" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="DiasLibres" HeaderText="Dias Libres" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Contenedor" HeaderText="Contenedor" AllowFiltering="true" CurrentFilterFunction="Contains" AutoPostBackOnFilter="true" ShowFilterIcon="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="TamanoCntr" HeaderText="TamanoCntr" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Paquetes" HeaderText="Paquetes" AllowFiltering="false"></telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Sello" HeaderText="Sello" AllowFiltering="false"></telerik:GridBoundColumn>
            </Columns>
        </MasterTableView>

    </telerik:RadGrid>
 </asp:Content>