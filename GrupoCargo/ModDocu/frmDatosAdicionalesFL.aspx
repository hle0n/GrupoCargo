<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmDatosAdicionalesFL.aspx.cs" Inherits="GrupoCargo.ModDocu.frmDatosAdicionalesFL" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="tl_datos_adicionalesFL" runat="server" Style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <%-- <td>--%>
        <asp:Label ID="lblTituloGen" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Datos adicionales FEN"></asp:Label><%--</td>--%>
    </asp:Panel>

    <div id="main_container" style="margin-top: 30px; display:flex; align-items:stretch;">
        <div class="col-md-6">
            <div class="row" style="margin-top: 20px;">
                <div class="col-md-6">
                    <asp:Label runat="server" Text="Vendedor"></asp:Label>
                </div>
                <div class="col-md-6">
                    <asp:TextBox ID="txtVendedor" runat="server" Enabled="false" Font-Bold="true"></asp:TextBox>
                </div>
            </div>
            <div class="row" style="margin-top: 20px;">
                <div class="col-md-6">
                    <asp:Label runat="server">Contacto a notificar</asp:Label>
                </div>
                <div class="col-md-6">
                    <asp:TextBox ID="txtContacto" runat="server" Enabled="false" Font-Bold="true"></asp:TextBox>
                </div>
            </div>
            <div class="row" style="margin-top: 20px;">
                <div class="col-md-6">
                    <asp:Label runat="server">Tipo de cliente</asp:Label>
                </div>
                <div class="col-md-6">
                    <asp:TextBox ID="txtTipoClie" runat="server" Enabled="false" Font-Bold="true"></asp:TextBox>
                </div>
            </div>
        </div>
        <div class="col-md-6">
            <div class="row">
                <asp:Label runat="server">Comentarios:</asp:Label>
            </div>
            <div class="row" style="margin-top: 10px; height:80%; width:80%">
                <asp:TextBox ID="txtComentarios" runat="server" Width="100%" Height="100%" TextMode="MultiLine" Enabled="false" Font-Bold="true"></asp:TextBox>
            </div>
        </div>
    </div>
   
    <div style="margin-top: 30px;">
         <telerik:RadGrid ID="rdDatosAdicionales" runat="server" OnNeedDataSource="rdDatosAdicionales_NeedDataSource" AutoGenerateColumns="false">
             <MasterTableView>
                 <Columns>
                     <telerik:GridBoundColumn DataField="MODALIDAD" HeaderText="SERVICIO" SortExpression="MODALIDAD"></telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="NOMBRE" HeaderText="NOMBRE" SortExpression="NOMBRE"></telerik:GridBoundColumn>
                     <telerik:GridBoundColumn DataField="VALORES" HeaderText="VALORES" SortExpression="VALORES"></telerik:GridBoundColumn>
                 </Columns>
             </MasterTableView>
         </telerik:RadGrid>
    </div>
</asp:Content>
