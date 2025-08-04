<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmFctOtrosConceptos.aspx.cs" Inherits="GrupoCargo.ModFact.frmFctOtrosConceptos" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Facturacion Otros Conceptos" llave="DOCUMENTO,NUM_FAC" selectquery="TERCERO,FILE_NUM,DOCUMENTO,NUM_FAC" CodigosGen="035" FechaProceso="FECH_FAC;DOCUMENTO" />
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="Factura USD ?:" runat="server" Width="100px" Font-Size="9pt" TabIndex="1">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOLARES" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px"   Font-Size="8pt" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Documento:" runat="server" Width="100px" Font-Size="9pt" TabIndex="3">
            </asp:Label>
            <telerik:RadComboBox ID="cboDOCUMENTO" MaxLength="2" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="8pt"  OnItemsRequested="cboDOCUMENTO_ItemsRequested" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Consecutivo:" runat="server" Width="100px" Font-Size="9pt" TabIndex="5">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtNUM_FAC" MaxLength="8" runat="server" Width="270px" ReadOnly="true" Font-Size="8pt" TabIndex="6" >
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Tercero:" runat="server" Width="100px" Font-Size="9pt" TabIndex="7">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" AutoPostBack="true" TabIndex="8">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Sucursal:" runat="server" Width="100px" TabIndex="9">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUCUR_CLIE" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." TabIndex="10">
            </telerik:RadComboBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Moneda:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCURRENCY" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." OnSelectedIndexChanged="cboCURRENCY_SelectedIndexChanged"  AutoPostBack="true">
            </telerik:RadComboBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Tasa TRM:" runat="server" Width="100px" TabIndex="11">
            </asp:Label>
            <telerik:RadComboBox ID="cboTASA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" OnItemsRequested ="cboGeneral_ItemsRequested" EmptyMessage="Seleccione..." AutoPostBack="true" TabIndex="12">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="No. FILE" runat="server" Width="100px" TabIndex="13">
            </asp:Label>
            <telerik:RadComboBox ID="cboFILE_NUM" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true"  TabIndex="14">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Linea Maritima:" runat="server" Width="100px" Font-Size="9pt" TabIndex="15">
            </asp:Label>
            <telerik:RadComboBox ID="cboLINEA" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione ..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt" TabIndex="16">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Comentario:" runat="server" Width="100px" Font-Size="9pt" TabIndex="17">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtOBSERVAC" runat="server" Width="270px" Font-Size="8pt"  TabIndex="18">
            </telerik:RadTextBox>
        </div>
<%--        <div class="col-md-3">
            <asp:Label ID="Label6" Text="" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadCheckBox ID="XRchkCargar" runat="server" Text="Cargar informacion de Cntrs. " OnCheckedChanged="XRchkCargar_CheckedChanged"></telerik:RadCheckBox>
        </div>--%>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Dcto Fact Demoras:" runat="server" Width="150px" Font-Size="9pt" TabIndex="19">
            </asp:Label>
            <telerik:RadTextBox ID="XRtxtDCTO" runat="server" Width="270px" Font-Size="8pt"  TabIndex="20">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Numero Fact Demoras:" runat="server" Width="150px" Font-Size="9pt" TabIndex="21">
            </asp:Label>
            <telerik:RadTextBox ID="XRtxtNUMERO" runat="server" Width="270px" Font-Size="8pt" TabIndex="22">
            </telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label12" Text="" runat="server" Width="100px" Font-Size="9pt" TabIndex="23">
            </asp:Label>
            <telerik:RadCheckBox ID="XRchkComicion" runat="server" Text="Cargar Factura Demoras. " OnCheckedChanged="XRchkComicion_CheckedChanged" TabIndex="24"></telerik:RadCheckBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Total Pesos" runat="server" Width="100px" Font-Size="9pt" TabIndex="25">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTOT_PESOS" runat="server" Width="270px" NumberFormat-DecimalSeparator="," Font-Size="8pt" TabIndex="26" Value="0">
            </telerik:RadNumericTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label14" Text="Total USD:" runat="server" Width="100px" Font-Size="9pt" TabIndex="27">
            </asp:Label>
            <telerik:RadNumericTextBox ID="RtxnTOT_EQUIV" runat="server" Width="270px" NumberFormat-DecimalSeparator="," Font-Size="8pt" TabIndex="28" Value="0">
            </telerik:RadNumericTextBox>
        </div>
    </div>
 <%--   <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>--%>
    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="035" TipoDocument="DOCUMENTO:NUM_FAC" CampXDefect="BLOQUEAR=0;ANULADO=0;CATCXC=;FECH_FAC=?D" CampXDefectcab="BLOQUEAR=0;ANULADO=0;PUERTO=;RECALA=;AGENTEADU=;GRUPOCXC=;NROBL=;NROCNTR=;DESTINO=;LIBERADA=;OBSERVACIO=;BL_ORIG=;FAC_LNA=;CURRENCY=TRM" FechaProceso="FECH_FAC;DOCUMENTO" Imprirmir="true" NombreReport="ModFact.Rep_FactOtrC" Stiker="PDF_ModFact.Rep_FactOtrC;PDF_ModFact.Rep_FactOtrC;PDF_ModFact.Rep_FactOtrC"/>
    </div>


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

                if ($(':input[tabindex=\'' + (cb + 2) + '\']') != null) {
                    $(':input[tabindex=\'' + (cb + 2) + '\']').focus();
                    $(':input[tabindex=\'' + (cb + 2) + '\']').select();
                    e.preventDefault();
                    return false;
                }
            }
        }
    </script> 
</asp:Content>
