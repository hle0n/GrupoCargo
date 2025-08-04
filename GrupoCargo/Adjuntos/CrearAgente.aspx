<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CrearAgente.aspx.cs" Inherits="GrupoCargo.Adjuntos.CrearAgente" %>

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
<body>
    <form id="form1" runat="server" onsubmit="return validarDatos()">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <telerik:RadNotification RenderMode="Lightweight" ID="RNotifi" runat="server"
                EnableShadow="true" AutoCloseDelay="5000000"
                Position="TopCenter" ShowCloseButton="true">
            </telerik:RadNotification>
        </div>
        <%--        Seleccione el tipo de documento:--%>
        <h3 id="h1" runat="server" style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
            <asp:Label ID="Label33" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Agregar agente"></asp:Label>
        </h3>
        <div style="display: flex; align-content: center; justify-content: flex-start;">
            <div>
                <div class="row" style="margin-bottom: 10px; margin-top: 15px;">
                    <div class="col-md-5">
                        <asp:Label ID="Label34" Text="NIT AGENTE" runat="server" Width="100px"> </asp:Label>
                    </div>
                    <div class="col-md-3">
                        <telerik:RadTextBox ID="rdtxtNIT_AGENTE" runat="server"></telerik:RadTextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-5">
                        <asp:Label ID="Label35" Text="NOMBRE AGENTE" runat="server" Width="100%"> </asp:Label>
                    </div>
                    <div class="col-md-3">
                        <telerik:RadTextBox ID="rdtxtNOM_AGENTE" runat="server"></telerik:RadTextBox>
                    </div>
                </div>
                <div class="row" style="margin-top: 15px;">
                    <div class="col-md-3">
                        <%--                                            
                                            <asp:Button ID="btn_add_agente" Enabled="false" CssClass="btn btn-primary" Width="250px" Visible="true" BackColor="#00869E" runat="server" Text="AGREGAR AGENTE" OnClick="btn_add_agente_Click" />--%>
                        <telerik:RadButton ID="btn_add_agente" CssClass="btn btn-primary" Width="250px" Visible="true" BackColor="#00869E" runat="server" Text="AGREGAR" UseSubmitBehavior="false" OnClick="btn_add_agente_Click"></telerik:RadButton>
                    </div>
                </div>
            </div>
        </div>
    </form>

</body>

<script type="text/javascript">
    function validarDatos() {        
        var nit = $find('<%= rdtxtNIT_AGENTE.ClientID %>').get_value();
        var nom = $find('<%= rdtxtNOM_AGENTE.ClientID %>').get_value();
        if (nit == '' || nom == '') {
            alert('Debe ingresar el NIT y el nombre del agente');
            return false;
        }
        return true;        
        
    }

</script>
</html>