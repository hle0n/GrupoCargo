<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_ReportContab.aspx.cs" Inherits="GrupoCargo.Reportes.ModContab.frm_ReportContab" %>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="CONSULTAR E IMPRIMIR DOCUMENTOS DE CONTABILIDAD" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <div class="row">
        <div class="col-md-2">
            <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Vertical">
                <asp:ListItem Value="1">Movimiento Contable</asp:ListItem>
                <asp:ListItem Selected="True" Value="2">Libro Auxiliar Detallado</asp:ListItem>
                <asp:ListItem Value="3">Balance de Prueba</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="col-md-2">
            <asp:Table CssClass="table table-striped" runat="server">
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label4" Text="Documento:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboDOCUMENTO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label6" Text="Numero:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadTextBox ID="RtxtNUM_FAC" MaxLength="8" runat="server" Width="200px" Font-Size="8pt">
                        </telerik:RadTextBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label1" Text="Tercero:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboTercero" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label3" Text="Fecha Inical:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaInicial" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label7" Text="Fecha Final:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadDatePicker ID="RdteFechaFinal" runat="server" Width="200px"></telerik:RadDatePicker>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label9" Text="C. Utilid:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboUtilid" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label2" Text="Cuenta Inicial:" runat="server" Width="60px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboCuentaIni" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label5" Text="Cuenta Final:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboCuentaFin" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label8" Text="C. Costo:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboCosto" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                        </telerik:RadComboBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label10" Text="Periodo:" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboPeriodo" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                            <Items>   
                                <telerik:RadComboBoxItem runat="server" Text="1" Value="1" />   
                                <telerik:RadComboBoxItem runat="server" Text="2" Value="2" />   
                                <telerik:RadComboBoxItem runat="server" Text="3" Value="3" /> 
                                <telerik:RadComboBoxItem runat="server" Text="4" Value="4" />   
                                <telerik:RadComboBoxItem runat="server" Text="5" Value="5" />   
                                <telerik:RadComboBoxItem runat="server" Text="6" Value="6" /> 
                                <telerik:RadComboBoxItem runat="server" Text="7" Value="7" /> 
                                <telerik:RadComboBoxItem runat="server" Text="8" Value="8" />   
                                <telerik:RadComboBoxItem runat="server" Text="9" Value="9" /> 
                                <telerik:RadComboBoxItem runat="server" Text="10" Value="10" />   
                                <telerik:RadComboBoxItem runat="server" Text="11" Value="11" />   
                                <telerik:RadComboBoxItem runat="server" Text="12" Value="12" /> 
                                <telerik:RadComboBoxItem runat="server" Text="13" Value="13" /> 
                            </Items>
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label11" Text="Nivel cuenta" runat="server" Width="100px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <telerik:RadComboBox ID="cboNivel" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" DropDownWidth="350">
                            <Items>   
                                <telerik:RadComboBoxItem runat="server" Text="7" Value="7" />   
                                <telerik:RadComboBoxItem runat="server" Text="6" Value="6" />   
                                <telerik:RadComboBoxItem runat="server" Text="5" Value="5" /> 
                                <telerik:RadComboBoxItem runat="server" Text="4" Value="4" />   
                                <telerik:RadComboBoxItem runat="server" Text="3" Value="3" />   
                                <telerik:RadComboBoxItem runat="server" Text="2" Value="2" /> 
                                <telerik:RadComboBoxItem runat="server" Text="1" Value="1" /> 
                            </Items>
                        </telerik:RadComboBox>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">
                        <asp:Label ID="Label12" Text="C. Costo:" runat="server" Width="50px" Font-Size="8pt">
                        </asp:Label>
                    </asp:TableCell>
                    <asp:TableCell Height="25pt">

                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Button ID="BtnGenerar" runat="server" Text="Generar Reporte" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGenerar_Click" />
        </div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>
</asp:Content>
