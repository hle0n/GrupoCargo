<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmProgramarPagos.aspx.cs" Inherits="GrupoCargo.ModBancos.frmProgramarPagos" %>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Programar pago a proveedores" CodigosGen="" />
    </div>
    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <div class="row">
        <asp:RadioButtonList ID="RbOption" runat="server" CellPadding="10" CellSpacing="5" Font-Size="8pt" RepeatDirection="Horizontal">
            <asp:ListItem Value="1">Pagos periodicos</asp:ListItem>
            <asp:ListItem Selected="True" Value="2">Obligaciones por vencer</asp:ListItem>
            <asp:ListItem Value="3">Descuentos financieros</asp:ListItem>
            <asp:ListItem Value="4">Depositos por reintegrar</asp:ListItem>
            <asp:ListItem Value="5">Devolucion por doble pago</asp:ListItem>
            <asp:ListItem Value="6">Obligaciones de nomina</asp:ListItem>
            <asp:ListItem Value="7">Pagos PSE</asp:ListItem>
            <asp:ListItem Value="8">Cajas Menores - Legalizacion G.</asp:ListItem>
        </asp:RadioButtonList>
    </div>
    <div class="form-group col-md-12">
        <asp:Table CssClass="table table-striped" runat="server">
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label2" Text="Banco:" runat="server" Width="60px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadComboBox ID="cboBanco" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="7pt" TabIndex="1" DropDownWidth="300px" Font-Names="tahoma" AllowCustomText="False">
                    </telerik:RadComboBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label5" Text="Linea:" runat="server" Width="50px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadComboBox ID="cboLinea" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." AutoPostBack="true" Font-Size="7pt" DropDownWidth="300px" TabIndex="2">
                    </telerik:RadComboBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="80px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" Width="130px" TabIndex="3"></telerik:RadDatePicker>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label19" Text="Tasa:" runat="server" Width="50px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadNumericTextBox ID="RtxnTASA" runat="server" Width="200px" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" Font-Size="8.5pt" EmptyMessageStyle-HorizontalAlign="Right" DisabledStyle-HorizontalAlign="Right" FocusedStyle-HorizontalAlign="Right" TabIndex="6">
                    </telerik:RadNumericTextBox>
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label1" Text="Programado:" runat="server" Width="60px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="TotalPagar" runat="server" Width="200px" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" Font-Size="8.5pt" EmptyMessageStyle-HorizontalAlign="Right" DisabledStyle-HorizontalAlign="Right" FocusedStyle-HorizontalAlign="Right" TabIndex="6">
                    </telerik:RadNumericTextBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label8" runat="server" Width="60px" Text="" Font-Names="verdana" Font-Size="9pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadCheckBox ID="RchPonerTasa" runat="server" Text="Aplicar Tasa y Calcular" OnCheckedChanged="RchPonerTasa_CheckedChanged" BorderStyle="Solid" TextAlign="Right" BorderColor="#00869E" BorderWidth="1pt" Width="200px" TabIndex="5"></telerik:RadCheckBox>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label3" runat="server" Width="60px" Text="" Font-Names="verdana" Font-Size="9pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Button ID="btnConsulta" runat="server" Text="Consultar..." Width="130px" Height="25px" OnClick="btnConsulta_Click" BackColor="#006666" ForeColor="White" Font-Bold="True" Font-Size="9px" Font-Names="tahoma" />
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label4" runat="server" Width="60px" Text="Total USD" Font-Names="verdana" Font-Size="9pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt" VerticalAlign="Middle">
                    <telerik:RadNumericTextBox ID="RTotalUSD" runat="server" Width="200px" DataFormatString="{0:###,##0.00}" EnabledStyle-HorizontalAlign="Right" Font-Size="8.5pt" EmptyMessageStyle-HorizontalAlign="Right" DisabledStyle-HorizontalAlign="Right" FocusedStyle-HorizontalAlign="Right" TabIndex="6">
                    </telerik:RadNumericTextBox>
                </asp:TableCell>
                <%--                <asp:TableCell Height="22pt">
                    <asp:CheckBox ID="ChkPagoD" runat="server" Text="Programacion definitiva" Font-Size="8pt" BorderStyle="Solid" TextAlign="Right" BorderColor="#00869E" BorderWidth="1pt"  Width="200px" />
                </asp:TableCell>--%>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label7" Text="" runat="server" Width="60px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <telerik:RadButton ID="RadButton1" runat="server" Text="Grabar / Actualizar" Font-Size="8pt" Height="30" Width="200" OnClick="RadButton1_Click" BorderStyle="None"></telerik:RadButton>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label9" Text="" runat="server" Width="60px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:Label ID="Label6" Text="" runat="server" Width="200px" Font-Size="8pt"></asp:Label>
                </asp:TableCell>
                <asp:TableCell Height="22pt">
                    <asp:LinkButton ID="lkbtnDescargaFile" runat="server" OnClick="lkbtnDescargaFile_Click" Width="300px"></asp:LinkButton>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </div>

    <%--   <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" OnAjaxRequest="RadAjaxManager1_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="RadAjaxManager1">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RdDetalle" LoadingPanelID="gridLoadingPanel"></telerik:AjaxUpdatedControl>
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="RdDetalle">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="RdDetalle" LoadingPanelID="gridLoadingPanel"></telerik:AjaxUpdatedControl>
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel runat="server" ID="gridLoadingPanel"></telerik:RadAjaxLoadingPanel>--%>

    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnNeedDataSource="RdDetalle_NeedDataSource">
            <GroupingSettings CollapseAllTooltip="Collapse all groups"></GroupingSettings>
            <%--<MasterTableView DataMember="Pagosdet" EditMode="InPlace" TableLayout="Fixed" Font-Size="8pt">--%>
            <MasterTableView DataMember="Pagosdet" TableLayout="Fixed" Font-Size="8pt">
                <Columns>
                    <telerik:GridBoundColumn UniqueName="SEL" ReadOnly="True" Display="False" DataField="SEL" />
                    <telerik:GridTemplateColumn HeaderText="S/N">
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="Sel" runat="server" Text="" AutoPostBack="false" OnClientCheckedChanged="CalcularTotal"></telerik:RadCheckBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Width="30px" />
                        <ItemStyle HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn HeaderText="Banco" UniqueName="BANCO_GI" DataField="BANCO_GI" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="50px" />
                        <ItemStyle Width="50px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Tercero" UniqueName="TERCERO" DataField="TERCERO" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px" />
                        <ItemStyle Width="70px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Beneficiario" UniqueName="BENEFICIA" DataField="BENEFICIA" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="250px" />
                        <ItemStyle Width="250px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Factura" UniqueName="FACTURA" DataField="FACTURA">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px" />
                        <ItemStyle Width="70px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="DiasV" UniqueName="DIAS_VEN" DataField="DIAS_VEN" ItemStyle-Font-Size="8pt" ReadOnly="true" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="DVcto" runat="server" Text='<%# Eval("DIAS_VEN")%>' Width="70px" Font-Size="8pt" NumberFormat-DecimalDigits="0">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right" />
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Width="70px" Font-Size="8pt" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn HeaderText="Cta" UniqueName="MODELO" DataField="MODELO" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="60px" />
                        <ItemStyle Width="60px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn HeaderText="Valor" UniqueName="VALOR" DataField="VALOR" DataType="System.Decimal" ReadOnly="true">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="VALOR" runat="server" Text='<%# Eval("VALOR")%>' Width="100px" Font-Size="8pt" DataFormatString="{0:###,##}" TabIndex="8">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <HeaderStyle BackColor="#00869E"  ForeColor="White" Font-Size="8pt" Width="100px" HorizontalAlign="Right"/>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right"/>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="USD" UniqueName="DOLARES" DataField="DOLARES" ItemStyle-Font-Size="8pt" ReadOnly="true" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="Dolares" runat="server" Text='<%# Eval("DOLARES")%>' Width="100px" Font-Size="8pt">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right" />
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Width="70px" Font-Size="8pt" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tasa" UniqueName="TASA" DataField="TASA" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="Tasa" runat="server" Text='<%# Eval("TASA")%>' Width="100px" Font-Size="8pt" Value="0" ClientEvents-OnValueChanged="demo.valueChanged" DataFormatString="{0:###,##0.00}" TabIndex="7" IncrementSettings-InterceptArrowKeys="False" IncrementSettings-InterceptMouseWheel="False" IncrementSettings-Step="0" NumberFormat-AllowRounding="False">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <ItemStyle Width="70px" Font-Size="8pt" HorizontalAlign="Right" />
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Width="70px" Font-Size="8pt" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Tot Pesos" UniqueName="PESOS" DataField="PESOS" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="ValorPesos" runat="server" Text='<%# Eval("PESOS")%>' Width="100px" Font-Size="8pt" DataFormatString="{0:###,##}" TabIndex="8" Value="0">
                            </telerik:RadNumericTextBox>
                        </ItemTemplate>
                        <ItemStyle Width="100px" Font-Size="8pt" HorizontalAlign="Right" />
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Right" Width="100px" Font-Size="8pt" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn HeaderText="Cd" UniqueName="CIUDAD" DataField="CIUDAD" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="CP" UniqueName="CTAXPAG" DataField="CTAXPAG" ReadOnly="true">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="5px" />
                        <ItemStyle Width="5px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Linea" UniqueName="LNA" DataField="LNA">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="70px" />
                        <ItemStyle Width="70px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn HeaderText="Observacion" UniqueName="OBSERVAC" DataField="OBSERVAC">
                        <HeaderStyle BackColor="#00869E" ForeColor="White" Font-Size="8pt" Width="200px" />
                        <ItemStyle Width="200px" Font-Size="8pt" />
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>
    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="false"></telerik:ReportViewer>
        <telerik:ReportViewer ID="ReportViewer2" runat="server" Visible="false"></telerik:ReportViewer>
    </div>


    <script type="text/javascript">
        function pageLoad() {
        }
        (function () {
            var demo = window.demo = {};
            demo.valueChanged = function (sender, args) {

                var headerdolar = $('#<%= this.RdDetalle.ClientID %>').find('input:text[id$="Dolares"]');
                var res = sender._clientID.split("_");
                var IdDolares = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_Dolares";
                var IdValPesos = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_ValorPesos";
                if (headerdolar.length > 0) {
                    var wdoalres = $find(IdDolares);
                    var wtasa = $find(sender._clientID);
                    var total = wdoalres._value * sender._value;

                    document.getElementById(IdValPesos).value = Math.round(total, 0);
                }
                CalcularTotal();
            };

        })();


        function CalcularTotal(sender, args)
        {

            var index = 04;
            var sumtotal = 0;
            var masterTable = $find("<%=RdDetalle.ClientID%>").get_masterTableView();
            var cellText;
            var TotPeso = "";
            for (var i = 0; i < masterTable.get_dataItems().length; i++){
                 var valor = masterTable.get_dataItems()[i].findElement("VALOR");
                 var ValorPes = masterTable.get_dataItems()[i].findElement("ValorPesos");
                 if (ValorPes.value == "0"){
                     masterTable.get_dataItems()[i].findElement("ValorPesos").value = valor.value;
                 }
                 else{
                     TotPeso = ValorPes.value.replaceAll(",", "");
                }

                 var chek = masterTable.get_dataItems()[i].findElement("Sel");

                 if (chek.control._checked) {
                     if (TotPeso != 0) {
                         
                         var val = TotPeso.replaceAll(",", "");
                         sumtotal = sumtotal + parseFloat(TotPeso.replaceAll(",", ""));
                     }

                 }

             }

             document.getElementById('ctl00_MainContent_TotalPagar').value = sumtotal;
         }

    </script>

    <script type="text/javascript">

        $(document).ready(function () {
            /* Aquí podría filtrar que controles necesitará manejar,
             * en el caso de incluir un dropbox $('input, select');
             */
            tb = $('input,select');

            $(tb).keydown(enter2tab);
        });

        function enter2tab(e) {
            if (e.keyCode == 13) {
                cb = parseInt($(this).attr('tabindex'));

                if ($(':input[tabindex=\'' + (cb + 1) + '\']') != null) {
                    $(':input[tabindex=\'' + (cb + 1) + '\']').focus();
                    $(':input[tabindex=\'' + (cb + 1) + '\']').select();
                    e.preventDefault();
                    return false;
                }
            }
        }
    </script>
</asp:Content>
