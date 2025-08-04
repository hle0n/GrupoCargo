<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="General.ascx.cs" Inherits="GrupoCargo.UserControl.General" %>
    <meta charset="utf-8" />
<%--    <asp:PlaceHolder runat="server">

    </asp:PlaceHolder>--%>
<%--    <webopt:bundlereference runat="server" path="~/Content/css"/>--%>

    <style type="text/css">
        .auto-style2 {
            cursor:pointer;
        }
    </style>

    <telerik:RadNotification RenderMode="Lightweight" ID="RadNotificationMensajes" runat="server"
        Animation="Fade" EnableRoundedCorners="true" EnableShadow="true" AutoCloseDelay="35000"
        Position="TopCenter" ShowCloseButton="true">
    </telerik:RadNotification>

<div style="height:15px" ></div>
<asp:Panel id ="panelcabezagen" runat="server"   style="background-color: #00869E;  height: 35px !Important; border-radius: 5px; border-bottom-left-radius:15px;   color: #FFFFFF;">
           <%-- <td>--%> <asp:Label ID="lblTituloGen"  style="font-size:20px; color: #FFFFFF; left:17px ; position:relative;top:1px;display:inline-block;font-family:'Glyphicons Halflings';-webkit-font-smoothing:antialiased;font-style:normal;font-weight:normal;line-height:1" runat="server" Text="Titulo_Titulo_Titulo"  ></asp:Label><%--</td>--%>
    <asp:Label ID="Lblproceso" runat="server" Text="Fecha Proceso:" Font-Size="15px"  style="position:relative;left:600px;top:1px;" Visible="false"></asp:Label>
              <telerik:RadDateTimePicker ID="RdteProceso" Visible="false" runat="server" Width="270px" TimePopupButton-Visible="false" DateInput-Width="500px" MinDate="1900-01-01" style="position:relative;left:600px;top:1px;display:inline-block; width:160px" Skin="Vista" AutoPostBackControl="Both" OnSelectedDateChanged="RdteProceso_SelectedDateChanged" DateInput-ReadOnly="true">
            </telerik:RadDateTimePicker>
</asp:Panel>
<div>
    <telerik:RadGrid ID="RadgvGeneral" Font-Size ="10px" AllowFilteringByColumn="True"   runat="server" OnNeedDataSource ="RadgvGeneral_NeedDataSource" OnItemCommand ="RadgvGeneral_ItemCommand" OnItemDataBound ="RadgvGeneral_ItemDataBound" OnPreRender="RadgvGeneral_PreRender" OnInit="RadgvGeneral_Init" ViewStateMode ="Enabled"  Culture="es-CO"
        AllowSorting="True" 
        GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="true"   PagerStyle-Visible ="true"  OnColumnCreated="RadgvGeneral_ColumnCreated"
        Skin="Telerik"  Width="100%" > 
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
        <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True" > 
                 <Scrolling AllowScroll="true"   ScrollHeight ="120px"/>
        </ClientSettings> 
    </telerik:RadGrid>
        <div id="Divmensaje" visible ="false" runat ="server" style="background-position: left center; left:50%; padding:10px 10px 10px 25px; display:inline-block; font-size: medium; font-weight: normal;   color: #076797; background-color: #CCFFFF;  border: thin solid #00CCFF; background-image: url('http://localhost:64342/Images/Signoexclama.jpg'); background-repeat: no-repeat; border-bottom-left-radius:15px; border-top-right-radius:15px"></div> 
    <div style ="height :20px" id ="panel" runat="server">
    </div>
</div>



        

















