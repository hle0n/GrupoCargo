<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GeneralGrid.ascx.cs" Inherits="GrupoCargo.UserControl.GeneralGrid" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GeneralGrid.ascx.cs" Inherits="ULS.Portal.UserControl.GeneralGrid" ValidateRequestMode="Disabled"  %>--%>
<style type="text/css">
    .auto-style1 {
        height: 49px;
    }

    .auto-style2 {
        height: 20px;
    }

    .auto-style3 {
        color: #FFFFFF;
    }

    .icon {
        fill: black;
    }
</style>

<div style="height: 20px"></div>
<div>
    <meta charset="utf-8" />
    <asp:PlaceHolder runat="server"></asp:PlaceHolder>

    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"></telerik:RadAjaxManager>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>
    <telerik:RadNotification ID="mensaje" runat="server"></telerik:RadNotification>
    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" EnableShadow="true" EnableViewState="false" VisibleOnPageLoad="false" DestroyOnClose="true">
    </telerik:RadWindowManager>
    <asp:Panel ID="Panelgriddet" runat="server">
        <div class="demo-container no-bg">
            <div id="Divmensaje" style="visibility: hidden; background-position: left center; position: relative; left: 50%; padding: 10px 10px 10px 25px; display: inline-block; font-size: medium; font-weight: normal; color: #076797; background-color: #CCFFFF; border: thin solid #00CCFF; background-image: url('http://localhost:64342/Images/Signoexclama.jpg'); background-repeat: no-repeat; border-bottom-left-radius: 15px; border-top-right-radius: 15px"></div>
            <telerik:RadAsyncUpload ID="RadAsyncUpadjun" runat="server" TemporaryFolder="C:\windows\temp" Visible="false" Width="350px"
                AllowedFileExtensions=".jpeg,.jpg,.png,.doc,.docx,.xls,.xlsx,.rar,.pdf,.msg" Culture="es-CO" MultipleFileSelection="Automatic">
                <Localization Select="Adjuntar" Cancel="Cancelar" Remove="Quitar" />
            </telerik:RadAsyncUpload>
            <asp:ImageButton ID="BtnAdjuntar" runat="server" ImageAlign="Left" Visible="false" ImageUrl="~/Images/adjuntar.png" Height="43px" Width="67px" OnClientClick="ShowExisting2();return false" CssClass="icon" />
            <%--    <asp:Panel ID="PNrapagetab" runat="server">--%>
            <telerik:RadTabStrip RenderMode="Lightweight" runat="server" ID="RadTabStrip1" Orientation="HorizontalTop" Width="100%"
                SelectedIndex="0" MultiPageID="RadMultiPage1" EnableViewState="true">
            </telerik:RadTabStrip>
            <telerik:RadMultiPage runat="server" ID="RadMultiPage1" SelectedIndex="0"
                CssClass="multiPage" Width="100%" EnableViewState="true">
            </telerik:RadMultiPage>
            <%--        </asp:Panel>--%>

            <div class="auto-style2"></div>
            <div class="nav-justified" style="text-align: center;">
            </div>
        </div>
    </asp:Panel>
    <div class="auto-style1" style="float: left">

        <asp:Button ID="Btnuevo" runat="server" Text="Nuevo" OnClick="Btnuevo_Click" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" />
        <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClientClick="return onSaveButtonClick()" OnClick="BtnGuardar_Click" ValidationGroup="lookupedit" CausesValidation="true" />    
        <asp:ImageButton ID="BtnEmail" runat="server" Visible="false" ImageUrl="~/Images/ImgEmail.jpg" Height="43px" Width="67px" OnClientClick="ShowExisting1();return false" CssClass="icon" />
        <asp:ImageButton ID="BtnReporte" runat="server" Visible="false" ImageUrl="~/Images/prinreport.png" Height="43px" Width="67px" OnClientClick="ShowExisting2();return false" />

        <div style="height: 10px"></div>

    </div>
    <div runat="server" id="divcopiargrid" style="width: 160px; float: left; background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 5px; color: #FFFFFF; text-align: center; vertical-align: central; padding: 0.3% 0; margin: 0px 0px 0px 3px" visible="false">
        <telerik:RadComboBox ID="cbocopiargrid" Width="50px" runat="server" ForeColor="White" Label="Copiar Carga:" CssClass="auto-style3" AutoPostBack="True" BackColor="#00869E" BorderColor="#00869E" OnSelectedIndexChanged="cbocopiargrid_SelectedIndexChanged">
            <Items>
                <telerik:RadComboBoxItem runat="server" Text="0" Value="0" />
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
            </Items>
        </telerik:RadComboBox>
    </div>
</div>
<asp:Label ID="Resultado" runat="server" Text=""></asp:Label>
<telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" RenderMode="Lightweight" BackgroundPosition="Top" Width="10px" Height="10px" ToolTip="Buscando..." BorderStyle="None" Skin="Material">
</telerik:RadAjaxLoadingPanel>

<telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
    <Windows>
        <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Width="100%"
            Height="100%" Title="E-mail" Behaviors="Default" MaxWidth="1000" MaxHeight="300">
        </telerik:RadWindow>
    </Windows>
</telerik:RadWindowManager>


<telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager3" runat="server" EnableShadow="true" DestroyOnClose="true" VisibleOnPageLoad="false" EnableViewState="false">
    <Windows>
        <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow2" runat="server" ShowContentDuringLoad="false" Width="100%"
            Height="100%" Title="Adjuntar Archivos" Behaviors="Default">
        </telerik:RadWindow>
    </Windows>
</telerik:RadWindowManager>
<%--    <script type="text/javascript">
        function PrintReport() {
            var printFrame = document.getElementById("PrintFrame");
            printFrame.src = "PrintForm.aspx?tmp=" + new Date().getTime();
        }
  </script>
        <iframe id="PrintFrame" src="javascript:'';" style="visibility:hidden;" width="1"  height="1"></iframe>--%>
<%--<script>

    function PrintReport() {
        RtxCEN_COST_Input = CEN_COST_Input; var cboFACT_USD_Input = $get('ctl00_MainContent_cboFACT_USD_Input' + index);
        CEN_COST_Input; var cboFACT_USD_Input = $get('ctl00_MainContent_cboFACT_USD_Input' + index);
        div.style.visibility = 'hidden'
        if (RtxCEN_COST_Input.value == '')
        {
            var div = document.getElementById('Divmensaje');
            div.textContent = 'El campos es Requerido';
            var text = div.textContent;
            div.style.visibility = 'visible';
        };
    };
</script>--%>

<%--<script>
    function calcular()
    {
        var valor = $get('valor');
        var tasa = $get('tasa');
        var pesos = document.getElementById('pesos');
        pesos.innerText = valor * tasa
    }
</script>--%>
