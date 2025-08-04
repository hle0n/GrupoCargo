<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmCargaFacturados.aspx.cs" Inherits="GrupoCargo.ModLogi.frmCargaFacturados" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div>
    <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Cargar Facturados desde Excel" CodigosGen="" />
</div>

<telerik:RadNotification ID="RadNotificacionMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true" EnableShadow="true" Position="Center" >
</telerik:RadNotification>
    <asp:HiddenField ID="hdfNombreArchivo" runat="server" />
    <asp:HiddenField ID="hdfRuta" runat="server"/>
    <asp:HiddenField ID="hdfHojaExcel" runat="server" />
    <asp:HiddenField ID="hdfAbrirGrid" runat="server"/>
<div class="form-group col-md-12">
     <asp:Table CssClass="table table-striped" runat="server">
         <asp:TableRow>
             <asp:TableCell>
                 <asp:Label ID="Label1" runat="server" Text="Buscar Archivo Excel:" Font-Size="10px"></asp:Label>
             </asp:TableCell>
             <asp:TableCell>
                <asp:FileUpload ID="FileUploadControl" runat="server" Font-Size="10px">
                </asp:FileUpload>
             </asp:TableCell>
             <asp:TableCell>
                 <asp:Button ID="BtnEnviar" runat="server" Font-Size="10px" Text="Cargar informacion" OnClick="BtnEnviar_Click" ButtonType="SkinnedButton" Width="240px" BackColor="#00869E" ForeColor="White"/>
             </asp:TableCell>
         </asp:TableRow>
     </asp:Table>
</div>
<div>
    <telerik:RadLabel runat="server" ID="Txtmessg" Text="" Font-Names="Tahoma" Font-Size="14px"></telerik:RadLabel>
</div>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager" runat="server" EnableShadow="true" DestroyOnClose="false" VisibleOnPageLoad="false" EnableViewState="false" Width="100%" Height="300px">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow" runat="server" ShowContentDuringLoad="false" Width="1200px"
                Height="600" Title="Emails" Behaviors="Default">
                <ContentTemplate>
                    <div class="row" id="encabezado" style="margin: 10px; width: 90%; display:flex; justify-content:center; align-items:center;">
                        <telerik:RadComboBox ID="ListaHojas" runat="server" AutoPostBack="true" AppendDataBoundItems="True" Width="50%" EnableLoadOnDemand="True" EmptyMessage="Seleccione..." OnSelectedIndexChanged="ListaHojas_SelectedIndexChanged"></telerik:RadComboBox>
                    </div>                   
                    <telerik:RadGrid ID="RadGrid1" runat="server" CellSpacing="0" Width="90%" CssClass="griddatos"
                        GridLines="None" AutoGenerateColumns="true"
                        OnNeedDataSource="RadGrid1_NeedDataSource1">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ClientSettings>
                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                        </ClientSettings>
                        <MasterTableView>
                        </MasterTableView>
                    </telerik:RadGrid>
                    <div class="row" style="margin: 10px; width: 90%; display:flex; justify-content:center; align-items:center;">
                        <div class="col-md-3">
                            <asp:Button ID="CargarDatos" runat="server" Text="Cargar Datos" OnClick="btnCargarDatos_Click" CssClass="btn btn-lg btn-primary btn-block" />
                        </div>
                    </div>
                </ContentTemplate>
            </telerik:RadWindow>
        </Windows>
    </telerik:RadWindowManager>
    <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RadWindow.ClientID %>');
            radwindow.show();
        }
    </script>
</asp:Content>
