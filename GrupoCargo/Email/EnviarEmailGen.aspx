<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnviarEmailGen.aspx.cs" Inherits="GrupoCargo.Email.EnviarEmailGen"  ValidateRequest="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <h3 id="h3cabeza" runat="server" style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <asp:Label ID="EMail" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="E-Mail"></asp:Label> 
    </h3>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <telerik:RadNotification ID="RadNotificationMensajesgrd" runat="server" EnableRoundedCorners="true" AutoCloseDelay="75000"
                EnableShadow="true" Position="TopCenter" Title="Sistema de notificaciones" VisibleTitlebar="false">
            </telerik:RadNotification>

            <div class="container body-content" style="padding-top: 0px">
                <telerik:RadGrid ID="RadGrvconsulta" BorderStyle="None" BorderColor="White" Font-Size="10px" AllowFilteringByColumn="True" runat="server" ViewStateMode="Enabled" Culture="es-CO" OnSelectedIndexChanged="RadGrvconsulta_SelectedIndexChanged" OnNeedDataSource="RadGrvconsulta_NeedDataSource"
                    AllowSorting="True" Height="190px"
                    GridLines="None" ShowGroupPanel="false" AutoGenerateColumns="false" PagerStyle-Visible="true"
                    Skin="Telerik" Width="100%" >
                    <ClientSettings Selecting-AllowRowSelect="true" EnablePostBackOnRowClick="true">
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" />
                    </ClientSettings>

                    <MasterTableView>
                        <Columns>
                            <telerik:GridBoundColumn DataField="NUM_ITEM" HeaderText="ITEM" SortExpression="NUM_ITEM" UniqueName="NUM_ITEM" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PARA" HeaderText="PARA" SortExpression="PARA" UniqueName="PARA" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="COPIA" HeaderText="COPIA" SortExpression="COPIA" UniqueName="COPIA" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="ASUNTO" HeaderText="ASUNTO" SortExpression="ASUNTO" UniqueName="ASUNTO" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn ItemStyle-Width="150px" ItemStyle-Height="20px" UniqueName="MENSAJE" DataField="MENSAJE">
                                <ItemTemplate>
                                    <telerik:RadTextBox ID="RadTxtMensaje" runat="server" Width="150px" Height="20px" Text='<%# Eval("MENSAJE").ToString()%>' BorderStyle="None" ReadOnly="true"></telerik:RadTextBox>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn ItemStyle-Height="20px" DataField="OBSERVA" HeaderText="OBSERVA" SortExpression="OBSERVA" UniqueName="OBSERVA" FooterStyle-HorizontalAlign="Right" FooterStyle-Font-Bold="true">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                    <FilterMenu></FilterMenu>

                    <ClientSettings AllowColumnsReorder="True" AllowDragToGroup="True" ReorderColumnsOnClient="True">
                        <Scrolling AllowScroll="true" ScrollHeight="120px" />
                    </ClientSettings>
                </telerik:RadGrid>
            </div>
            <div>
                <telerik:RadAutoCompleteBox RenderMode="Lightweight" runat="server" ID="RacPara" TextSettings-SelectionMode="Multiple" AllowCustomEntry="true" EmptyMessage="Para..."
                    DataTextField="Nombre" DataValueField="EMail" InputType="Text" Width="100%" >
                </telerik:RadAutoCompleteBox>
            </div>
            <div>
                <telerik:RadAutoCompleteBox RenderMode="Lightweight" runat="server" ID="Raccopia" AllowCustomEntry="true" EmptyMessage="CC..."
                    DataTextField="Nombre" DataValueField="EMail" InputType="Text" Width="100%" DropDownWidth="582px">
                </telerik:RadAutoCompleteBox>
            </div>
            <div>
                <telerik:RadTextBox ID="Rtxtasunto" runat="server"  Width="100%" EmptyMessage="Asunto" >
                </telerik:RadTextBox>
            </div>
            <div class="auto-style1"></div>
            <div>
                <div style="text-align: left">
                    <telerik:RadAsyncUpload ID="RadAsyncUpadjun" RenderMode="Lightweight" runat="server" TemporaryFolder="C:\windows\Temp" 
                        HideFileInput="true" AllowedFileExtensions=".jpeg,.jpg,.png,.doc,.docx,.xls,.xlsx,.rar,.pdf" Culture="es-CO" ClientIDMode="Static" MultipleFileSelection="Automatic" >
                        <Localization Select="Adjuntar" Cancel="Cancelar" Remove="Quitar" />
                    </telerik:RadAsyncUpload>
                </div>
                <div style="text-align: center">
                    <telerik:RadLabel ID="RLblMensaje" Text="" runat="server" AssociatedControlID="RadAsyncUpadjun" Font-Bold="True" Font-Names="Arial" ForeColor="#339933" Font-Italic="True" Font-Size="22px">
                    </telerik:RadLabel>
                    <asp:Image ID="Imgcompleta" runat="server" Height="17px" ImageUrl="~/Images/completar.png" Width="23px" Visible="false" />
                </div>
            </div>
            <div>
                <telerik:RadEditor RenderMode="Lightweight" runat="server" ID="REditmensaje"  Width="100%" Height="473px" DialogHandlerUrl="~/Telerik.Web.UI.DialogHandler.axd" NewLineMode="Br">
                </telerik:RadEditor>

                <div class="auto-style2"></div>
            </div>
            <div>
                <telerik:RadTextBox ID="Rtxtobservacion" runat="server" TextMode="MultiLine"  Width="100%"  EmptyMessage="Observaciones"  Height="44px">
                </telerik:RadTextBox>
            </div>
            <div class="auto-style2"></div>
            <asp:Button ID="BtnEnviar" runat="server" Text="Enviar" CssClass="btn btn-primary" Width="300px" Visible="true" BackColor="#00869E" OnClick="BtnEnviar_Click" Height="29px" ForeColor="White" />
            <asp:Button ID="BtnActualizarContr" runat="server" Text="Actualizar Contraseña" CssClass="btn btn-primary" Width="300px" Visible="true" BackColor="#00869E" OnClientClick="openRadWindow(); return false" Height="29px" ForeColor="White" />
        </div>
        <telerik:RadWindow ID="RWActualiza" runat="server" Height="70px" ShowContentDuringLoad="False" ShowOnTopWhenMaximized="False" VisibleStatusbar="False" Modal="True" VisibleTitlebar="False" Width="340px" Title="Actualizar Contraseña Outlook">
            <ContentTemplate>
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/paworcorreo.png" />
                <div>
                    <telerik:RadTextBox ID="Rtxtcotrasena" runat="server" Width="250px" TextMode="Password"></telerik:RadTextBox>
                    <asp:Button ID="Btnguardacontasen" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="Btnguardacontasen_Click" BackColor="#00869E" ForeColor="#ffffff" Height="22px" />
                </div>
            </ContentTemplate>
        </telerik:RadWindow>
    </form>
</body>

<script type="text/javascript">
    function openRadWindow() {
        var radwindow = $find('<%=RWActualiza.ClientID %>');
        var radtext = $find('<%=Rtxtcotrasena.ClientID %>');
        radwindow.show();
        radtext.focus();
    }
    function closeRadWindow() {
        var radwindow = $find('<%=RWActualiza.ClientID %>');
        radwindow.close;
    }
</script>
</html>
