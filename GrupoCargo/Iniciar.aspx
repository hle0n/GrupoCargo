<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/SimpleSite.Master" CodeBehind="Iniciar.aspx.cs" Inherits="GrupoCargo.Iniciar" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content runat="server" ContentPlaceHolderID="main">

    <%-- <div style="background-position: center;  background-image:url('http://ulsnet.ulscargo.com/Images/ULS01TrackingSept28.jpg'); background-repeat:initial; height:100%">--%>
    <%--      <div style="background-position: center;  background-image:url('Images/ULS01TrackingSept28.jpg'); background-repeat:initial; height:100%">--%>
    <div class="container" style="background-position: center; margin-top: 40px;">

        <div class="row">

            <div class="col-sm-6 col-md-4 col-md-offset-4">
                <div>
                    <asp:Image ID="Image2" runat="server" Height="100px" ImageUrl="~/Images/GOL-JPG.jpg" Width="365px" />
                </div>
                <div style="height: 35px"></div>
                <div class="panel panel-default">
                    <div class="panel-heading" style="background-color: #EEEEEE">
                        <div class="center-block" style="text-align: center">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/login2.png" CssClass="img-rounded" />
                            <%--                                <img class="img-rounded"
                                            src="Images/login2.png" alt="">--%>
                        </div>
                    </div>
                    <div class="panel-body">
                        <form role="form" action="#" method="POST" runat="server" id="form1" style="width: 350px !Important">
                            <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
                                <Scripts>
                                    <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js" />
                                    <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js" />
                                    <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js" />
                                </Scripts>
                            </telerik:RadScriptManager>
                            <telerik:RadNotification ID="RadNotificationMensajes" runat="server" EnableRoundedCorners="true"
                                EnableShadow="true" Position="MiddleRight" Animation="FlyIn" VisibleTitlebar="false">
                            </telerik:RadNotification>
                            <%--<fieldset>--%>
                            <div class="row" style="text-align: center">
                                <div class="center-block">
                                    <%--                      <img class="img-rounded"
                                            src="Images/Logos/ULS_Logo_2.png" alt="">--%>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12 col-md-10  col-md-offset-1 ">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <span class="input-group-addon">
                                                <i class="glyphicon glyphicon-user"></i>
                                            </span>
                                            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="input-group">
                                            <span class="input-group-addon">
                                                <i class="glyphicon glyphicon-lock"></i>
                                            </span>
                                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                        </div>
                                    </div>
                                    <div class="form-group" runat="server" visible="true">
                                        <div class="input-group">
                                            <span class="input-group-addon">
                                                <i class="glyphicon glyphicon-briefcase"></i>
                                            </span>
                                            <asp:DropDownList ID="cboempresa" runat="server" CssClass="form-control"/>
                                        </div>
                                    </div>

                                    <div class="form-group">
                                        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-lg btn-primary btn-block" OnClick="btnIngresar_Click" BackColor="#10A7E7" Visible="true"/>
                                    </div>
                                </div>
                                <div>
                                   <%-- <asp:Image ID="Image3" ImageUrl="~/Images/felices_fiestas2.png" runat="server"  />--%>
                                </div>
                            </div>
                            <%--</fieldset>--%>
                           
<%--                             <telerik:RadListView ID="RadListView1" runat="server" RenderMode="Lightweight"
                                ItemPlaceholderID="PlaceHolder1" AllowPaging="true">
                                <LayoutTemplate>
                                    <div class="sushibar">
                                        <asp:Panel ID="SushiPanel" runat="server">
                                            <div class="sushi">
                                                <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
                                            </div>
                                            <telerik:RadDataPager RenderMode="Lightweight" ID="RadDataPager1" runat="server" PageSize="4" >
                                                <Fields>
                                                    <telerik:RadDataPagerSliderField></telerik:RadDataPagerSliderField>
                                                </Fields>
                                            </telerik:RadDataPager>
                                        </asp:Panel>
                                    </div>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <div class="category">
                                        <h3>
                                            <%#Eval("nombre") %>
                                        </h3>
                                        <asp:ImageButton ID="SushiImage" runat="server" AlternateText='<%# Eval("nombre") %>'
                                            Width="100px" CommandName="Select" ImageUrl='<%# Eval("logo") %>' Height="50px"></asp:ImageButton>
                                    </div>
                                </ItemTemplate>
                                <SelectedItemTemplate>
                                    <div class="selected">
                                        <h3>
                                            <%#Eval("nombre") %>
                                        </h3>
                                        <asp:Image ID="SushiImage" runat="server" AlternateText='<%# Eval("nombre") %>'
                                            Width="60px" ImageUrl='<%# Eval("logo") %>'></asp:Image>

                                        <p>
                                            <%#Eval("idEmpresa") %>
                                        </p>
                                        <p>
                                            <%#Eval("nombre") %>
                                        </p>
                                    </div>
                                </SelectedItemTemplate>
                            </telerik:RadListView>--%>

                        </form>
                    </div>
                    <%--<div class="panel-footer ">
                        No tienes una cuenta! <a href="#" onclick="">Registrate aquí </a>
                    </div>--%>
                </div>
            </div>
        </div>
    </div>
    <%--        </div>--%>
</asp:Content>
