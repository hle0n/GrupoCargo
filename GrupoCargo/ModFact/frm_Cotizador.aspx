<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frm_Cotizador.aspx.cs" Inherits="GrupoCargo.ModFact.frm_Cotizador" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
    <asp:HiddenField ID="CodDest" runat="server" Value="" />
    <asp:HiddenField ID="CodOrg" runat="server" Value="" />
    <asp:HiddenField ID="Codagt" runat="server" Value="" />
    <asp:HiddenField ID="Codlna" runat="server" Value="" />
    <asp:HiddenField ID="Codcnt" runat="server" Value="" />
    <asp:HiddenField ID="XXModal" runat="server" Value="" />
    <asp:HiddenField ID="codigoLCL" runat="server" Value="" />
    <asp:HiddenField ID="codigoAE" runat="server" Value="" />
    
    <div class="contenedordiv2" style="height: 40%">
        <div class="container-fluid">
            <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
                EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
            </telerik:RadNotification>

            <telerik:RadTabStrip RenderMode="Lightweight" ID="RadTabStrip1" SelectedIndex="0" runat="server" MultiPageID="RadMultiPage1" ClickSelectedTab="true" OnTabClick="RadTabStrip1_TabClick">
                <Tabs>
                    <telerik:RadTab runat="server" Text="FCL" PageViewID="PageView1" BackColor="#006699">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="LCL" PageViewID="PageView2" BackColor="#669999">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="AEREO" PageViewID="PageView3">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="TERRESTRE" PageViewID="PageView4">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="ADUANA" PageViewID="PageView6" OnDataBinding="Unnamed_DataBinding">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="SEGURO" PageViewID="PageView7">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="ULS HANDLING" PageViewID="PageView8">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="SERVICIOS ORIGEN/DESTINO EN EL EXTERIOR" PerTabScrolling="true" PageViewID="PageView10">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="" PageViewID="PageView9" BackColor="#c0c0c0">
                    </telerik:RadTab>
                    <telerik:RadTab runat="server" Text="ZIP CODE" PageViewID="PageView11" Visible="true">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>


            <asp:Panel runat="server" Height="20px"></asp:Panel>
            <telerik:RadMultiPage ID="RadMultiPage1" runat="server" SelectedIndex="0" Width="100%">

                <telerik:RadPageView ID="PageView1" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel1" runat="server" Text="Impo - Expo" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboInbound" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                class="row align-items-start" Font-Size="11px" Width="250px">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel5" runat="server" Text="Puerto de Cargue" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoOrigen" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoOrigen_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel6" runat="server" Text="Puerto de Descargue" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoDestino" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoDestino_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel3" runat="server" Text="Tamano CNTR" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTamano" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="11px" Width="250px" CheckBoxes="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="20 PIES" Value="20" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40 PIES" Value="40" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40HC" Value="40HC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="45 PIES" Value="45" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
<%--                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel55" runat="server" Text="Tipo CNTR" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTipocntrfcl" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboTipocntrfcl_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>--%>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel7" runat="server" Text="Linea Maritima" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboLinea_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel8" runat="server" Text="Commodity" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboComodity" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboComodity_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel9" runat="server" Text="Codigo de Tarifa" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:TextBox ID="txtCodgoTarifa" runat="server" Width="250px"> </asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel CssClass="form-label" ID="RadLabel66" runat="server" Text="Tipo CNTR"  Font-Size="9pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cbotipoCntr" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" Width="250px" CheckBoxes="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="FLAT RACK" Value="FR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OPEN TOP" Value="OT" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="REFER" Value="RF" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="STANDAR" Value="ST" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NOR" Value="NOR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LTL" Value="LTL" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel58" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnDetalleCargos" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnDetalleCargos_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel31" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnVistaPrevia" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa de Cotización" OnClick="btnVistaPrevia_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel47" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnGastosLocalFCL" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consulta Gastos Locales" OnClick="btnGastosLocalFCL_Click" Width="250px" />
                        </div>
                    </div>
                    <div>
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <asp:Panel runat="server" Height="60%" Width="100%">
                            <div>
                                <asp:GridView ID="GrdValorMT" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GrdValorMT_RowCommand">
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image"></asp:ButtonField>

                                        <asp:TemplateField HeaderText="">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="Sel" runat="server" OnCheckedChanged="Sel_CheckedChanged" AutoPostBack="true" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Linea Maritima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtMARGEN_UT_TextChanged" AutoPostBack="true">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Recargo Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPROFIT_AGT" runat="server" Text='<%# Eval("PROFIT_AGT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="MBL Release" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtBL" runat="server" Text='<%# Eval("BL", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtBL_TextChanged" AutoPostBack="true">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Recargo Bl/Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="D.Libres Compra" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDLIBRES20" runat="server" Text='<%# Eval("DIAS_LIBRES_20")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="D.Libres Venta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDLIBRESVENTA" runat="server" Text='<%# Eval("DLIBRES_VENTA")%>'  CssClass="form-control" Font-Size="10px" OnTextChanged="txtDLIBRESVENTA_TextChanged" AutoPostBack="true" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Contrato" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCONTRATO" runat="server" Text='<%# Eval("CONTRATO")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip='<%#Eval("NUMERO_CONTRATO") %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
