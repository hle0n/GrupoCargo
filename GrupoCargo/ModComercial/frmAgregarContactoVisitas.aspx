<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmAgregarContactoVisitas.aspx.cs" Inherits="GrupoCargo.ModComercial.frmAgregarContactoVisitas" %>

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
        <asp:Label ID="CrearContacto" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Crear contacto"></asp:Label>
    </h3>
    <div class="form-container" runat="server">
        <div class="form-title">Contacto</div>
        <div class="form-title-line"></div>

        <form id="frm-empresa" method="post">          
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="nombre_contacto">Nombre</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" runat="server" type="text" id="nombre_contacto" name="nombre_cuenta" placeholder="Nombre del contacto" required="required" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="apellido_contacto">Apellido</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" runat="server" type="text" id="apellido_contacto" placeholder="Apellido del contacto" required="required" />
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="empresa_contacto">Empresa</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="empresa_contacto" required="required">   
                             <option value="-1" disabled="disabled" hidden="hidden" selected="selected">Selecciona una empresa</option>
                        </select>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="cargo_contacto">Perfil</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="cargo_contacto" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona un perfil</option>
                            <option value="11">Cartera</option>
                            <option value="4">Contable</option>
                            <option value="12">Comercial</option>
                            <option value="13">Operativo</option>
                        </select>
                    </div>
                </div>
            </div>               
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono_contacto">Teléfono</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="number" runat="server" id="telefono_contacto" placeholder="Teléfono del contacto" required="required" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono2_contacto">Teléfono 2</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="number" runat="server" id="telefono2_contacto" placeholder="Teléfono alternativo del contácto" />
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="direccion_contacto">Dirección</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="text" runat="server" id="direccion_contacto" placeholder="Dirección del contacto" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="ciudad_contacto">Ciudad</label>
                    </div>
                    <div class="col-md-9">
                        <select class="form-input input-width" runat="server" id="ciudad_contacto" required="required">
                            <option value="" disabled="disabled" hidden="hidden" selected="selected">Selecciona la ciudad</option>
                        </select>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="email1_contacto">Email</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="email" runat="server" id="email1_contacto" placeholder="Email del contácto" required="required" />
                    </div>
                </div>         
            </div>
            
            <!-- Buttons -->
            <div class="form-buttons" style="margin-bottom:20px;">
                <button type="submit" runat="server" id="enviarDatos" class="form-button add" onclick="clearForm();">Agregar contacto</button>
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
                        <telerik:AjaxSetting AjaxControlID="RdContactos">
                            <UpdatedControls>
                                <telerik:AjaxUpdatedControl ControlID="RdContactos" />
                            </UpdatedControls>
                        </telerik:AjaxSetting>
                    </AjaxSettings>
                </telerik:RadAjaxManager>

                <!-- RadGrid -->
                <telerik:RadGrid ID="RdContactos" runat="server" OnNeedDataSource="RdContactos_NeedDataSource" AutoGenerateColumns="false"
                    PageSize="10" AllowFilteringByColumn="true" OnItemCommand="RdContactos_ItemCommand" AllowPaging="true">
                    <MasterTableView>
                        <Columns>
                            <telerik:GridBoundColumn DataField="NombreContacto" HeaderText="Nombre" ShowFilterIcon="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Apellido" HeaderText="Apellido" ShowFilterIcon="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Telefono" HeaderText="Telefono" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="EMail" HeaderText="EMail" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Ciudad" HeaderText="Ciudad" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Direccion" HeaderText="Direccion" AllowFiltering="false"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Cargo" HeaderText="Cargo" AllowFiltering="false"></telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </form>
    </div>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/js/select2.min.js"></script>
    <script>

        function clearForm() {

            const form = document.getElementById('frm-empresa');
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

            function initializeSelect2(selector,placeholder_text) {
                $(selector).select2({
                    placeholder: placeholder_text,
                    allowClear: true
                });
            }

            initializeSelect2('#cargo_contacto', 'Selecciona un perfil');
            initializeSelect2('#empresa_contacto', 'Selecciona una empresa');
            initializeSelect2('#ciudad_contacto', 'Selecciona una ciudad');          
        });
    </script>
</body>
    
</html>
