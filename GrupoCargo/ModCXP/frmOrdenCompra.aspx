<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmOrdenCompra.aspx.cs" Inherits="GrupoCargo.ModCXP.frmOrdenCompra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Orden de compra" llave="DOCUMENTO,NUMERO_CPB" selectquery="DOCUMENTO,NUMERO_CPB,TERCERO" CodigosGen="023" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Documento:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Consecutivo:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUMERO_CPB" MaxLength="15" runat="server" Width="270px" ReadOnly="true">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Proveedor:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Valor Total:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnVALOR_TO" runat="server" Width="270px" NumberFormat-DecimalSeparator="," Value="0">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="Fecha:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadDatePicker ID="RdteFECHA" runat="server" Width="270px" MinDate="1900-01-01" DateInput-DisplayDateFormat="dd-MMM-yyyy">
            </telerik:RadDatePicker>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Observacion:" runat="server" Width="200px">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOBSERVACIO" runat="server" Width="270px" TextMode="MultiLine">
            </telerik:RadTextBox>
        </div>
        <%-- <div class="col-md-6">
            <asp:Label ID="Label10" Text="Dolares" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadCheckBox ID="chekDOLARES" runat="server" Font-Size="14px"></telerik:RadCheckBox>
        </div> --%>
    </div>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="023" CampXDefect="DOCUMENTO=OC;ADICIONAL=''" TipoDocument="DOCUMENTO:NUMERO_CPB" CampXDefectcab="DOLARES=0;REVISADO=0;BLOQUEAR=0" />
    </div>


    <%--    <script type='text/javascript'>

        function pageLoad() {

            var cantnuevo = $get('ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_CANTIDAD_CANTIDAD');
            var valornuevo = $get('ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_VALOR_VALOR');
            var CANTIDAD = $get('ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_ctl04_CANTIDAD');
            var VALOR = $get('ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_ctl04_VALOR');
            CANTIDARNTX = CANTIDAD;
            VALORRNTX = VALOR;
            cantnuevontxt = cantnuevo;
            valornuevontxt = valornuevo;
        };

        (function () {
            var demo = window.demo = {};
            demo.valueChanged = function (sender, args) {
                if (document.getElementById("ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_ctl04_SUBTOTAL") != null) {
                    document.getElementById("ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_ctl04_SUBTOTAL").value = CANTIDARNTX.value * VALORRNTX.value;
                }
                document.getElementById("ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO_ctl00_SUBTOTAL_SUBTOTAL").value = cantnuevontxt.value * valornuevontxt.value;

                //VALOR.set_value((CANTIDAD.get_value()) + 11);
            }
        })();
    </script>--%>

    <%--    <script type ='text/javascript'>
function SumarColumna() {
 
    var suma = 0;
    var dataItems = $find('ctl00_MainContent_UcGeneralGrid_rgvORDEN_CO').get_masterTableView().get_dataItems();
    for (var i = 0; i < dataItems.length; i++)
    {
        var consul = dataItems[i].get_cell("DESCRIPCIO").innerText.replace("\n", "");;
        con = consul;
        if (consul == 'A')
        {
            suma = parseInt(suma) + parseInt(dataItems[i].get_cell("VALOR_TO").innerText);
        }
    }
    document.getElementById('ctl00_MainContent_RtxnVALOR_TO').value = suma;
}
      </script>
    <asp:Button ID="Button1" runat="server" Text="Button" OnClientClick="SumarColumna()" />--%>
</asp:Content>