<%--                                        <asp:TemplateField HeaderText="Frecuencia (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFRECU" runat="server" Text='<%# Eval("FRECU")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
<%--                                        <asp:TemplateField HeaderText="Transito (Dias)" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDIASTRA" runat="server" Text='<%# Eval("DIASTRA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
<%--                                        <asp:TemplateField HeaderText="Commodity" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCOMODITY" runat="server" Text='<%# Eval("COMODITY")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Información" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCOMODITY" runat="server" Text='<%# Eval("COMENTARIOS")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1" TextMode="MultiLine" Height="75px">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="100px" TextMode="MultiLine">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlSeleccion" runat="server" Height="35%" Width="100%" BackColor="#ebebeb" Visible="false">
                            <asp:Panel runat="server" Height="15px"></asp:Panel>
                            <div class="row">
                                <div class="col-md-6">
                                    <h7 style="font-family: verdana; color: navy; font-weight: bold">CARGOS FCL SELECCIONADOS</h7>
                                </div>
                            </div>

                            <div>
                                <asp:Panel runat="server" Height="15px"></asp:Panel>
                                <asp:GridView ID="grdSeleccion" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdSeleccion_RowCommand">
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Height="35px" />
                                    <Columns>
                                        <asp:ButtonField CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" ButtonType="Image" Text="Otros Cargos" ShowHeader="True"></asp:ButtonField>
                                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Puerto de Cargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPTOORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Puerto de Descargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPTODESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Linea Maritima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Venta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>
                </telerik:RadPageView>

                <telerik:RadPageView ID="PageView2" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel4" runat="server" Text="Impo - Expo" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboImpoExpoLCL" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                class="row align-items-start" Font-Size="11px" Width="250px">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel42" runat="server" Text="Puerto de Cargue" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoOrigLCL" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoOrigLCL_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel43" runat="server" Text="Puerto de Descargue" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoDestLCL" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoDestLCL_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel44" runat="server" Text="Carrier" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboLineaLCL" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboLineaLCL_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel45" runat="server" Text="Codigo de Tarifa" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:TextBox ID="txtCodTarifaLCL" runat="server" Font-Size="11px" Width="250px" Height="28px"> </asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <div class="col-md-3">
                            <asp:Button ID="btnConsultaLCL" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnConsultaLCL_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnVPreviaLCL" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa de Cotización" OnClick="btnVPreviaLCL_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel48" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnGastosLocLCL" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consulta Gastos Locales" OnClick="btnGastosLocLCL_Click" Width="250px" />
                        </div>
                    </div>
                    <div>
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <div>
                            <asp:GridView ID="GrdLCL" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#006699" GridLines="None" OnRowCommand="GrdLCL_RowCommand" OnRowDataBound="GrdLCL_RowDataBound">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle  BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <RowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image"  ItemStyle-BackColor="#f7f7f7"></asp:ButtonField>
                                    <asp:TemplateField HeaderText=""  ItemStyle-BackColor="#f7f7f7">
                                        <ItemTemplate >
                                            <asp:CheckBox ID="SelLCL" runat="server" OnCheckedChanged="SelLCL_CheckedChanged" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ShowHeader="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Width="120px" Font-Size="10px" ReadOnly="true" BackColor="#f7f7f7" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Puerto de Cargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPTOORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Puerto de Descargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPTODESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAERO" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Carrier">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Agente Originador">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Inicia Validez" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Finaliza Validez" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Via - Ruta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtViaPasa" runat="server" Text='<%# Eval("VIA_PASAPOR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Dias Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDIASTRA" runat="server" Text='<%# Eval("DIASTRA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("COMENTARIOS")%>' CssClass="form-control" Font-Size="10px" Width="180px" TextMode="MultiLine" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <a onclick="mostrar('<%#Eval("NUMERO_CT")%>');" href="javascript:void(0);">
                                                <%--<span class="glyphicon glyphicon-plus" id="icon_<%#Eval("NUMERO_CT")%>"></span>--%>
                                            </a>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <tr>
                                                <td colspan="10">
                                                    <div id='div_<%# Eval("NUMERO_CT")%>' style="display: inline;">
                                                        <asp:GridView ID="GridViewDetallesLCL" runat="server" AutoGenerateColumns="False" Width="100%" ForeColor="#006699" GridLines="None" CssClass="table table-hover" DataKeyNames="NUMERO_CT">
                                                            <HeaderStyle VerticalAlign="Top" Font-Size="10px" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Minima Hasta 2M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen Minima Hasta 2M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGENLCL_TextChanged" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="HASTA 8TONS/5M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtW5_TON8" runat="server" Text='<%# Eval("W5_TON8", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen HASTA 8TONS/5M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCT_MINIMA_58" runat="server" Text='<%# Eval("CT_MINIMA_58", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGENLCL_TextChanged" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="HASTA 14TONS/6M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtW6_TON14" runat="server" Text='<%# Eval("W6_TON14", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen HASTA 14TONS/6M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCT_MINIMA_614" runat="server" Text='<%# Eval("CT_MINIMA_614", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGENLCL_TextChanged" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="MAYOR 14TONS/6M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtWT_MAYOR_14" runat="server" Text='<%# Eval("WT_MAYOR_14", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen MAYOR 14TONS/6M3" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCT_MINIMA_MY614" runat="server" Text='<%# Eval("CT_MINIMA_MY614", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGENLCL_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <%--                                                         <asp:TemplateField HeaderText="De 300.1Kg Hasta 500kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtIMO_VALOR" runat="server" Text='<%# Eval("IMO_VALOR", "{0:N2}")%>'  CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1">
                                                                    </asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                           <asp:TemplateField HeaderText="margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtIMO_MINIMA" runat="server" Text='<%# Eval("IMO_MINIMA", "{0:N2}")%>'  CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                    </asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>--%>
                                                                <asp:TemplateField HeaderText="" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center" Visible="true" ItemStyle-Width="1px">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCODIGOCT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataTemplate>No se encontraron detalles</EmptyDataTemplate>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <asp:Panel ID="pnlSeleccionLCL" runat="server" Height="35%" Width="100%" Visible="true">
                            <asp:Panel runat="server" Height="15px"></asp:Panel>
                            <div class="row">
                                <div class="col-md-6">
                                    <h7 style="font-family: verdana; color: navy; font-weight: bold">CARGOS LCL SELECCIONADOS</h7>
                                </div>
                            </div>
                            <div>

                                <asp:GridView ID="grdSeleccionLCL" runat="server" AutoGenerateColumns="false" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdSeleccionLCL_RowCommand">
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#264b88" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:ButtonField CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" ButtonType="Image" Text="Otros Cargos" ShowHeader="True"></asp:ButtonField>
                                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
