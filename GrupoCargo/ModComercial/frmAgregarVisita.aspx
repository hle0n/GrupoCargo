<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmAgregarVisita.aspx.cs" Inherits="GrupoCargo.ModComercial.frmAgregarVisita" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <style>
        /* Container for the entire form */
        .form-container {
            width: 100%;
            margin: 40px auto;
            padding: 20px;
            background-color: #f9f9f9;
            border: 1px solid #ddd;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            font-family: Arial, sans-serif;
        }

        /* Form title */
        .form-title {
            font-size: 18px;
            font-weight: bold;
            color: #007B7D;
            margin-bottom: 10px;
        }

        .form-title-line {
            border-top: 2px solid #007B7D;
            margin-bottom: 20px;
        }

        /* Flex container for form groups */
        .form-group {
            display: flex;
            justify-content: space-between;
            margin-bottom: 15px;
            margin: 15px;
        }

        /* Label styling */
        .form-label {
            font-weight: bold;
            color: #333;
            flex: 1;
        }

        /* Input field styling */
        .form-input {
            flex: 2;
            padding: 8px;
            border: 1px solid #ccc;
            border-radius: 5px;
            font-size: 14px;
            color: #666;
        }

        /* Additional styling for dropdowns and inputs */
        select.form-input {
            -webkit-appearance: none;
            -moz-appearance: none;
            background: #fff;
        }

        /* Buttons styling */
        .form-buttons {
            display: flex;
            justify-content: flex-end;
            gap: 10px;
        }

        .form-button {
            padding: 8px 16px;
            border: none;
            border-radius: 5px;
            font-size: 14px;
            font-weight: bold;
            cursor: pointer;
        }

        .form-button.add {
            background-color: #007B7D;
            color: white;
        }

        .form-button.cancel {
            background-color: #ddd;
            color: #555;
        }

        .form-button.add:hover {
            background-color: #005F5F;
        }

        .form-button.cancel:hover {
            background-color: #ccc;
        }

        .input-width{
            width: 70%;
        }

        input[type="number"]::-webkit-outer-spin-button,
        input[type="number"]::-webkit-inner-spin-button {
            -webkit-appearance: none;
            margin: 0;
        }

        /* For Firefox */
        input[type="number"] {
            -moz-appearance: textfield;
        }
    </style>
</head>
<body>
    <h3 id="h3cabeza" runat="server" style="background-color: #00869E; height: 35px !Important; border-radius: 5px; border-bottom-left-radius: 15px; color: #FFFFFF;">
        <asp:Label ID="AgregarVisita" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Agregar visita"></asp:Label>
    </h3>
    <div class="form-container" runat="server">
        <div class="form-title">Visita</div>
        <div class="form-title-line"></div>

        <form id="frm-visita" method="post">
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label">Tipo contacto</label>
                    </div>
                    <div class="col-md-9">
                        <label class="form-label" for="llamada" style="margin-right: 15px;">Llamada</label>
                        <input type="radio" name="tipo_visita" id="llamada" required="required" value="1" />

                        <label class="form-label" for="visita" style="margin-left: 15px; margin-right:15px">Visita</label>
                        <input type="radio" name="tipo_visita" id="visita" required="required" value="0" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="nit">Contacto</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="contacto_visita" required="required">  
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona un contacto</option>
                        </select>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono">Origen</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="origen_visita" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona un puerto</option>
                        </select>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono2">Destino</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="destino_visita" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona un puerto</option>
                        </select>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="tipo2_visita">Tipo</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="tipo2_visita" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona el tipo</option>
                            <option value="1">Fcl</option>
                            <option value="2">Lcl</option>
                            <option value="3">Aereo</option>
                            <option value="4">Terrestre</option>
                            <option value="5">Aduana</option>
                            <option value="6">Seguro</option>                           
                        </select>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="email1_cuenta">Plan de acción</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="plan_visita" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona el plan de acción</option>
                            <option value="1">No está interesado</option>
                            <option value="2">Volver a contactar</option>
                            <option value="3">Visita virtual</option>
                            <option value="4">Visita presencial</option>
                            <option value="5">Envío de presentación</option>
                            <option value="6">Envío de cotización</option>
                            <option value="7">No contactar</option>
                        </select>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-12">
                    <textarea class="form-control" runat="server" rows="5" placeholder="Comentarios de la visita..." id="comentarios_visita"></textarea>
                </div>
            </div>        
            <!-- Buttons -->
            <div class="form-buttons">
                <button type="submit" runat="server" id="enviarDatos" class="form-button add" onclick="clearForm();">Agregar visita</button>
                <button id="cerrar" class="form-button add" onclick="cerrarVentana();">Volver</button>
            </div>
        </form>
        <form id="form1" runat="server">
            <div runat="server">
                <!-- RadScriptManager -->
                <telerik:RadScriptManager runat="server" ID="RadScriptManager1" EnablePageMethods="true">
                    <Scripts>
                        <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js" />
                        <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js" />
                        <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js" />
                    </Scripts>
                </telerik:RadScriptManager>

                <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
                    <AjaxSettings>
                        <telerik:AjaxSetting AjaxControlID="RdVisitas">
                            <UpdatedControls>
                                <telerik:AjaxUpdatedControl ControlID="RdVisitas" />
                            </UpdatedControls>
                        </telerik:AjaxSetting>
                    </AjaxSettings>
                </telerik:RadAjaxManager>

                <!-- RadGrid -->
                <telerik:RadGrid ID="RdVisitas" runat="server" OnNeedDataSource="RdVisitas_NeedDataSource" AutoGenerateColumns="false"
                    PageSize="10" AllowFilteringByColumn="true" OnItemCommand="RdVisitas_ItemCommand" AllowPaging="true">
                    <MasterTableView>
                        <Columns>
                            <telerik:GridBoundColumn DataField="Telemercadeo" HeaderText="Llamada/Visita" ItemStyle-Width="40" ShowFilterIcon="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Contacto" HeaderText="Contacto" ItemStyle-Width="40" ShowFilterIcon="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PtoOrigen" HeaderText="Origen" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PtoDestino" HeaderText="Destino" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="PlanAccion" HeaderText="Plan de acción" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Comentarios" HeaderText="Comentarios" AllowFiltering="false"></telerik:GridBoundColumn>   
                            <telerik:GridBoundColumn DataField="Fecha" HeaderText="Fecha" AllowFiltering="true"></telerik:GridBoundColumn>  
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </form>
    </div>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous" />
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/js/select2.min.js"></script>
    <script>
        function clearForm() {

            const form = document.getElementById('frm-visita');
            form.querySelectorAll('input, select, textarea').forEach(element => {
                if (element.type === 'text' || element.type === 'password' || element.type === 'email' || element.type === 'number' || element.type === 'search' || element.type === 'tel' || element.type === 'url' || element.tagName.toLowerCase() === 'textarea') {
                    element.value = element.value.trim();
                }
            });
        }    

        function cerrarVentana() {
            window.close();
        }

        $(document).ready(function () {
       
            function initializeSelect2(selector, placeholderText) {
                $(selector).select2({
                    placeholder: placeholderText,
                    allowClear: true,
                });
            }
   
            initializeSelect2('#destino_visita', 'Selecciona el puerto destino');
            initializeSelect2('#origen_visita', 'Selecciona el puerto origen');
            initializeSelect2('#contacto_visita', 'Selecciona el contacto');
            initializeSelect2('#plan_visita', 'Selecciona el plan de acción');
            initializeSelect2('#tipo2_visita', 'Selecciona el tipo de visita');
        });
    </script>
</body>
    
</html>
