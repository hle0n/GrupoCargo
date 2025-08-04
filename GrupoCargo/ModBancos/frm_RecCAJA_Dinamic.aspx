<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frm_RecCAJA_Dinamic.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_RecCAJA_Dinamic" %>

<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true" CloseButtonToolTip="Cerrar ventana" ShowCloseButton="true"
        EnableShadow="true" Position="Center" Animation="FlyIn" Title="Sistema de notificaciones" VisibleTitlebar="true" AutoCloseDelay="0" Width="500PX">
    </telerik:RadNotification>
    <h3 class="encabezado">
        <asp:Label ID="lblTitulo" runat="server" Text="Recaudo Recibos de Caja"></asp:Label></h3>
<%--<asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>--%>
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="lblFechaProceso" Text="Fecha proceso" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadDatePicker ID="rdpFechaProceso" runat="server" Width="200px"></telerik:RadDatePicker>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lbllinea" Text="Línea" runat="server"  Width="150px">
                </asp:Label>
                <telerik:RadComboBox runat="server" ID="cbolinea" Width="200px" EnableLoadOnDemand="true" MarkFirstMatch="true" DropDownWidth="200px"  OnItemsRequested="cbolinea_ItemsRequested"
                    EmptyMessage="Seleccione la línea" >
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblCliente" Text="Cliente" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadComboBox runat="server" ID="cboCliente" Width="200px" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Digite el cliente"
                    DropDownWidth="450px" OnItemsRequested="cboCliente_ItemsRequested" >
                </telerik:RadComboBox>
            </div>

            <div class="col-md-3">
                <asp:Label ID="lblBanco" Text="Banco" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadComboBox runat="server" ID="cboBanco" Width="200px" EnableLoadOnDemand="true" MarkFirstMatch="true" EmptyMessage="Digite el banco"
                    OnItemsRequested="cboBanco_ItemsRequested" OnSelectedIndexChanged="cboBanco_SelectedIndexChanged" DropDownAutoWidth="Enabled">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblPuerto" Text="Puerto factura" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadComboBox runat="server" ID="cboPuerto" Width="200px" EnableLoadOnDemand="true" MarkFirstMatch="true" DropDownAutoWidth="Enabled"
                    EmptyMessage="Digite el puerto" Filter="Contains" OnItemsRequested="cboPuerto_ItemsRequested" >
                </telerik:RadComboBox>
            </div>
       
            <div class="col-md-3">
                <asp:Label ID="Label20" Text="RteFte:" runat="server" Width="150px"></asp:Label>
                <telerik:RadComboBox ID="cboRTEFTE" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true"  EmptyMessage="Seleccione..." ItemType="input" DropDownWidth="300" Font-Size="8pt" >
                </telerik:RadComboBox>
            </div>

           <div class="col-md-3">
                <asp:Label ID="lblmoneda" Text="Moneda" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox runat="server" EnableLoadOnDemand="true" ID="cbomoneda" Width="200px"
                    DropDownWidth="260px" EmptyMessage="Digite la moneda" AutoPostBack="true" OnSelectedIndexChanged="cbomoneda_SelectedIndexChanged"
                    Filter="Contains" OnItemsRequested="cbomoneda_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label19" Text="Tasa:" runat="server" Width="150px"></asp:Label>
                <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" OnItemsRequested ="cboTASA_ItemsRequested" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cboTASA_SelectedIndexChanged" AutoPostBack="true">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblDeposito" Text="Valor Deposito" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadNumericTextBox ID="txtDeposito" runat="server" CssClass="form-control" Width="200px" Type="Number" EmptyMessage="0.0">
                    <EnabledStyle HorizontalAlign="Right" />
                    <NumberFormat DecimalDigits="2" />
                </telerik:RadNumericTextBox>
            </div> 
            <div class="col-md-3">
                <asp:Label ID="Label2" Text="Fecha de Consignacion" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadDatePicker ID="RdFechaConsigna" runat="server" Width="200px"></telerik:RadDatePicker>
            </div>
            <div class="col-md-3">
                <asp:Label ID="lblDiferenciaTotal" Text="Diferencia" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadNumericTextBox runat="server" ID="txtDiferenciaTotal" Value="0" Width="200px"></telerik:RadNumericTextBox>
            </div>        
             <div class="col-md-3">
                <asp:Label ID="Label1" Text="Aplica TRM Factura" runat="server" CssClass="text-left" Width="150px"></asp:Label>
                <telerik:RadCheckBox ID="RadchkTRM" runat="server" Width="200px" ></telerik:RadCheckBox>
            </div>
             <div class="col-md-3">
                <telerik:RadCheckBox ID="RadchkICA" runat="server" Text="Retencion ICA"  Width="150px" ></telerik:RadCheckBox>
                <telerik:RadCheckBox ID="RadchkIVA" runat="server" Text="Retencion IVA"  Width="200px" ></telerik:RadCheckBox>
            </div>
        </div>
        <div class="row" >
            <div class="col-md-3">
                <asp:Button ID="btnVerifica" runat="server" BackColor="#006699" ForeColor="White"  Text="Verificar Valores" OnClick="btnVerifica_Click" Width="200px"></asp:Button>
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnFiltro" runat="server" BackColor="#006699" ForeColor="White"  Text="Filtrar Seleccionados" OnClick="btnFiltro_Click" Width="200px"></asp:Button>
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnGrabar" runat="server" BackColor="#006699" ForeColor="White"  Text="Grabar Informacion" OnClick="btnGrabar_Click" Width="200px"></asp:Button>
            </div>
        </div>

        <div >
            <asp:Panel runat="server" Height="15px"></asp:Panel>            
        </div>
        <div>
            <asp:GridView runat="server" ID="RdCartera" AutoGenerateColumns="False" DataKeyNames="DOCUMENTO,NUM_FAC" CellPadding="4" ForeColor="#333333" GridLines="None" OnPreRender="RdCartera_PreRender">
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" ForeColor="White" Font-Size="8pt" Font-Names="verdana"  HorizontalAlign="Center"/>
                <RowStyle HorizontalAlign="Right" />
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:TemplateField HeaderText="Sel">
                        <ItemTemplate>
                            <asp:CheckBox ID="Sel" runat="server" OnCheckedChanged="Sel_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField  HeaderText="Dcto" DataField="DOCUMENTO" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Width="60px"  />
                    <asp:BoundField  HeaderText="Numero" DataField="NUM_FAC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Width="70px"  />
                    <asp:BoundField  HeaderText="TasaFct"  DataField="TASA_FACT" DataFormatString="{0:N2}" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Width="70px"  />
                    <asp:TemplateField HeaderText="Tasalna" ItemStyle-Font-Names="verdana" HeaderStyle-Width="70px" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="Tasalna" Text='<%# Eval("TASA_LNA")%>'  Width="70px"  onkeypress="return filterFloat(event,this)" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField  HeaderText="USD" DataField="USD" DataFormatString="{0:N2}" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Width="100px"  />
                    <asp:BoundField  HeaderText="COP"  DataField="VALOR" DataFormatString="{0:N2}"  ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" HeaderStyle-Width="130px" />
                    <asp:BoundField  HeaderText="Saldo"  DataField="SALDO" DataFormatString="{0:N2}"  ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt"  HeaderStyle-Width="130px" />
                    <asp:TemplateField HeaderText="Abono USD" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" >
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="Abonousd" Text='<%# Eval("ABONOUSD", "{0:N2}")%>'  Width="80px" TextMode="Number" OnTextChanged="Abonousd_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Abono COP" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right" >
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="Abonocop" Text='<%# Eval("ABONOCOP", "{0:#,##0.00}")%>'  Width="110PX" AutoPostBack="true" OnTextChanged="Abonocop_TextChanged"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Dif. Cambio" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="DifCambio" Text='<%# Eval("DIFERCAMBIO", "{0:N2}")%>' Width="110PX" ReadOnly="true" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vr Rfte" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="ValRteFte" Text='<%# Eval("VALORRET", "{0:N2}")%>'  Width="110PX" OnTextChanged="ValRteFte_TextChanged"  AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vr RtIVA" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="ValRteIVA" Text='<%# Eval("VALORRETIVA", "{0:N2}")%>'  Width="110PX" OnTextChanged="ValRteIVA_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vr RtICA" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="ValRetICA" Text='<%# Eval("VALORRETICA", "{0:N2}")%>'  Width="110PX" OnTextChanged="ValRetICA_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Causal" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:DropDownList ID="drpCausas" runat="server" Width="150px" OnInit="drpCausas_Init"></asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vr Causal" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="ValOtrCausal" Text='<%# Eval("OTROCAUSAL", "{0:N2}")%>'  Width="110PX" OnTextChanged="ValOtrCausal_TextChanged" TextMode="Number"> </asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vr Pagado" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="VrPagado" Text='<%# Eval("VALORPAGADO", "{0:#,##0.00}")%>'  Width="120px" OnTextChanged="VrPagado_TextChanged" AutoPostBack="true"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Difer" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="Diferencia" Text='<%# Eval("DIFERENCIA", "{0:N2}")%>'  Width="70px" ></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
               </Columns>
           </asp:GridView>
        </div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="true" ParametersAreaVisible="true"></telerik:ReportViewer>
<%--    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="cboTASA" EventName="SelectedIndexChanged" />
    </Triggers>
</asp:UpdatePanel>--%>



<%--<asp:UpdatePanel runat="server" ID="updpnl2">
    <ContentTemplate>
        <div>
            <telerik:ReportViewer ID="ReportViewer1" runat="server" Visible="true" ParametersAreaVisible="true"></telerik:ReportViewer>
        </div>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnGrabar" EventName="Click" />
    </Triggers>
</asp:UpdatePanel>--%>

<script src="https://code.jquery.com/jquery.min.js"></script>
    <script type="text/javascript">
        $(function () {
            $("#RdCartera").find("input[type='text']").keydown(function (event) {
                if ((event.keyCode == 40 || event.keyCode == 13)) {
                    event.preventDefault(); //to skip default behavior of the enter key
                    var td = $(this).parent().next("td");
                    if (td.length > 0) {
                        td.find("input[type='text']").focus();
                    } else {
                        //if it is the last one, go to next tr, and find the first textbox
                        var tr = $(this).parent().parent().next("tr");
                        if (tr.length > 0) {
                            tr.find("td").first().find("input[type='text']").focus();
                        }
                    }
                }
            })
        });
    </script>

    <script language="javascript">
        function filterFloat(evt, input) {
            // Backspace = 8, Enter = 13, ‘0′ = 48, ‘9′ = 57, ‘.’ = 46, ‘-’ = 43
            var key = window.Event ? evt.which : evt.keyCode;
            var chark = String.fromCharCode(key);
            var tempValue = input.value + chark;
            if (key >= 48 && key <= 57) {
                if (filter(tempValue) === false) {
                    return false;
                } else {
                    return true;
                }
            } else {
                if (key == 8 || key == 13 || key == 46 || key == 0) {
                    return true;
                } else {
                    return false;
                }
            }
        }
        function filter(__val__) {
            var preg = /^([0-9]+\.?[0-9]{0,2})$/;
            if (preg.test(__val__) === true) {
                return true;
            } else {
                return false;
            }

        }
    </script>

   <script type="text/javascript">

       function pageLoad() {
       }
       (function () {
           var demo = window.demo = {};

           demo.valueChanged = function (sender, args) {
               var res = sender._clientID.split("_");
               if (res.length == 7) {
                   var IdAbonousd = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5] + "_Abonousd";
                   var IdAbonocop = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_" + res[5] + "_Abonocop";

                   var wval = sender.value;
                   var wAbonousd = $(".js_Abonousd");
                   var wAbonocop = $(".js_Abonocop");
                   var wtasalna = $(".js_Tasalna");

                   var wAbusd = wAbonousd.val().replace(",", "");
                   var wAbcop = wAbonocop.val().replace(",", "");
                   var wtlna = wtasalna.val().replace(",", "");

                   if (res.length > 0) {
                       //var wjporc = $(".js_porc")
                       //var wporc = wjporc.val().split("%", 1);
                       //var prc = parseFloat(wporc[0]);

                       if ((isNaN(wAbonousd))) {
                           wAbonocop = 0;
                       }
                       else {
                           wAbonocop = Math.round((wAbusd * wtlna), 0);
                       }

                       document.getElementById(IdAbonocop).value = wAbonocop;
                   }
               }
               if (res.length == 6) {
                   var IdAbonousd = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_Abonousd";
                   var IdAbonocop = res[0] + "_" + res[1] + "_" + res[2] + "_" + res[3] + "_" + res[4] + "_Abonocop";

                   var wval = sender.value;
                   var wAbonousd = $(".js_Abonousd");
                   var wAbonocop = $(".js_Abonocop");
                   var wtasalna = $(".js_Tasalna");

                   var wAbusd = wAbonousd.val().replace(",", "");
                   var wAbcop = wAbonocop.val().replace(",", "");
                   var wtlna = wtasalna.val().replace(",", "");

                   if (res.length > 0) {
                       //var wjporc = $(".js_porc")
                       //var wporc = wjporc.val().split("%", 1);
                       //var prc = parseFloat(wporc[0]);

                       if ((isNaN(wAbonousd))) {
                           wAbonocop = 0;
                       }
                       else {
                           wAbonocop = Math.round((wAbusd * wtlna), 0);
                       }

                       document.getElementById(IdAbonocop).value = wAbonocop;
                   }
               }
           };

       })();


   </script>
</asp:Content>