<%--                                        <asp:TemplateField HeaderText="Puerto de Cargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPTOORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Puerto de Descargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPTODESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Hasta CBM5/T8" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtW5_TON8" runat="server" Text='<%# Eval("W5_TON8", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Hasta CBM6/T14" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtW6_TON14" runat="server" Text='<%# Eval("W6_TON14", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Mayor CBM6/T14" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtWT_MAYOR_14" runat="server" Text='<%# Eval("WT_MAYOR_14", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Cargos" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRecargo" runat="server" Text='<%# Eval("RECARGO_AGENTE", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
 <%--                                       <asp:TemplateField HeaderText="Minima IMO" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtIMO_MINIMA" runat="server" Text='<%# Eval("IMO_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa IMO" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtIMO_VALOR" runat="server" Text='<%# Eval("IMO_VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </asp:Panel>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView3" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel10" runat="server" Text="Impo - Expo" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboInbOutAereo" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                class="row align-items-start" Font-Size="11px" AutoPostBack="true" Width="250px" OnSelectedIndexChanged="cboInbOutAereo_SelectedIndexChanged">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel14" runat="server" Text="Aeropuerto de Cargue" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboCiuOrigen" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                OnItemsRequested="cboCiuOrigen_ItemsRequested" Font-Size="11px" Width="250px" DropDownWidth="350px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel15" runat="server" Text="Aeropuerto de Descargue" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboCiuDestino" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                OnItemsRequested="cboCiuDestino_ItemsRequested" Font-Size="11px" Width="250px" DropDownWidth="350px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel16" runat="server" Text="Aerolinea" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboAerolinea" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                OnItemsRequested="cboAerolinea_ItemsRequested" Font-Size="11px" Width="250px" DropDownWidth="350px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel13" runat="server" Text="Agente" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <asp:TextBox ID="txtAgente" runat="server" Width="250px"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <telerik:RadLabel ID="RadLabel18" runat="server" Text="Codigo de Tarifa" Font-Size="10pt" Width="200px"></telerik:RadLabel>
                            <asp:TextBox ID="txtTarifaAer" runat="server" Width="250px"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-2">
                            <asp:Panel runat="server" Height="20px"></asp:Panel>
                            <asp:Button ID="btnCargosAereos" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Detalle de Cargos" OnClick="btnCargosAereos_Click" Width="250px" />
                        </div>
                        <div class="col-md-2">
                            <asp:Panel runat="server" Height="20px"></asp:Panel>
                            <asp:Button ID="btnVPreviaAT" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa de Cotización" OnClick="btnVPreviaAT_Click" Width="250px" />
                        </div>
                        <div class="col-md-2">
                            <asp:Panel runat="server" Height="20px"></asp:Panel>
                            <asp:Button ID="btnCargosLocAIR" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Gastos Locales" OnClick="btnCargosLocAIR_Click" Width="250px" />
                        </div>
                    </div>
                    <div>
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <div>
                            <asp:GridView ID="GrdValorAT" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#006699" GridLines="None" OnRowCommand="GrdValorAT_RowCommand" OnRowDataBound="GrdValorAT_RowDataBound">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Height="35px" />
                                <Columns>
                                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image"  ItemStyle-BackColor="#f7f7f7"></asp:ButtonField>
                                    <asp:TemplateField HeaderText=""  ItemStyle-BackColor="#f7f7f7">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelAE" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aeropuerto de Cargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPTOORIGEN" runat="server" Text='<%# Eval("AER_ORI")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aeropuerto de Descargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPTODESTINO" runat="server" Text='<%# Eval("AER_DES")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aerolinea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAERO" runat="server" Text='<%# Eval("AERO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Aerolinea">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Agente Originador" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-BackColor="#f7f7f7" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Inicia Validez" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip="Finaliza Validez">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Via - Ruta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtViaPasa" runat="server" Text='<%# Eval("VIA_PASAPOR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Dias Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDIASTRA" runat="server" Text='<%# Eval("DIASTRA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <a onclick="mostrar('<%#Eval("NUMERO_CT")%>');" href="javascript:void(0);">
                                                <%--<span class="glyphicon glyphicon-plus" id="icon_<%#Eval("NUMERO_CT")%>"></span>--%>
                                            </a>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <tr>
                                                <td colspan="10">
                                                    <div id='div_<%# Eval("NUMERO_CT")%>' style="display: inline;">
                                                        <asp:GridView ID="GridViewDetalles" runat="server" AutoGenerateColumns="False" Width="100%" ForeColor="#006699" GridLines="None" CssClass="table table-hover" DataKeyNames="NUMERO_CT">
                                                            <HeaderStyle VerticalAlign="Top" Font-Size="10px" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Menos 45Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtKG45" runat="server" Text='<%# Eval("KG45", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen Menos 45Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCKG45" runat="server" Text='<%# Eval("CKG45", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Mas 45kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtKG100" runat="server" Text='<%# Eval("KG100", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen mas 45kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCKG100" runat="server" Text='<%# Eval("CKG100", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Mas 100Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtKG300" runat="server" Text='<%# Eval("KG300", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen mas 100Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCKG300" runat="server" Text='<%# Eval("CKG300", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Mas 300kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtKG500" runat="server" Text='<%# Eval("KG500", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen mas 300kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCKG500" runat="server" Text='<%# Eval("CKG500", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Mas 500kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtKG1000" runat="server" Text='<%# Eval("KG1000", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" ReadOnly="true" BackColor="#e1e1e1" >
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Margen mas 500kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCKG1000" runat="server" Text='<%# Eval("CKG1000", "{0:N2}")%>' CssClass="form-control" Font-Size="8pt" OnTextChanged="txtCMARGEN_TextChanged" AutoPostBack="true">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center" Visible="true" ItemStyle-Width="1px">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtCODIGOCT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="8pt">
                                                                        </asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataTemplate>No se encontraron detalles</EmptyDataTemplate>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <%--                    <div>
                        <asp:Table ID="TABLE_AE" class="table table-responsive table-hover" runat="server" Width="100%"></asp:Table>                        
                    </div>--%>
                        </div>
                        <asp:Panel ID="pnlSeleccionAT" runat="server" Height="35%" Width="100%" BackColor="#dff4ff" >
                            <asp:Panel runat="server" Height="15px"></asp:Panel>
                            <div class="row">
                                <div class="col-md-6">
                                    <h10 style="font-family: verdana; color: navy; font-weight: bold">CARGOS AEREOS SELECCIONADOS</h10>
                                </div>
                            </div>
                            <div>
                                <asp:Panel runat="server" Height="15px"></asp:Panel>
                                <asp:GridView ID="grdSeleccionAT" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdSeleccionAT_RowCommand">
                                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:ButtonField CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" ButtonType="Image" Text="Otros Cargos" ShowHeader="True"></asp:ButtonField>
                                        <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
