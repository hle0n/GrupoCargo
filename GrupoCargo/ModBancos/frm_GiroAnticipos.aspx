<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_GiroAnticipos.aspx.cs" Inherits="GrupoCargo.ModBancos.frm_GiroAnticipos" %>




<%@ Register Assembly="Telerik.ReportViewer.Html5.WebForms, Version=14.2.20.1021, Culture=neutral, PublicKeyToken=a9d7983dfcc261be" Namespace="Telerik.ReportViewer.Html5.WebForms" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Giro de Anticipos" CodigosGen="" />
    </div>
    <div>
        <table>
            <tr>
                <td>
                    <asp:Label ID="Label1" Text="Banco:" runat="server" Width="100px" Font-Size="9pt">
                    </asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cboBANCO" runat="server" AppendDataBoundItems="true" Width="250pt" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" Font-Size="8pt">
                    </telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="Label14" Text="Fecha Proceso:" runat="server" Width="100px" Font-Size="9pt">
                    </asp:Label>
                </td>
                <td>
                    <telerik:RadDatePicker ID="Rdfechaproceso" runat="server" TabIndex="14" Width="150px"></telerik:RadDatePicker>
                </td>
            </tr>
        </table>
    </div>
    <div runat="server" style="height:15pt"></div>
    <div>
        <telerik:RadButton ID="RadSalvarInfo" runat="server" Text="Grabar Giro" BackColor="#006699" Width="200px" OnClick="RadSalvarInfo_Click"></telerik:RadButton>
    </div>
    <div>
        <telerik:RadNotification ID="RadNotification1" runat="server"></telerik:RadNotification>
    </div>
    <div runat="server" style="height:15pt"></div>
    <div>
        <telerik:RadGrid ID="RdDetalle" runat="server" AutoGenerateColumns="False" CellSpacing="-1" AllowSorting="True" OnItemCommand="RdDetalle_ItemCommand" OnNeedDataSource="RdDetalle_NeedDataSource" OnInsertCommand="RdDetalle_InsertCommand" OnUpdateCommand="RdDetalle_UpdateCommand" OnPreRender="RdDetalle_PreRender" >
            <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" DataKeyNames="FILE_NUM" CommandItemSettings-CancelChangesText="Cancelar cambios" CommandItemSettings-ShowAddNewRecordButton="true" CommandItemSettings-SaveChangesText="Grabar / Actualizar" ShowFooter="true">
            <CommandItemSettings SaveChangesText="Grabar / Actualizar" CancelChangesText="Cancelar cambios"></CommandItemSettings>
                <Columns> 
                    <telerik:GridButtonColumn ButtonType="ImageButton" CommandName="Eliminar" ImageUrl="~/Images/ball_redS.gif" Text="Eliminar" UniqueName="DeleteColumn" Resizable="false" ConfirmText="¿Eliminar registro de la tabla?">
                        <HeaderStyle Width="30px" Font-Size="8pt"></HeaderStyle>
                        <ItemStyle Width="30px" Font-Size="8pt" />
                    </telerik:GridButtonColumn>
                   <telerik:GridTemplateColumn HeaderText="File_Num" UniqueName="FILE_NUM" DataField="FILE_NUM" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="File_Num" runat="server" Text='<%#Eval("FILE_NUM")%>' Width="150px" >
                            </telerik:RadTextBox>
                        </ItemTemplate>
                       <EditItemTemplate>
                            <telerik:RadComboBox ID="cboFile_Num" runat="server" Width="150px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" OnItemsRequested="File_Num_ItemsRequested" >
                            </telerik:RadComboBox>
                       </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="150px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="150px" />
                    </telerik:GridTemplateColumn>
                   <telerik:GridTemplateColumn HeaderText="Tercero" UniqueName="TERCERO" DataField="TERCERO" >
                        <ItemTemplate>
                            <telerik:RadTextBox ID="Tercero" runat="server" Text='<%#Eval("TERCERO")%>' Width="300px" >
                            </telerik:RadTextBox>
                        </ItemTemplate>
                       <EditItemTemplate>
                            <telerik:RadComboBox ID="cboTercero" runat="server" Width="300px" EmptyMessage="Seleccione..." EnableLoadOnDemand="true" Font-Size="7.5pt" OnItemsRequested="cboTercero_ItemsRequested" >
                            </telerik:RadComboBox>
                       </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="300px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="300px" />
                    </telerik:GridTemplateColumn>
                     <telerik:GridTemplateColumn HeaderText="Valor" UniqueName="VALOR" DataField="VALOR" Aggregate="Sum" FooterAggregateFormatString="{0:N2}">
                        <ItemTemplate>
                            <telerik:RadNumericTextBox ID="Valor" runat="server" Text='<%#Eval("VALOR")%>' Width="200px" Type="Currency" MinValue="0" Value="0"></telerik:RadNumericTextBox>
                        </ItemTemplate>
                         <EditItemTemplate>
                             <telerik:RadNumericTextBox ID="txnValor" runat="server" Text='<%#Bind("VALOR")%>' Width="200px" Type="Currency" MinValue="0" Value="0"></telerik:RadNumericTextBox>
                         </EditItemTemplate>
                        <HeaderStyle BackColor="#00869E" ForeColor="White" HorizontalAlign="Center" Width="250px"/>
                        <ItemStyle Font-Names="verdana" Font-Size="8pt" Width="250px" />
                    </telerik:GridTemplateColumn>
                    <telerik:GridEditCommandColumn ButtonType="ImageButton" UniqueName="EditCommandColumn" EditText="Editar"
                        HeaderStyle-Width="20px" ItemStyle-Width="20px" FooterStyle-Width="20px">
                        <ItemStyle CssClass="MyImageButton" />
                    </telerik:GridEditCommandColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </div>

    <div>
        <telerik:ReportViewer ID="ReportViewer1" runat="server"></telerik:ReportViewer>
    </div>
</asp:Content>
