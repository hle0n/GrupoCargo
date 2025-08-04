<%@ Page Title="" Language="C#"  MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frmAdjuntar.aspx.cs" Inherits="GrupoCargo.ModFact.frmAdjuntar" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <Fam:GeneralControl runat="server" ID="UcGeneralControl" Titulo="Adjuntar Archivos" CodigosGen="" Visible="false" />
    </div>     
    <div>
        <div style="padding: 10px; float: left; width: 50%; text-align: justify;">       
             <asp:Label ID="Label23" Text="Tipo Documento:" runat="server" Width="150px">
            </asp:Label>
            <telerik:RadComboBox ID="TipoDoc" runat="server" AppendDataBoundItems="true" Width="150px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="cboGeneral_ItemsRequested" DataValueField="0">
            </telerik:RadComboBox>           
        </div>
        <div style="padding: 10px; float: right; width: 50%; text-align: justify;">          
             
            <telerik:RadAsyncUpload ID="RadAsyncUpadjun1" runat="server" TemporaryFolder="C:\windows\temp" Visible="true" Width="100px" 
                AllowedFileExtensions=".jpeg,.jpg,.png,.doc,.docx,.xls,.xlsx,.rar,.pdf,.msg,.txt" MultipleFileSelection="Automatic" >
                <Localization Select="Adjuntar" Cancel="Cancelar" Remove="Quitar" />
            </telerik:RadAsyncUpload>           
        </div>  
        <div>
        <telerik:RadLabel runat="server" ID="Txtmessg" Text="" Font-Names="Tahoma" Font-Size="14px"></telerik:RadLabel>
        </div>
        <asp:Button ID="Button1" runat="server" Text="Aceptar" OnClick="BtnEnviar_Click" CssClass="btn btn-primary" Width="200px" Height="35px" Visible="True" BackColor="#00869E"  />
   </div>
</asp:Content>
  