<%--                                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAER_ORI" runat="server" Text='<%# Eval("AER_ORI")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAER_DES" runat="server" Text='<%# Eval("AER_DES")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Aerolinea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("AERO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hasta 45Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtKG45" runat="server" Text='<%# Eval("KG45", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hasta 100kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtKG100" runat="server" Text='<%# Eval("KG100", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hasta 300Kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtKG300" runat="server" Text='<%# Eval("KG300", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hasta 500kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtKG500" runat="server" Text='<%# Eval("KG500", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hasta 1000kg" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtKG1000" runat="server" Text='<%# Eval("KG1000", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tarifa Cargos" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRecargo" runat="server" Text='<%# Eval("RECARGO_AGENTE", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
 <%--                                       <asp:TemplateField HeaderText="Otros" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMARGEN_SUGERIDO" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="100px" TextMode="MultiLine">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView4" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>

                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel28" runat="server" Text="Modalidad" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboModalidadT" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="11px" Width="250px" OnSelectedIndexChanged="cboModalidadT_SelectedIndexChanged" AutoPostBack="false">
                                <Items>
                                    <telerik:RadComboBoxItem Text="DTA" Value="DTA" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OTM" Value="OTM" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NACIONALIZADO" Value="NAC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="URBANO" Value="URB" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel23" runat="server" Text="Ciudad Origen" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboOrigenT" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." 
                                OnItemsRequested="cboOrigenT_ItemsRequested" OnSelectedIndexChanged="cboOrigenT_SelectedIndexChanged" AutoPostBack="true" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel24" runat="server" Text="Ciudad Destino" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboDestinoT" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDestinoT_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel20" runat="server" Text="Proveedor" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboProvTerrt" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." 
                                 Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel26" runat="server" Text="Tamaño Cntr" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTamCntr" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="11px" Width="250px" CheckBoxes="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="20 PIES" Value="20" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40 PIES" Value="40" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40HC" Value="40HC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="45 PIES" Value="45" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                       <div class="col-md-3">
                            <telerik:RadLabel CssClass="form-label" ID="RadLabel68" runat="server" Text="Tipo CNTR / Especial"  Font-Size="9pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTCntrTerr" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" Width="250px" >
                                <Items>
                                    <telerik:RadComboBoxItem Text="FLAT RACK" Value="FR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OPEN TOP" Value="OT" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="REFER" Value="RF" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="STANDAR" Value="ST" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NOR" Value="NOR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LTL" Value="LTL" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Panel runat="server" Height="10px"></asp:Panel>
                            <telerik:RadLabel ID="RadLabel19" runat="server" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnCargosT" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnCargosT_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <asp:Panel runat="server" Height="10px"></asp:Panel>
                            <telerik:RadLabel ID="RadLabel21" runat="server" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnVPreviaTT" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa de Cotización" OnClick="btnVPreviaTT_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <asp:Panel runat="server" Height="10px"></asp:Panel>
                            <telerik:RadLabel ID="RadLabel61" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnGastosLocalTT" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consulta Gastos Locales" OnClick="btnGastosLocalTT_Click" Width="250px" />
                        </div>
                    </div>
                    <div>
                        <asp:Panel runat="server" Height="10px"></asp:Panel>
                        <asp:GridView ID="GrdValorTT" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GrdValorAT_RowCommand">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center"  />
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkHeadTT" runat="server"  OnCheckedChanged="chkHeadTT_CheckedChanged" AutoPostBack="true" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="SelTT" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
<%--                                <asp:TemplateField HeaderText="Transportador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Servicio" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTIPO" runat="server" Text='<%# Eval("TIPO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("TARIFA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_SUGERIDO" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PESO TONS HASTA" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPESO" runat="server" Text='<%# Eval("PESO_HAST")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                        <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                       <asp:Panel runat="server" Height="20px">
                            <asp:Label ID="lblCrgFijoTT" runat="server" Text="Cargos Fijos " Visible="false"></asp:Label>
                        </asp:Panel>
                        <asp:GridView ID="GrdTerrestreFijo" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
<%--                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMAADUANA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTTERR" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Panel runat="server" Height="20px">
                            <asp:Label ID="lblCrgOpcTT" runat="server" Text="Cargos Opcionales " Visible="false"></asp:Label>
                        </asp:Panel>
                        <asp:GridView ID="GrdTerrestreOpc" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="SelTTOpc" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
<%--                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMAADUANA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTTERR" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView6" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel39" runat="server" Text="Importacion - Exportacion" Font-Size="10pt" Width="170px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboImpoExpoAduana" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."
                                class="row align-items-start" Font-Size="11px" Width="250px">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel22" runat="server" Text="Proveedor" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboProvAduana" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." 
                                OnItemsRequested="cboProvAduana_ItemsRequested" Font-Size="11px" Width="250px">
                            </telerik:RadComboBox>
                        </div>
                    </div>
                    <div class="row">
                        <asp:Panel runat="server" Height="10px"></asp:Panel>
                        <div class="col-md-2">
                            <asp:Button ID="btnConsultaAduana" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnConsultaAduana_Click" Width="250px" />
                        </div>
                        <div class="col-md-2">
                            <asp:Button ID="btnAdicionaAduana" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa" OnClick="btnAdicionaAduana_Click" Width="250px" />
                        </div>
                    </div>
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div>
                        <asp:GridView ID="GrvAduana" runat="server" AutoGenerateColumns="False" DataKeyNames="CODIGO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="SelAd" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1"  TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMAADUANA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta %" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen %" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTADUANA" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Panel runat="server" Height="20px">
                            <asp:Label ID="lblAdCargosFijos" runat="server" Text="Cargos Fijos " Visible="false"></asp:Label>
                        </asp:Panel>
                        <asp:GridView ID="GrdCgFijosAdu" runat="server" AutoGenerateColumns="False" DataKeyNames="CODIGO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMAADUANA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTADUANA" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Panel runat="server" Height="20px">
                            <asp:Label ID="lblAdCargosOpc" runat="server" Text="Cargos Opcionales " Visible="false"></asp:Label>
                        </asp:Panel>
                        <asp:GridView ID="GrdCgOpcionalesAdu" runat="server" AutoGenerateColumns="False" DataKeyNames="CODIGO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="SelAdOpc" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMAADUANA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTADUANA" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView7" runat="server" OnPreRender="PageView7_PreRender">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel65" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnConsultaSeguro" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnConsultaSeguro_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel12" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnAdicionaSeguro" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa" OnClick="btnAdicionaSeguro_Click" Width="250px" />
                        </div>
                    </div>
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div>
                        <asp:GridView ID="GrvSeguro" runat="server" AutoGenerateColumns="False" DataKeyNames="CODIGO_CT" CssClass="table table-striped" CellPadding="4" ForeColor="#006699" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                            <Columns>
                                <%--                                <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image" >
                                </asp:ButtonField>--%>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="SelSG" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNombre" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCobro" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1"  TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGENMINIMASG" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtMARGENMINIMASG_TextChanged" AutoPostBack="true">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta %" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_PORC", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen %" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UTSG" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtMARGEN_UTSG_TextChanged" AutoPostBack="true">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView8" runat="server">
                    <div class="row">
                        <div class="col-md-6">
                            <telerik:RadLabel ID="RadLabel2" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnCargosULSh" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar ULS HANDLING..." OnClick="btnCargosULSh_Click" Width="250px" />
                        </div>
                        <div class="col-md-6">
                            <telerik:RadLabel ID="RadLabel27" runat="server" Text="" Font-Size="10pt" Width="135px"></telerik:RadLabel>
                            <asp:Button ID="btnVistaPreviaULSh" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa de Cotización" OnClick="btnVistaPreviaULSh_Click" Width="250px" />
                        </div>
                    </div>
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <asp:GridView ID="GrvULSh" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GrdValorAT_RowCommand">
                                 <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeadulH" runat="server"  OnCheckedChanged="chkHeadulH_CheckedChanged" AutoPostBack="true" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelulH" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="250px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText=" Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpCobropor" runat="server" Font-Size="10px" CssClass="form-control"></asp:DropDownList>
<%--                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                        </asp:GridView>
                </telerik:RadPageView>
               <telerik:RadPageView ID="PageView10" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel32" runat="server" Text="Impo - Expo" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="rdImpExp_Exw" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel49" runat="server" Text="Modalidad" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="rdModalidad" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnSelectedIndexChanged="rdModalidad_SelectedIndexChanged" AutoPostBack="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="AEREO" Value="AIR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="FCL\FCL" Value="FCL" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LCL\LCL" Value="LCL" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OTM" Value="OTM" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="DTA" Value="DTA" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NACIONALIZADO" Value="NAC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="URBANO" Value="URB" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel37" runat="server" Text="Tamano CNTR" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="rdTamCntrExw" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." CheckBoxes="true" Width="250px"  Enabled="false">
                                <Items>
                                    <telerik:RadComboBoxItem Text="20" Value="20" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40" Value="40" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40HC" Value="40HC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="45" Value="45" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NOR" Value="NOR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LTL" Value="LTL" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel CssClass="form-label" ID="RadLabel67" runat="server" Text="Tipo CNTR"  Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="rdTipoCntrExw" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="9pt" Width="250px" CheckBoxes="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="FLAT RACK" Value="FR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OPEN TOP" Value="OT" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="REFER" Value="RF" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="STANDAR" Value="ST" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>

                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel35" runat="server" Text="País" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="rdPais" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="rdPais_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel56" runat="server" Text="Proveedor" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboProveedOrgDest" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."   OnItemsRequested="cboProveedOrgDest_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel36" runat="server" Text="Cliente" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboClienteOrgDest" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."   OnItemsRequested="cboClienteOrgDest_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel40" runat="server" Text="Origen" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboOrigenExw" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnItemsRequested="cboOrigenExw_ItemsRequested"> 
                            </telerik:RadComboBox>
                        </div>
                    </div> 
                   <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel41" runat="server" Text="Destino" Width="130px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboDestExw" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnItemsRequested="cboDestExw_ItemsRequested">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel38" runat="server" Text=""  Width="130px"></telerik:RadLabel>
                            <asp:Button ID="btnBuscaExworks" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnBuscaExworks_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel46" runat="server" Text=""  Width="130px"></telerik:RadLabel>
                            <asp:Button ID="btnVPreviaCargosOrgDes" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa" OnClick="btnVPreviaCargosOrgDes_Click" Width="250px" />
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel50" runat="server" Text=""  Width="130px"></telerik:RadLabel>
                            <asp:Button ID="btnAgregarCOD" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Agregar Otros Cargos" OnClick="btnAgregarCOD_Click" Width="250px" />
                        </div>
                   </div>
                    <asp:Panel runat="server" Width="100%">
                        <div>
                            <asp:Panel runat="server" Height="20px">
                                <h8 style="font-family: verdana; color: navy">CARGOS FIJOS</h8>
                            </asp:Panel>
                            <asp:GridView ID="grdCargosOrgDesFijo" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                   <%-- <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image"></asp:ButtonField>--%>

<%--                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="Sel" runat="server" OnCheckedChanged="Sel_CheckedChanged" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Proveedor/Agente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>

                            <asp:Panel runat="server" Height="20px">
                                <h8 style="font-family: verdana; color: navy">CARGOS OPCIONALES</h8> 
                            </asp:Panel>
                            <asp:GridView ID="grdCargosOrgDesOpc" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelCOD" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Proveedor/Agente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("MARGEN_MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                </telerik:RadPageView>
                
                <telerik:RadPageView ID="PageView9" runat="server">
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel29" runat="server" Text="Buscar Cliente" Font-Size="10pt" ></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboCuentaCrm" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCuentaCrm_ItemsRequested"
                                OnSelectedIndexChanged="cboCuentaCrm_SelectedIndexChanged" Font-Size="10pt" Width="250px" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel33" runat="server" Text="Contacto" Font-Size="10pt" ></telerik:RadLabel>
                            <asp:TextBox ID="txtContacto" runat="server" Width="250px"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel34" runat="server" Text="Email Cliente" Font-Size="10pt" ></telerik:RadLabel>
                            <asp:TextBox ID="txtEmailCli" runat="server" Width="250px"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel25" runat="server" Text="Numero Cotizacion" Font-Size="10pt" ></telerik:RadLabel>
                            <asp:TextBox ID="txtNumeroCotiza" runat="server" Width="250px"></asp:TextBox>
                        </div>
                    </div>
                    <div>
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                            <asp:Button ID="btnVisualizar" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Visualizar Cotización..." OnClick="btnVisualizar_Click" Width="250px" />
                            <asp:Button ID="btnGuardarCot" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Grabar Cotización..." OnClick="btnGuardarCot_Click" Width="250px" />
                        <rsweb:ReportViewer ID="ReportViewer1" runat="server" ShowParameterPrompts="false"></rsweb:ReportViewer>
<%--                        <telerik:ReportViewer ID="ReportViewer2" runat="server" ParametersAreaVisible="true"></telerik:ReportViewer>--%>
                    </div>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PageView11" runat="server">
                    <asp:Panel runat="server" Height="20px"></asp:Panel>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel51" runat="server" Text="Impo - Expo" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboInbOutZipcode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px">
                                <Items>
                                    <telerik:RadComboBoxItem Text="IMPORTACION" Value="1" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="EXPORTACION" Value="0" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="TRIANGULACION" Value="2" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel30" runat="server" Text="Puerto de Cargue" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoOrgZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoOrgZipCode_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel64" runat="server" Text="Puerto Descargue" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboPtoDestZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboPtoDestZipCode_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel62" runat="server" Text="Cliente" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboClienteZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."   OnItemsRequested="cboClienteZipCode_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel57" runat="server" Text="Proveedor" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboProveeZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."   OnItemsRequested="cboProveeZipCode_ItemsRequested"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel52" runat="server" Text="Modalidad" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboModalZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnSelectedIndexChanged="cboModalZipCode_SelectedIndexChanged" AutoPostBack="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="FCL\FCL" Value="FCL" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LCL\LCL" Value="LCL" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>

                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel70" runat="server" Text="Tamano CNTR" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTamCntrZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."  Width="250px" CheckBoxes="true">
                                <Items>
                                    <telerik:RadComboBoxItem Text="20 PIES" Value="20" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40 PIES" Value="40" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="40HC" Value="40HC" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="45 PIES" Value="45" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>

                        <div class="col-md-3">
                            <telerik:RadLabel CssClass="form-label" ID="RadLabel69" runat="server" Text="Tipo CNTR"  Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboTipocntrZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" >
                                <Items>
                                    <telerik:RadComboBoxItem Text="FLAT RACK" Value="FR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="OPEN TOP" Value="OT" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="REFER" Value="RF" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="STANDAR" Value="ST" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="NOR" Value="NOR" Font-Size="10pt" Font-Names="verdana" />
                                    <telerik:RadComboBoxItem Text="LTL" Value="LTL" Font-Size="10pt" Font-Names="verdana" />
                                </Items>
                            </telerik:RadComboBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel54" runat="server" Text="Zip Code" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cbo_zipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..."   OnItemsRequested="cbo_zipCode_ItemsRequested" OnSelectedIndexChanged="cbo_zipCode_SelectedIndexChanged" AutoPostBack="true"  Width="250px">
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel55" runat="server" Text="Lugar Origen" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboOrigenZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnItemsRequested="cboOrigenZipCode_ItemsRequested"> 
                            </telerik:RadComboBox>
                        </div>
                        <div class="col-md-3">
                            <telerik:RadLabel ID="RadLabel63" runat="server" Text="Lugar Destino" Width="150px"></telerik:RadLabel>
                            <telerik:RadComboBox ID="cboDestinoZipCode" runat="server" AppendDataBoundItems="true" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Width="250px" OnItemsRequested="cboDestinoZipCode_ItemsRequested">
                            </telerik:RadComboBox>
                        </div>
                    </div>

                    <div>
                        <asp:Panel runat="server" Height="20px"></asp:Panel>
                        <asp:Button ID="btnbuscaTrfZipCode" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Consultar Tarifa" OnClick="btnbuscaTrfZipCode_Click" Width="250px" />
                        <asp:Button ID="btnVPreviaZipCode" CssClass="btn btn-info" BackColor="steelblue" runat="server" Text="Vista Previa" OnClick="btnVPreviaZipCode_Click" Width="250px" />
                        <asp:Panel runat="server" Height="60%" Width="100%">
                        <div>
                            <asp:GridView ID="GrdZipCode" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="GrdZipCode_RowCommand">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:ButtonField CommandName="Seleccionar" ImageUrl="~/Images/plus.png" ButtonType="Image"></asp:ButtonField>

                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelZpc" runat="server" OnCheckedChanged="SelZpc_CheckedChanged" AutoPostBack="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Linea Maritima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTZP" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtMARGEN_UTZP_TextChanged" AutoPostBack="true">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Recargo Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPROFIT_AGT" runat="server" Text='<%# Eval("PROFIT_AGT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="MBL Release" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtBL" runat="server" Text='<%# Eval("BL", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" OnTextChanged="txtBL_TextChanged" AutoPostBack="true">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Recargo Bl/Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Door" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDOOR" runat="server" Text='<%# Eval("DOOR")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip='<%#Eval("NUMERO_CONTRATO") %>'>
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delivery" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDELIVERY" runat="server" Text='<%# Eval("DELIVERY")%>' CssClass="form-control" ForeColor="#0000cc" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1" ToolTip='<%#Eval("NUMERO_CONTRATO") %>'>
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Inicia Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHA" runat="server" Text='<%# Eval("FECHA","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Información" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOMODITY" runat="server" Text='<%# Eval("COMENTARIOS")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1" TextMode="MultiLine" Height="75px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="100px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                        <asp:Panel ID="Pnzpfijos" runat="server" Height="20px" Visible="false">
                            <h8 style="font-family: verdana; color: navy">CARGOS FIJOS</h8>
                        </asp:Panel>
                        <asp:GridView ID="grdZipCodeFijo" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Proveedor/Agente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtDESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                        <asp:Panel ID="PnzpOpc" runat="server" Height="20px" Visible="false">
                            <h8 style="font-family: verdana; color: navy">CARGOS OPCIONALES</h8> 
                        </asp:Panel>
                        <asp:GridView ID="grdZipCodeOpc" Width="100%" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:CheckBox ID="SelCOD" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Proveedor/Agente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1" >
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtDESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="8px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                            <ItemTemplate>
                                <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtMARGEN_UT" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV","{0:MMM-dd-yyyy}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" TextMode="MultiLine">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                    </div>
                    <asp:Panel runat="server" Height="15px"></asp:Panel>
                    <asp:GridView ID="GrdSeleccionZP" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdSeleccion_RowCommand">
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#004a6f" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Height="35px" />
                            <Columns>
                                <asp:ButtonField CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" ButtonType="Image" Text="Otros Cargos" ShowHeader="True"></asp:ButtonField>
                                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cargo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Puerto de Cargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPTOORIGEN" runat="server" Text='<%# Eval("PTO_ORI")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Puerto de Descargue" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPTODESTINO" runat="server" Text='<%# Eval("PTO_DES")%>' CssClass="form-control" Font-Size="10px" Width="150px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Agente Originador" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtAGENTE" runat="server" Text='<%# Eval("AGENTE")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Linea Maritima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tarifa Venta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                        </asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                </telerik:RadPageView>
            </telerik:RadMultiPage>

        </div>
        <telerik:RadAjaxManager runat="server" ID="RadAjaxManager1" DefaultLoadingPanelID="RadAjaxFCL">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="chkAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAdicionalFCLFIJOS" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAdicionOpc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMargenAllin" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMARGEN_UTFCL" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMARGEN_UTFCLopc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="titulofijo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="chkAllAE">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="titAdFijos" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAdicionalATFIJOS" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="SelAE">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCMINIMA" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCKG100" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCKG300" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCKG500" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCKG1000" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="SelLCL">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCMINIMA" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCT_MINIMA_58" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCT_MINIMA_614" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCT_MINIMA_MY614" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <telerik:RadAjaxLoadingPanel runat="server" ID="RadAjaxFCL" />
        <telerik:RadWindowManager runat="server"  VisibleStatusbar="False" PreserveClientState="false" Modal="True" Width="1200px" Height="800px" >
            <Windows>
                <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RadAdicionFCL" Opacity="100" Modal="true">
                    <ContentTemplate>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <div class="row">
                            <h5 id="H3" runat="server" style="font-family: verdana; color: navy">ALL IN (Todo incluido)</h5>
                            <asp:CheckBox ID="chkAll" runat="server" CssClass="form-control form-control-sm" OnCheckedChanged="chkAll_CheckedChanged" AutoPostBack="true" Font-Size="10px"></asp:CheckBox>
                        </div>

                        <div class="row">
                            <asp:GridView ID="GrvAllinFCL" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTFCL" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <h5 id="titulofijo" runat="server" style="font-family: verdana; color: navy">CARGOS ADICIONALES - FIJOS</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionalFCLFIJOS" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTFCL" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <h5 style="font-family: verdana; color: navy">CARGOS ADICIONALES - OPCIONALES</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionOpc" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelFCL" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTFCLopc" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tipo Cntr" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTIPOCNTR" runat="server" Text='<%# Eval("TIPOCNTR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <asp:Button ID="btnSalir" Text="Adicionar y Actualizar Cargos" runat="server" class="btn btn-primary" Width="250px" OnClick="btnSalir_Click" />
                    </ContentTemplate>
                </telerik:RadWindow>
            </Windows>
        </telerik:RadWindowManager>

        <telerik:RadAjaxLoadingPanel runat="server" ID="RadAjaxLCL" />
        <telerik:RadWindowManager runat="server" VisibleStatusbar="False" PreserveClientState="false" Modal="True" Width="1200px" Height="700px">
            <Windows>
                <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RadAdicionLCL" Opacity="100" Modal="true">
                    <ContentTemplate>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <h5 id="H1" runat="server" style="font-family: verdana; color: navy">CARGOS ADICIONALES - FIJOS</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionalLCLFIJOS" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <RowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTLCL" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <h5 style="font-family: verdana; color: navy">CARGOS ADICIONALES - OPCIONALES</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionOpcLCL" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelOPLCL" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("LINEA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText=" Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VALOR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTLCLopc" runat="server" Text='<%# Eval("MARGEN_UT", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro Por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("FECHAV")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <asp:Button ID="btnSalirLCL" Text="Adicionar y Actualizar Cargos" runat="server" class="btn btn-primary" Width="250px" OnClick="btnSalirLCL_Click" />
                    </ContentTemplate>
                </telerik:RadWindow>
            </Windows>
        </telerik:RadWindowManager>

        <telerik:RadAjaxLoadingPanel runat="server" ID="RadAjaxAT" />
        <telerik:RadWindowManager runat="server" VisibleStatusbar="False" PreserveClientState="false" Modal="True" Width="1200px" Height="700px">
            <Windows>
                <telerik:RadWindow RenderMode="Lightweight" runat="server" ID="RadAdicionAT" Opacity="100" Modal="true">
                    <ContentTemplate>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <div class="row register-form">
                            <div >
                                <h5 id="H4" runat="server" style="font-family: verdana; color: navy">ALL IN AEREO (Todo incluido)</h5>
                                <asp:CheckBox ID="chkAllAE" runat="server" CssClass="form-control" Width="60px" OnCheckedChanged="chkAllAE_CheckedChanged" AutoPostBack="true" Font-Size="10px"></asp:CheckBox>
                            </div>
                        <div class="contButton">
                            <asp:GridView ID="GrdAllInAE" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aerolinea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("AERO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_VR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTAE" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        </div>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <h5 id="titAdFijos" runat="server" style="font-family: verdana; color: navy">CARGOS AEREOS ADICIONALES - FIJOS</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionalATFIJOS" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aerolinea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("AERO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_VR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTAE" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="250px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <h5 style="font-family: verdana; color: navy">CARGOS AEREOS ADICIONALES - OPCIONALES</h5>
                        <div class="contButton">
                            <asp:GridView ID="grdAdicionOpcAT" runat="server" AutoGenerateColumns="False" DataKeyNames="NUMERO_CT" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="SelOPAE" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNUMERO_CT" runat="server" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNOMBRE" runat="server" Text='<%# Eval("NOMBRE")%>' CssClass="form-control" Font-Size="10px" Width="135px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Aerolinea" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLINEA" runat="server" Text='<%# Eval("AERO")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMONEDA" runat="server" Text='<%# Eval("MONEDA")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMINIMA" runat="server" Text='<%# Eval("MINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen Mínima" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGENMINIMA" runat="server" Text='<%# Eval("CMINIMA", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" >
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tarifa Neta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVALOR" runat="server" Text='<%# Eval("VENTA_VR", "{0:N2}")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Margen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMARGEN_UTATopc" runat="server" Text='<%# Eval("MARGEN_SUGERIDO", "{0:N2}")%>' CssClass="form-control" Font-Size="10px">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Finaliza Validez" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFECHAV" runat="server" Text='<%# Eval("F_VALIDA")%>' CssClass="form-control" Font-Size="10px" Width="100px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cobro por" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOBRO" runat="server" Text='<%# Eval("COBRO_POR")%>' CssClass="form-control" Font-Size="10px" ReadOnly="true" BackColor="#e1e1e1">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notas" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtNotas" runat="server" Text='<%# Eval("OBSERVA")%>' CssClass="form-control" Font-Size="10px" Width="200px" TextMode="MultiLine">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:Panel runat="server" Height="30px"></asp:Panel>
                        <asp:Button ID="btnSalirAT" Text="Adicionar y Actualizar Cargos" runat="server" class="btn btn-primary" Width="250px" OnClick="btnSalirAT_Click" />
                    </ContentTemplate>
                </telerik:RadWindow>
            </Windows>
        </telerik:RadWindowManager>
    </div>


    <script type="text/javascript">

        function miFuncion(control) {
            var row = control.closest('tr');
            //var rowData = obtenerDatosDeLaFila(row);
            var rowData = control.id;

            PageMethods.ObtenerDatos(rowData, function (result) {
                // Manejar la respuesta del servidor
                alert('Datos actualizados: ' + result);
            });
        }

        function obtenerDatosDeLaFila(row) {
            var cells = row.cells;
            var rowData = {};

            for (var i = 0; i < cells.length; i++) {
                var column = 'Columna' + i; // Usa un identificador genérico basado en el índice de la celda

                if (column === 'Columna9') {
                    var tabla2 = cells[i].querySelector('.miTabla'); // Reemplaza 'miTabla' con la clase real que estás utilizando
                    var filasTabla2 = tabla2.querySelectorAll('tr');

                    // Estructura para los datos de la tabla hija
                    var datosTabla2 = [];

                    // Itera sobre las filas de la tabla hija
                    filasTabla2.forEach(function (filaTabla2) {
                        var celdasTabla2 = filaTabla2.cells;

                        // Estructura para los datos de una fila de la tabla hija
                        var datosFilaTabla2 = {};

                        // Itera sobre las celdas de la fila de la tabla hija
                        for (var j = 0; j < celdasTabla2.length; j++) {
                            var columnaTabla2 = 'ColumnaTabla2' + j; // Puedes ajustar esto según tu estructura

                            var celdaTabla2 = celdasTabla2[j];

                            // Intenta obtener el TextBox dentro de la celda
                            var textBox = celdaTabla2.querySelector('.miTextBox');

                            if (textBox) {
                                // Si se encuentra un TextBox, agrega su valor a la estructura
                                datosFilaTabla2[columnaTabla2] = textBox.value.trim();
                            } else {
                                // Si no hay un TextBox, agrega el texto de la celda
                                datosFilaTabla2[columnaTabla2] = celdaTabla2.innerText.trim();
                            }

                        }

                        // Agrega los datos de la fila de la tabla hija a la estructura principal
                        datosTabla2.push(datosFilaTabla2);
                    });

                    // Agrega la estructura de datos de la tabla hija a la estructura principal
                    rowData[column] = datosTabla2;
                } else {
                    // Si no es la Columna 9, obtén el texto de la celda
                    rowData[column] = cells[i].innerText.trim();
                }
            }

            return rowData;
        }

        function encontrarIndiceDeColumna(gridView, columnName) {
            // Itera sobre las celdas de la primera fila para encontrar el índice de la columna
            var headerRow = gridView.rows[0];
            for (var i = 0; i < headerRow.cells.length; i++) {
                if (headerRow.cells[i].innerHTML.indexOf(columnName) !== -1) {
                    return i;
                }
            }
            return -1; // Devuelve -1 si no se encuentra la columna
        }

<%--       function obtenerDatosDelServidor(id, isChecked) {
           return new Promise(function (resolve, reject) {
               $.ajax({
                   type: 'POST',
                   url: '<%= ResolveUrl("~/frm_Cotizador.aspx/ObtenerDatos") %>',
                   contentType: 'application/json; charset=utf-8',
                   data: JSON.stringify({ id: id, isChecked: isChecked }),
                   dataType: 'json',
                   success: function (response) {
                       // Resolver la promesa con los datos obtenidos
                       resolve(response.d);
                   },
                   error: function (error) {
                       // Rechazar la promesa con el error
                       reject(error);                       
                   }
               });
           });
       }--%>

        function openRadWindow() {
            var radwindow = $find('<%=RadAdicionFCL.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadAdicionFCL.ClientID %>');
           var btnsalir = $find('<%=btnSalir.ClientID %>');
            btnsalir.click();
            Wradwindow.close();
        }

        function openRadWindowLCL() {
            var radwindowLCL = $find('<%=RadAdicionLCL.ClientID %>');
            radwindowLCL.show();
        }
        function closeWinLCL() {
            var WradwindowLCL = $find('<%=RadAdicionLCL.ClientID %>');
           var btnsalirLCL = $find('<%=btnSalirLCL.ClientID %>');
            btnsalirLCL.click();
            WradwindowLCL.close();
        }

        function openRadWindowAT() {
            var radwindowAT = $find('<%=RadAdicionAT.ClientID %>');
            radwindowAT.show();
        }
        function closeWinAT() {
            var WradwindowAT = $find('<%=RadAdicionAT.ClientID %>');
           var btnsalirAT = $find('<%=btnSalirAT.ClientID %>');
            btnsalirAT.click();
            WradwindowAT.close();
        }

        function mostrar(id) {
            //alert(id);
            let icon = "#icon_" + id;
            let div = document.getElementById('div_' + id);
            //let tr = document.getElementById('tr_' + id);
            let className = $(icon).attr('class').split(" ");
            if (className[1] == 'glyphicon-plus') {
                $(icon).removeClass("glyphicon-plus").addClass("glyphicon-minus");
                div.style.display = "inline";
                //tr.style.display = "inline";
                //tr.css({ 'display': 'inline' });
            } else {
                $(icon).removeClass("glyphicon-minus").addClass("glyphicon-plus");
                div.style.display = "none";
                //tr.style.display = "none";
                //tr.css({ 'display': 'none' });
            }

        }

    </script>

    <%--   <script type="text/javascript">
       var launch = false;
       function launchModal() {
           launch = true;
       }

       function pageLoad() {
           if (launch) {
               $find("mpe").show();
           }
           if (launch) {
               $find("modImagen").show();
           }
       }
   </script> --%>
</asp:Content>

