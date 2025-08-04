<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmActivarConcepto.aspx.cs" Inherits="GrupoCargo.ModContab.FrmActivarConcepto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajesgrd" runat="server"
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

    <style type="text/css">
        .auto-style1 {
            left: 0px;
            top: 0px;
        }
    </style>
    <div style="height: 15px"></div>
    <div class="row">
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Center">
            <asp:Label ID="lblTituloGen" runat="server" Text="ACTIVAR CONCEPTOS" Font-Names="verdana" Font-Size="12pt"></asp:Label>
        </asp:Panel>
    </div>
    <div style="height: 15px"></div>
    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label13" Text="CODIGO:" runat="server" Width="250px" Font-Size="9pt" TabIndex="1">
            </asp:Label>
            <telerik:RadComboBox ID="cboCODIGO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." Font-Size="8pt" OnItemsRequested="cboCODIGO_ItemsRequested" OnSelectedIndexChanged="cboCODIGO_SelectedIndexChanged" AutoPostBack="true" TabIndex="2">
            </telerik:RadComboBox>
        </div>
        <div class="col-md-3">
            <asp:Label ID="Label2" Text="NUMERO:" runat="server" Width="250px" Font-Size="9pt" TabIndex="3">
            </asp:Label>
            <telerik:RadComboBox ID="cboNUMERO" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboNUMERO_ItemsRequested" OnSelectedIndexChanged="cboNUMERO_SelectedIndexChanged" Font-Size="8pt" TabIndex="4" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>
    </div>
    <div style="height: 15px"></div>
    <%--    <div class="row">
        <div class="col-md-3">
            <asp:Label ID="Label3" Text="CGO:" runat="server" Width="100px" Font-Size="9pt" TabIndex="5">
            </asp:Label>
            <telerik:RadTextBox ID="RtxtCGO" MaxLength="8" runat="server" Width="200px" ReadOnly="true" Font-Size="8pt" TabIndex="6">
            </telerik:RadTextBox>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label1" Text="DESCRIPCION:" runat="server" Width="100px" Font-Size="9pt" TabIndex="5">
            </asp:Label>
            <telerik:RadTextBox ID="RTxtDESCRIP" MaxLength="8" runat="server" Width="200px" ReadOnly="true" Font-Size="8pt" TabIndex="6">
            </telerik:RadTextBox>
        </div>
    </div>--%>

    <div class="row">

        <telerik:RadGrid RenderMode="Lightweight" ID="RgFileDet" runat="server" Width="100%"
            PageSize="60" OnItemUpdated="RadGrid1_ItemUpdated"
            AllowPaging="True"
            AutoGenerateColumns="False" OnBatchEditCommand="RadGrid1_BatchEditCommand">
            <MasterTableView CommandItemDisplay="TopAndBottom" DataKeyNames="NUMERO" CommandItemSettings-ShowAddNewRecordButton="false" CommandItemSettings-ShowCancelChangesButton="false" CommandItemSettings-ShowSaveChangesButton="false" CommandItemSettings-ShowRefreshButton="false"
                HorizontalAlign="NotSet" EditMode="Batch" AutoGenerateColumns="False" BatchEditingSettings-OpenEditingEvent="Click" CommandItemSettings-SaveChangesText="Guardar">
                <BatchEditingSettings EditType="Row" />
                <SortExpressions>
                    <telerik:GridSortExpression FieldName="NUMERO" SortOrder="Descending" />
                </SortExpressions>
                <Columns>
                    <telerik:GridBoundColumn DataField="NUM_ITEM" HeaderText="ITEM" HeaderStyle-ForeColor="White" SortExpression="NUM_ITEM" ReadOnly="true"
                        UniqueName="NUM_ITEM">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>


                    <telerik:GridBoundColumn DataField="DOCUMEN" HeaderText="DOCUMEN" HeaderStyle-ForeColor="White" SortExpression="DOCUMEN" ReadOnly="true"
                        UniqueName="DOCUMEN">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="FECHA" HeaderText="FECHA" HeaderStyle-ForeColor="White" SortExpression="FECHA" ReadOnly="true"
                        UniqueName="FECHA">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="MONEDA" HeaderText="MONEDA" HeaderStyle-ForeColor="White" SortExpression="MONEDA" ReadOnly="true"
                        UniqueName="MONEDA">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>


                    <telerik:GridBoundColumn DataField="DESCRIP" HeaderText="DESCRIP" HeaderStyle-ForeColor="White" SortExpression="DESCRIP" ReadOnly="true"
                        UniqueName="DESCRIP">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="FACTURA" HeaderText="FACTURA" HeaderStyle-ForeColor="White" SortExpression="FACTURA" ReadOnly="true"
                        UniqueName="FACTURA">
                        <ColumnValidationSettings EnableRequiredFieldValidation="true">
                            <RequiredFieldValidator ForeColor="Red" Display="Dynamic">
                            </RequiredFieldValidator>
                        </ColumnValidationSettings>
                    </telerik:GridBoundColumn>


                    <telerik:GridTemplateColumn HeaderText="FACTURADO" HeaderStyle-ForeColor="White" SortExpression="FACTURADO" UniqueName="FACTURADO"
                        DataField="FACTURADO">
                        <ItemTemplate>

                            <asp:CheckBox ID="FACTURADO" runat="server" Checked='<%# Eval("FACTURADO") %>' />
                            </CheckBox/>

                       
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>


                    <%--<telerik:GridCheckBoxColumn DataField="FACTURADO" HeaderStyle-Width="80px" HeaderText="FACTURADO" SortExpression="FACTURADO"
                    UniqueName="FACTURADO">
                </telerik:GridCheckBoxColumn>--%>
                </Columns>
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true" Scrolling-AllowScroll="true"></ClientSettings>

        </telerik:RadGrid>
    </div>
    <div style="height: 10px"></div>
    <div class="row">
        <asp:Button ID="BtnGuardar" runat="server" Text="Actualizar / Salvar" CssClass="btn btn-primary" Width="350px" Visible="true" BackColor="#00869E" OnClick="BtnGuardar_Click" />
    </div>

    <%--    <script type='text/javascript'>
        function onSaveButtonClick() {
            var GrgvDETCARGOB = $find('ctl00_MainContent_UcGeneralGrid_RgFileDet'); GrgvDETCARGAB = $find('ctl00_MainContent_UcGeneralGrid_RgFileDet');
            var valrgvDETCARGOB = GrgvDETCARGOB.MasterTableView._dataItemsCreated; valrgvDETCARGAB = GrgvDETCARGAB.MasterTableView._dataItemsCreated;
            var valinew;
            if (valrgvDETCARGOB == true || valrgvDETCARGAB == true) {
                valinew = false;
                GrgvDETCARGAB.get_batchEditingManager().saveTableChanges([GrgvDETCARGOB.get_masterTableView(), GrgvDETCARGAB.get_masterTableView()]);
            }
            else {
                valinew = true;
            }
            return valinew;
        };
    </script>--%>
</asp:Content>
