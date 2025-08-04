<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmTerceros.aspx.cs" Inherits="GrupoCargo.GeneralDatos.frmTerceros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="TERCEROS" llave="TERCERO" selectquery="TERCERO,TER_RAZONS" CodigosGen="040" CamposRequerid="TER_TIPOID,TERCERO,TER_RAZONS,TER_DIR_DI,TER_DIRECC,TER_CIUDAD,TER_REGIVA,TER_EMAIL" />
    </div>
    <asp:HiddenField ID="hdfTERCERO" runat="server" />
    <asp:HiddenField ID="hdfEMAILTERCERO" runat="server" />
    <asp:HiddenField ID="hdfVALIDACIONFORMATO" runat="server" />
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label16" Text="Tipo Dcto" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_TIPOID" runat="server" AppeFndDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label18" Text="Tercero" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RNtxTERCERO" runat="server" Width="263px" DataType="System.Int32" NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" OnTextChanged="RNtxTERCERO_TextChanged" AutoPostBack="true" ></telerik:RadNumericTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label17" Text="Razon Social:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_RAZONS" runat="server" Width="263px" OnTextChanged="RTxtTER_RAZONS_TextChanged" AutoPostBack="true" ></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label20" Text="Digito Verf." runat="server" Width="100px">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RTxnTER_DIGVER" runat="server" Width="263px" DataType="System.Int32" NumberFormat-DecimalDigits="0" MaxLength="1"></telerik:RadNumericTextBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label19" Text="Direccion DIAN:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_DIR_DI" runat="server" Width="241px" ReadOnly="true"></telerik:RadTextBox>
                <asp:ImageButton ID="Ibntdir" runat="server" ImageUrl="~/Images/ubicacion2.jpg" Height="17px" Width="17px" OnClick="Ibntdir_Click" MaxLength="200" />
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label3" Text="Direccion Tercero:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_DIRECC" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label1" Text="Telefono:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_TELEFO" runat="server" Width="263px" MaxLength="25"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label2" Text="Ciudad:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_CIUDAD" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" EmptyMessage="Seleccione...">
                </telerik:RadComboBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label4" Text="Tipo Contribuyente:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_TIPCON" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label23" Text="No. Resolucion:" runat="server" Width="100px" EmptyMessage="">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RtxnTER_RESOLU" runat="server" Width="263px" MaxLength="10" DataType="System.Int32" NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0"></telerik:RadNumericTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label13" Text="Fecha:" runat="server" Width="100px" EmptyMessage="Seleccione fecha de obligacion...">
                </asp:Label>
                <telerik:RadDateTimePicker ID="RdteTER_FECHA" Width="263px" runat="server">
                </telerik:RadDateTimePicker>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label21" Text="Regimen IVA:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_REGIVA" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label22" Text="Tipo Empresa:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTIPO_ENT" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label24" Text="Tipo Tercero:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTIPOTERCER" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label9" Text="ICA:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadNumericTextBox ID="RTxnICA" runat="server" Width="263px" Value="0"></telerik:RadNumericTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label25" Text="Actv Economica:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboACT_ECO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested" DropDownWidth="300">
                </telerik:RadComboBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label26" Text="Cod CIIU:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtCOD_CIIU" runat="server" MaxLength="8" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label27" Text="Email Tercero:" runat="server" Width="100px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_EMAIL" runat="server" MaxLength="230" Width="240px" ReadOnly="true"></telerik:RadTextBox>
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/emailter.png" Height="17px" Width="17px" OnClick="ImageButton1_Click" MaxLength="200" />
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label5" Text="Activo:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboACTIVO" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label6" Text="Empr Juridica:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_JURI" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label7" Text="Responsabilidad Fiscal:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_RESFIS" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label8" Text="Regimen Fiscal:" runat="server" Width="150px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_REGFIS" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label10" Text="Tributos de responsable el cliente:" runat="server" Width="263px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_TRIBUTO" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label11" Text="Matriula Mercantil:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_MATRIC" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label12" Text="Código Postal:" runat="server" Width="180px">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_CODPOS" runat="server" Width="263px"></telerik:RadTextBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label14" Text="Tipo de Identificación:" runat="server" Width="263px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_NITIPO" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label15" Text="Código País:" runat="server" Width="263px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_CODPAI" runat="server" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested">
                </telerik:RadComboBox>
            </div>
            <div class="col-md-3">
                <asp:Label ID="Label28" Text="Código Departamento:" runat="server" Width="263px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_CODDPT" runat="server" AutoPostBack="true" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" OnSelectedIndexChanged="coddpto_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div>
        </div> 
        <div class="row">
            <div class="col-md-3">
                <asp:Label ID="Label29" Text="Código de Ciudad:" runat="server" Width="263px">
                </asp:Label>
                <telerik:RadComboBox ID="cboTER_CODUNICO" runat="server" AutoPostBack="true" Width="263px" EmptyMessage="Seleccione..." AppendDataBoundItems="true" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested_codciu" OnSelectedIndexChanged="codciu_SelectedIndexChanged">
                </telerik:RadComboBox>
            </div> 
            <div class="col-md-3">
                <asp:Label ID="Label30" Text="Código Municipio:" runat="server" Width="180px" Visible="false">
                </asp:Label>
                <telerik:RadTextBox ID="RTxtTER_CODCIU" runat="server" Width="263px" Visible="false"></telerik:RadTextBox>
            </div>
        </div> 
        </div>
        <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
            Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
            Position="Center" ShowCloseButton="true">
        </telerik:RadNotification>
        <div>
            <Fam:GeneralGrid runat="server" ID="UcGeneralGrid"  CampXDefectcab="TER_FAX=;TER_AAEREO=;TER_NOMB1=;TER_NOMB2=;TER_APEL1=;TER_APEL2=;TER_ENTID=;TER_SIGLA=;TER_CODIGO=;TER_FEMOVI=?D;TER_NITS=;TIPO_CTR=0;COD_ASO=;BLOQUEAR=0" />
        </div>
    </div>


    <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true" DestroyOnClose="false" VisibleOnPageLoad="false" EnableViewState="false" Width="100%" Height="300px">
        <Windows>
            <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" ShowContentDuringLoad="false" Width="1340px"
                Height="250" Title="Direcciones" Behaviors="Default">

                <ContentTemplate>
                    <telerik:RadAjaxLoadingPanel runat="server" ID="gridLoadingPanel"></telerik:RadAjaxLoadingPanel>

                    <telerik:RadNotification RenderMode="Lightweight" ID="RadNoti" runat="server" Width="405px"
                        EnableShadow="true" AutoCloseDelay="6000"
                        Position="TopCenter" ShowCloseButton="true" ContentIcon="warning">
                    </telerik:RadNotification>


                    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
                        <%-- <td>--%>
                        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="DIRECCION:"></asp:Label><%--</td>--%>
                    </asp:Panel>


                    <div style="height: 10px"></div>


                    <div runat="server" id="div1" class="row">
                        <div class="col-md-11">
                            <div style="float: left; width: 25%">
                                <telerik:RadComboBox ID="cbonomenclat" runat="server" AppendDataBoundItems="true" Width="100%" EnableLoadOnDemand="true" EmptyMessage="Nomenclatura..." OnItemsRequested="cboGeneral_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cbonomenclat_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </div>
                            <div style="float: left; width: 25%">
                                <telerik:RadTextBox ID="RtxtnombreClat" MaxLength="25" runat="server" Width="100%" AutoPostBack="true" EmptyMessage="Nombre" OnTextChanged="RtxtnombreClat_TextChanged">
                                </telerik:RadTextBox>
                            </div>
                            <div style="float: left; width: 25%">
                                <telerik:RadNumericTextBox ID="RNtxtnumero" MaxLength="4" runat="server" AppendDataBoundItems="true" Width="100%" EnableLoadOnDemand="true" EmptyMessage="Numero..." AutoPostBack="true" OnTextChanged="RNtxtnumero_TextChanged"></telerik:RadNumericTextBox>
                            </div>


                            <div style="float: left; width: 25%">
                                <telerik:RadComboBox ID="cboletra" MaxLength="5" runat="server" Width="100%" EmptyMessage="Letra..." AutoPostBack="true" OnSelectedIndexChanged="cboletra_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="A" />
                                        <telerik:RadComboBoxItem Text="B" />
                                        <telerik:RadComboBoxItem Text="BIS" />
                                        <telerik:RadComboBoxItem Text="C" />
                                        <telerik:RadComboBoxItem Text="D" />
                                        <telerik:RadComboBoxItem Text="E" />
                                        <telerik:RadComboBoxItem Text="F" />
                                        <telerik:RadComboBoxItem Text="G" />
                                        <telerik:RadComboBoxItem Text="H" />
                                        <telerik:RadComboBoxItem Text="I" />
                                        <telerik:RadComboBoxItem Text="J" />
                                        <telerik:RadComboBoxItem Text="K" />
                                        <telerik:RadComboBoxItem Text="L" />
                                        <telerik:RadComboBoxItem Text="M" />
                                        <telerik:RadComboBoxItem Text="N" />
                                        <telerik:RadComboBoxItem Text="O" />
                                        <telerik:RadComboBoxItem Text="P" />
                                        <telerik:RadComboBoxItem Text="Q" />
                                        <telerik:RadComboBoxItem Text="R" />
                                        <telerik:RadComboBoxItem Text="S" />
                                        <telerik:RadComboBoxItem Text="T" />
                                        <telerik:RadComboBoxItem Text="U" />
                                        <telerik:RadComboBoxItem Text="V" />
                                        <telerik:RadComboBoxItem Text="W" />
                                        <telerik:RadComboBoxItem Text="X" />
                                        <telerik:RadComboBoxItem Text="Y" />
                                        <telerik:RadComboBoxItem Text="Z" />
                                    </Items>
                                </telerik:RadComboBox>
                            </div>
                        </div>
                    </div>



                    <div style="height: 15px"></div>

                    <div class="row" style="width: 1340px">
                        <div class="col-md-3" style="width: 1340px">
                            <div style="float: left">
                                <telerik:RadTextBox ID="RtxtDirGen" runat="server" Width="395px" ReadOnly="true" EnableViewState="true"></telerik:RadTextBox>
                            </div>
                            <asp:ImageButton ID="Ibtnquitarcrarater" runat="server" ImageUrl="~/Images/quitar.png" Width="35px" Height="20" MaxLength="200" OnClick="Ibtnquitarcrarater_Click" />

                            <div style="height: 10px"></div>
                        </div>
                    </div>


                    <div class="row">
                        <div class="col-md-3">
                            <asp:Button ID="BtnGenerar" runat="server" Text="GENERAR" CssClass="btn btn-primary" Width="375px" Visible="true" BackColor="#00869E" ForeColor="#ffffff" Font-Bold="true" OnClick="BtnGenerar_Click" />
                        </div>
                    </div>

                </ContentTemplate>
            </telerik:RadWindow>
            <telerik:RadWindow runat="server" ID="VentanaCorreos" Width="900px" Height="500px">
                <ContentTemplate>
                    <asp:PlaceHolder ID="placeholder" EnableViewState="true" runat="server" ViewStateMode="Enabled">
                        <h3 id="h3cabeza" runat="server" style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
                            <asp:Label ID="CorreosTerceros" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Correos Terceros"></asp:Label>
                        </h3>
                    </asp:PlaceHolder>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Button ID="AgregarCorreos" runat="server" Text="AGREGAR" CssClass="btn btn-primary" Width="375px" Visible="true" BackColor="#00869E" ForeColor="#ffffff" Font-Bold="true" OnClick="AgregarCorreos_Click" />
                        </div>
                    </div>

                </ContentTemplate>
            </telerik:RadWindow>

        </Windows>
    </telerik:RadWindowManager>
    <script type="text/javascript">
        function openRadWindow() {
            var radwindow = $find('<%=RadWindow1.ClientID %>');
            radwindow.show();
        }
        function closeWin() {
            var Wradwindow = $find('<%=RadWindow1.ClientID %>');
            var btnsalir = $find('<%=BtnGenerar.ClientID %>');

            btnsalir.click();
            Wradwindow.close();
        }
        function openRadWindowEmails() {
            var ventana = $find('<%=VentanaCorreos.ClientID %>');
            ventana.show();
        }

        
    </script>


</asp:Content>

