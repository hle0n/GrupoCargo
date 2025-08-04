<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmEditarCuentaVisitas.aspx.cs" Inherits="GrupoCargo.ModComercial.frmEditarCuentaVisitas" %>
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
            color: #000;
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
        <asp:Label ID="EditarCuenta" Style="font-size: 20px; color: #FFFFFF; left: 17px; position: relative; top: 1px; display: inline-block; font-family: 'Glyphicons Halflings'; -webkit-font-smoothing: antialiased; font-style: normal; font-weight: normal; line-height: 1" runat="server" Text="Editar cuenta"></asp:Label>
    </h3>   

    <div class="form-container" runat="server">
        <div class="form-title">Empresa</div>
        <div class="form-title-line"></div>

        <form id="frm-empresa" method="post">
            <div class="form-group">

                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="empresa_cuenta">Empresa</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" runat="server" type="text" id="empresa_cuenta" name="nombre_cuenta" placeholder="Nombre de la empresa" />
                    </div>
                </div>
             <div class="col-md-6">
                 <div class="col-md-3">
                     <label class="form-label" for="comercial">Comercial</label>
                 </div>
                 <div class="col-md-9">
                     <select class="form-input input-width" runat="server" id="comercial" required="required">
                         <option value="" disabled="disabled" hidden="hidden" selected="selected" runat="server">Selecciona el comercial</option>
                     </select>
                     <input type="hidden" id="comercialSeleccionado" value='<%= comercial.Value %>' />

                 </div>
             </div>
        </div>
               <%-- <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="nit" visible="false"></label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" runat="server" type="text" id="nit" placeholder="Nit de la empresa" visible="false"/>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-12">
                    <div class="col-md-3">
                        <label class="form-label" for="direccion" visible="false">Dirección</label>
                    </div>
                    <div class="col-md-12">
                        <input class="form-input input-width" type="text" runat="server" id="direccion" placeholder="Dirección alternativa de la empresa" visible="false"/>
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono1_cuenta" visible="false">Teléfono</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="number" runat="server" id="telefono1_cuenta" placeholder="Teléfono de la empresa" visible="false"/>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="telefono2" visible="false">Teléfono 2</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="number" runat="server" id="telefono2" placeholder="Teléfono alternativo de la empresa" visible="false" />
                    </div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="email1_cuenta" visible="false">Email 1</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="email" runat="server" id="email1_cuenta" placeholder="Email de la empresa" visible="false" />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="col-md-3">
                        <label class="form-label" for="email2_cuenta" visible="false">Email 2</label>
                    </div>
                    <div class="col-md-9">
                        <input class="form-input input-width" type="email" runat="server" id="email2_cuenta" placeholder="Email alternativo de la empresa" visible="false" />
                    </div>
                </div>
            </div>--%>
          <%--  <div class="form-group">
                            
            </div>  --%>        
            <!-- Buttons -->
            <div class="form-buttons">
                <button type="button" id="enviarDatos" class="form-button add">Actualizar</button>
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
            </div>
        </form>
        

        <input type="hidden" id="cuentaId" value='<%= Request.QueryString["Cuenta"] %>' />
        <input type="hidden" id="empresaHidden" value='<%= empresa %>' />


     </div>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous" />
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-beta.1/dist/js/select2.min.js"></script>

    <script>


        function cerrarVentana() {
            window.close();
        }
    
        $(document).ready(function () {

            var empresa = $('#empresaHidden').val();

            function initializeSelect2(selector, placeholderText) {
                $(selector).select2({
                    placeholder: placeholderText,
                    allowClear: true
                });
            }

            initializeSelect2('#comercial', 'Selecciona el comercial');

            // 🔥 Forzar selección visual del comercial en Select2
            var comercialId = $('#comercialSeleccionado').val();
            if (comercialId) {
                $('#comercial').val(comercialId).trigger('change');
            }
        });


        $('#enviarDatos').on('click', function (event) {
            event.preventDefault();

            var cuentaId = $('#cuentaId').val();
            var comercialId = $('#comercial').val();
            var empresa = $('#empresaHidden').val();

            if (!comercialId) {
                alert('Por favor selecciona un comercial');
                return;
            }

            // ✅ Verifica en la consola lo que se está enviando
            console.log(">> Enviando datos al API:");
            console.log("cuentaId:", cuentaId);
            console.log("comercialId (AsignadoA):", comercialId);
            console.log("empresa:", empresa);

            var data = JSON.stringify({
                IdCuenta: cuentaId,
                AsignadoA: comercialId,
                Empresa: empresa
            });

            $.ajax({
                url: '/api/ConsultaDatosAPI/ActualizarComercialCuenta',
                type: 'POST',
                contentType: 'application/json',
                data: data,
                success: function (resp) {
                    alert("Comercial actualizado correctamente");
                    window.close(); // o cerrarVentana();
                },
                error: function (xhr) {
                    console.error(xhr.responseText);
                    alert("Error al actualizar: " + xhr.responseText);
                }
            });
        });




     
    </script>
</body>
    
</html>
