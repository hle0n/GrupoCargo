<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmCausacionGasInfo.aspx.cs" Inherits="GrupoCargo.ModCXP.frmCausacionGasInfo" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="panelcabezagen" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="LBLTITULO" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="INFORMACION DE FILE"></asp:Label><%--</td>--%>
    </asp:Panel>
    <div style="height: 5px"></div>


    <div class="row">

        <div class="col-md-3">
            <asp:Label ID="Label16" Text="Ciudad:" runat="server" Width="100px">
            </asp:Label>
            <telerik:RadComboBox ID="cboCIUDAD" runat="server" AppendDataBoundItems="true" Width="270px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboCIUDAD_ItemsRequested" AutoPostBack="true" OnSelectedIndexChanged="cboCIUDAD_SelectedIndexChanged">
            </telerik:RadComboBox>
        </div>
    </div>
       <div style="height: 5px"></div>
    <div>
        <telerik:RadGrid ID="RadgvCausaGastoInfo" Font-Size="10px" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" Height="600px"
            AllowSorting="True"
            GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true" PagerStyle-Visible="true" OnItemCommand="RadgvCausaGastoInfo_ItemCommand" OnNeedDataSource="RadgvCausaGastoInfo_NeedDataSource"
            Skin="Telerik" Width="100%">
            <MasterTableView>
                <Columns>
                    <telerik:GridButtonColumn HeaderStyle-Width="20px" UniqueName="btnBuscar" ItemStyle-Width="20px" ItemStyle-Height="20px" HeaderTooltip="Consultar"
                        HeaderStyle-Height="30px" FooterStyle-Height="20px"
                        ImageUrl="/Images/buscar.png"
                        ButtonType="ImageButton" Resizable="true"
                        CommandName="Buscar">
                        <ItemStyle Width="20px" Height="20px" />
                    </telerik:GridButtonColumn>
                </Columns>
            </MasterTableView>
            <FilterMenu></FilterMenu>

            <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                <Scrolling AllowScroll="true" ScrollHeight="120px" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
</asp:Content>
