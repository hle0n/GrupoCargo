<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="FrmCosultaFE.aspx.cs" Inherits="GrupoCargo.ModFact.FrmCosultaFE" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotiMsj" runat="server" 
        EnableShadow="true" AutoCloseDelay="5000000"
        Position="TopCenter" ShowCloseButton="true" LoadContentOn="PageLoad" ContentScrolling="Y">
    </telerik:RadNotification>

    <div style="height: 15px"></div>
    <div class="row">
        <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 40px !Important; border-radius: 5px; border-bottom-left-radius: 15px; border-top-right-radius: 15px; color: #FFFFFF;" HorizontalAlign="Left">
            <asp:Label ID="lblTituloGen" runat="server" Text="CONSULTA FACTURA ELECTRONICA" Font-Names="verdana" Font-Size="12pt"></asp:Label>
        </asp:Panel>
    </div>
    <div style="height: 15px"></div>
    <div class="row">
        <div class="col-md-3" style="margin: 10px;">
            <asp:Label ID="Label3" Text="Facturación" runat="server"></asp:Label>
            <asp:RadioButton runat="server" ID="rd_facElectr" Checked="true" OnCheckedChanged="rd_CheckedChanged" AutoPostBack="true" />
        </div>
        <div class="col-md-3" style="margin: 10px;">
            <asp:Label ID="Label4" Text="Doc. Soporte" runat="server"></asp:Label>
            <asp:RadioButton runat="server" ID="rd_docSoporte" Checked="false" OnCheckedChanged="rd_CheckedChanged" AutoPostBack="true" />
        </div>
    </div>
    <div class="row">
        <%--        <div class="col-md-3">
            <asp:Label ID="Label7" Text="Documento" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboDocumento" runat="server" AppendDataBoundItems="true" Width="263px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboDocumento_ItemsRequested" AutoPostBack="true">
            </telerik:RadComboBox>
        </div>--%>

        <div class="col-md-3">
            <asp:Label ID="Label23" Text="Fecha&nbspDe:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_FACI" runat="server" TimePopupButton-Visible="false" Width="260px" MinDate="1899-01-01" MaxDate="2599-12-31" DateInput-ReadOnly="true"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label1" Text="Fecha&nbspHasta:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadDateTimePicker ID="RdteFECH_FACF" runat="server" TimePopupButton-Visible="false" Width="260px" MinDate="1899-01-01" MaxDate="2599-12-31"></telerik:RadDateTimePicker>
        </div>

        <div class="col-md-3">
            <asp:Label ID="Label2" Text="ENVIADO:" runat="server" Width="100px" Font-Size="9pt">
            </asp:Label>
            <telerik:RadCheckBox ID="RchkEnviado" runat="server" Checked="false" AutoPostBack="true"></telerik:RadCheckBox>
        </div>
    </div>
    <div style="height: 15px"></div>

    <div class="row">
       <telerik:RadGrid ID="RGFactElectr" runat="server" RenderMode="Lightweight" Width="100%" Height="700px" AutoGenerateColumns="false" OnItemCommand="RGFactElectr_ItemCommand" OnNeedDataSource="RGFactElectr_NeedDataSource" AllowSorting="True" AllowFilteringByColumn="true" PageSize="17"
            AllowPaging="True" EnableLinqExpressions="false">
            <MasterTableView DataKeyNames="PDF_FAC,FACTURA,XML_FAC,DOCUMENTO,NUM_FAC,EMPRESA,RAZONSOCIAL,CORREOCLI,NOMBRE_FACE" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" HeaderStyle-Font-Size="12px" HeaderStyle-Font-Names="verdana">
                <Columns>
                    <telerik:GridBoundColumn DataField="FACTURA" HeaderText="NUMERO" SortExpression="FACTURA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="FECHA" HeaderText="FECHA" SortExpression="FECHA"></telerik:GridBoundColumn>
                    <%--<telerik:GridBoundColumn DataField="ESTADO" HeaderText="ESTADO DIAN" SortExpression="ESTADO" UniqueName="ESTADO"></telerik:GridBoundColumn>--%>
                    <telerik:GridTemplateColumn HeaderText="ESTADO DIAN" SortExpression="ESTADO" UniqueName="ESTADO" DataField="ESTADO">
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton1" runat="server" Text='<%# Eval("ESTADO") %>' CommandName="SelectRow" CommandArgument='<%# Container.DataItem %>'></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="DESCRIPCION" HeaderText="DESCRIPCION" SortExpression="DESCRIPCION"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ACEPTADA" HeaderText="ACEPTADA" SortExpression="ACEPTADA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TERCERO" HeaderText="CLIENTE" SortExpression="TERCERO"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TOTAL" HeaderText="TOTAL" SortExpression="TOTAL"></telerik:GridBoundColumn>
                    <telerik:GridTemplateColumn DataField="ACTIVAR" HeaderText="ACTIVAR FACTURA">
                        <ItemTemplate>
                            <telerik:RadCheckBox ID="CheckBox1" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged"></telerik:RadCheckBox>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridButtonColumn DataTextField="RESULTADO" Text="VER RESULTADO" HeaderText="VER RESULTADO" CommandName="RESULTADO" ButtonType="ImageButton" ImageUrl="~/Images/Dsxml.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="PDF" Text="DESCARGAR PDF" HeaderText="FACTURA PDF" CommandName="PDF" ButtonType="ImageButton" ImageUrl="~/Images/Dspdf.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="XML" Text="DESCARGAR XML" HeaderText="FACTURA XML" CommandName="XML" ButtonType="ImageButton" ImageUrl="~/Images/Dsxml.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="ENVIAR" Text="ENVIAR FACTURA" HeaderText="ENVIAR FACTURA" CommandName="ENVIAR" ButtonType="ImageButton" ImageUrl="~/Images/ImgEmailP.jpg"></telerik:GridButtonColumn>
                    <telerik:GridBoundColumn DataField="DOCUMENTO" HeaderText="Dcto" SortExpression="DOCUMENTO"></telerik:GridBoundColumn>

                </Columns>
            </MasterTableView>
            <ClientSettings Scrolling-AllowScroll="true"></ClientSettings>
        </telerik:RadGrid>
        <telerik:RadGrid ID="RGDocumentos" runat="server" AutoGenerateColumns="false" OnItemCommand="RGFactElectr_ItemCommand" OnNeedDataSource="RGFactElectr_NeedDataSource" AllowFilteringByColumn="true" PageSize="10"
            AllowPaging="True" EnableLinqExpressions="false" Width="100%" Visible="false">
            <MasterTableView DataKeyNames="PDF_FAC,FACTURA,NUM_FAC,EMPRESA,RAZONSOCIAL,CORREOCLI,NOMBRE_FACE" HeaderStyle-BackColor="#00869E" HeaderStyle-ForeColor="White" HeaderStyle-Font-Size="12px" HeaderStyle-Font-Names="verdana">
                <Columns>
                    <telerik:GridBoundColumn DataField="FACTURA" HeaderText="NUMERO" SortExpression="FACTURA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="FECHA" HeaderText="FECHA" SortExpression="FECHA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ESTADO" HeaderText="ESTADO DIAN" SortExpression="ESTADO" UniqueName="ESTADO"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="DESCRIPCION" HeaderText="DESCRIPCION" SortExpression="DESCRIPCION"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="ACEPTADA" HeaderText="ACEPTADA" SortExpression="ACEPTADA"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TERCERO" HeaderText="CLIENTE" SortExpression="TERCERO"></telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="TOTAL" HeaderText="TOTAL" SortExpression="TOTAL"></telerik:GridBoundColumn>              
                    <telerik:GridButtonColumn DataTextField="RESULTADO" Text="VER RESULTADO" HeaderText="VER RESULTADO" CommandName="RESULTADO_DS" ButtonType="ImageButton" ImageUrl="~/Images/Dsxml.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="PDF" Text="DESCARGAR PDF" HeaderText="FACTURA PDF" CommandName="PDF" ButtonType="ImageButton" ImageUrl="~/Images/Dspdf.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="XML" Text="DESCARGAR XML" HeaderText="FACTURA XML" CommandName="XML" ButtonType="ImageButton" ImageUrl="~/Images/Dsxml.jpg"></telerik:GridButtonColumn>
                    <telerik:GridButtonColumn DataTextField="ENVIAR" Text="ENVIAR FACTURA" HeaderText="ENVIAR FACTURA" CommandName="ENVIAR" ButtonType="ImageButton" ImageUrl="~/Images/ImgEmailP.jpg"></telerik:GridButtonColumn>
                    <telerik:GridBoundColumn DataField="DOCUMENTO" HeaderText="Dcto" SortExpression="DOCUMENTO"></telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

</asp:Content>
