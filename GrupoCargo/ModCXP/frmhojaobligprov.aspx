<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmhojaobligprov.aspx.cs" Inherits="GrupoCargo.ModCXP.frmhojaobligprov" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="Panel1" runat="server"></asp:Panel>
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Hoja de vida del cliente" llave="TERCERO,SUCURSAL" selectquery="TERCERO,SUCURSAL,CONTACTO" CodigosGen="013" />
    </div>

    <%--    <div class="container-fluid">--%>
    <%--        <h3 style="background-color: #888; height: 35px !Important; border-radius: 5px; color: #FFFFFF">Hoja de vida del cliente</h3>--%>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label18" Text="Tercero" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTERCERO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="Sucursal:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboSUCURSAL" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" OnItemsRequested="cboGeneral_ItemsRequested" EmptyMessage="Seleccione...">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="Direccion:" runat="server" Width="100px">
            </asp:Label>

            <telerik:RadTextBox ID="RTxtDIRECCI" runat="server" Width="240px" ReadOnly="true"></telerik:RadTextBox>
            <asp:ImageButton ID="Ibntdir" runat="server" ImageUrl="~/Images/ubicacion2.jpg" Height="15px" Width="17px" OnClick="Ibntdir_Click" />

        </div>
    </div>

    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label4" Text="Forma de pago:" runat="server" Width="180px">
            </asp:Label>
            <telerik:RadComboBox ID="cboTIPO_PAGO" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione Mensaje..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Telefono:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtTELEFONO" runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label5" Text="Email:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtEMAIL" runat="server" Width="350px"></telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label6" Text="Ciudad de Cobro:" runat="server" Width="180px">
            </asp:Label>
            <telerik:RadComboBox ID="CboCIUDAD" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>

        </div>
        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Comercial:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="CboVENDEDOR" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label10" Text="Observacion:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtOBSERVACIO" runat="server" Width="350px"></telerik:RadTextBox>
        </div>
    </div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label9" Text="Cupo Credito:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtCUPO_CRED" runat="server" Width="250px"></telerik:RadTextBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label8" Text="Zona:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="CboZONA" runat="server" AppendDataBoundItems="true" Width="250px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label11" Text="Contacto:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtCONTACTO" runat="server" Width="350px"></telerik:RadTextBox>
        </div>
    </div>
    <%--    </div>--%>


    <%--    <telerik:RadAjaxLoadingPanel runat="server" ID="gridLoadingPanel"></telerik:RadAjaxLoadingPanel>--%>

    <div>
        <Fam:GeneralGrid runat="server" ID="UcGeneralGrid" CodigosGen="013" />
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
                          <div  style=" float:left">
                               <telerik:RadTextBox ID="RtxtDirGen" runat="server" Width="395px" ReadOnly="true" EnableViewState="true" ></telerik:RadTextBox> </div> 
                                                <asp:ImageButton ID="Ibtnquitarcrarater" runat="server" ImageUrl="~/Images/quitar.png" Width="35px" Height="20" OnClick="Ibtnquitarcrarater_Click" />
                   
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
    </script>

</asp:Content>
