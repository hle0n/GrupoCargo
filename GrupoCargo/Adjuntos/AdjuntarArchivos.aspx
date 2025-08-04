<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdjuntarArchivos.aspx.cs" Inherits="GrupoCargo.Adjuntos.AdjuntarArchivos"  ValidateRequest="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .btn-adjuntar {      
            background-color: #00869f;
            border: none;
            color: white;           
            text-decoration: none;
            margin-top: 20px;
            margin-left:5px;
            cursor: pointer;
            text-align: center;
            border-radius: 3px;
            padding:8px;
            width: 200px;
            text-align: center;
            
        }

        .container-adjuntar{
            width:80%;
        }

        .btn-adjuntar:hover{
        cursor:pointer;
        }
    
   </style>
</head>
<%--    Comentario de prueba--%>
<body>  
     <h3 id="h3cabeza" runat="server" style="background-color: #00869E;
             height: 15px !Important;
             border-radius: 5px;
             border-bottom-left-radius: 15px;
             color: #FFFFFF;
     ">
        <asp:Label ID="Adjuntar" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Adjuntar Archivos"></asp:Label> 
    </h3>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <telerik:RadNotification ID="RadNotificationMensajesgrd" runat="server" EnableRoundedCorners="true" AutoCloseDelay="75000"
                EnableShadow="true" Position="TopCenter" Title="Sistema de notificaciones" VisibleTitlebar="false">
            </telerik:RadNotification>
        </div>
        <%--        Seleccione el tipo de documento:--%>
        <div class="container">
            <div class="row" style="margin-bottom:5px">
                <asp:Label ID="Label17" Style="font-family: 'Glyphicons Halflings'; font-size: 18px; color: #000000; margin: 5px;" Text="Seleccione el tipo de documento:" runat="server" Width="250px">  </asp:Label>
                <telerik:RadComboBox ID="TipoDoc" runat="server" AppendDataBoundItems="true" Width="200px" EnableLoadOnDemand="true" EmptyMessage="Seleccione..." OnItemsRequested="ItemsRequested" DataValueField="0">
                </telerik:RadComboBox>                
            </div>
            <div class="row" style="margin-bottom:5px">
                <asp:Label ID="Label1" Style="font-family: 'Glyphicons Halflings'; font-size: 18px; color: #000000; margin: 5px;" Text="No. planilla:" runat="server" Width="250px">  </asp:Label>
                <telerik:RadTextBox ID="rtxtPlanilla" runat="server" Width="200px"></telerik:RadTextBox>
            </div>
            <div class="row" style="margin-bottom:5px">
                <asp:FileUpload ID="FileUploadControl" runat="server" Font-Size="10px"></asp:FileUpload>
            </div>
            <div class="row">
                <asp:Button ID="Button1" CssClass="btn-adjuntar" runat="server" Text="Aceptar" OnClick="BtnAdjuntar_Click" Visible="True" />
            </div>
        </div>
    </form>

</body>

<script type="text/javascript">
   
</script>
</html>
