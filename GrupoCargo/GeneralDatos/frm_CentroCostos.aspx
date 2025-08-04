<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_CentroCostos.aspx.cs" Inherits="GrupoCargo.GeneralDatos.frm_CentroCostos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<link rel="stylesheet" type="text/css" href="/vendor/DataTables/datatables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/v/dt/jqc-1.12.4/moment-2.18.1/dt-1.13.4/b-2.3.6/date-1.4.0/sl-1.6.2/datatables.min.css">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.4.0/css/responsive.dataTables.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css">
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/2.2.3/css/buttons.bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">

    <asp:HiddenField ID="laEmpresa" runat="server" Value="" />

    <h3 class="encabezado">
        <asp:Label ID="lblTitulo" runat="server" Text="Administración de Centros de Costos"></asp:Label>
    </h3>
    <br />

    <div class="container" id="containerInputVje">
         <div class="row">
             <div class="col-md-2">
                 <label for="inputBL">Ingrese código C.Costo:</label>
            </div>
             <div class="col-md-2">
                 <input type="text" class="form-control" id="inputCosto" placeholder="Código de C.Costo">
            </div>
             <div class="col-md-2">
                 <button type="button" class="btn btn-primary" id="btnConsultarCosto">Consultar</button><br />
             </div>
             <div class="col-md-6">
                <div class="container" id="containerInputAggCC">
                    <button type="button" class="btn btn-success" id="btnAggCC">Agregar Centro de Costo</button><br />  <!-- Boton para agregar Centro de costo por fuera del datatable -->
                </div>
             </div>
        </div>
        <label for="inputBL"> </label><br />
    </div>

<!-- Modal para editar registros -->

    <div class="modal fade" id="modalEditar" tabindex="-1" aria-labelledby="modalEditarLabel" aria-hidden="false">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="modalEditarLabel">Editar Registro</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <form id="formEditar">
                     <div class="form-group">
                         <label for="editCENTRO">Centro de costo</label>
                         <input type="text" class="form-control" id="editCENTRO" disabled>
                     </div>
                    <div class="form-group">
                        <label for="editNOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="editNOMBRE" required>
                    </div>
                    <div class="form-group">
                        <label for="editSUBCO">Subcentro de costo</label>
                        <input type="text" class="form-control" id="editSUBCO" disabled>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btnCancelar" data-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-info" id="btnGuardarCambios">Guardar Cambios</button><br/>
            </div>
        </div>
    </div>
</div>

    <!--Este es el modal de agregar Subcentro de costo-->

<div class="modal fade" id="modalAgregarSUB" tabindex="-1" aria-labelledby="modalAgregarSUBLabel" aria-hidden="false">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="modalAgregarSUBLabel">Agregar Subcentro de Costo</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <form id="formAgregar">
                        <div class="form-group">
                            <label for="AggCENTRO">Centro de costo</label>
                            <input type="text" class="form-control" id="AggCENTRO" disabled>
                        </div>
                    <div class="form-group">
                        <label for="AggNOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="AggNOMBRE" required>
                    </div>
                    <div class="form-group">
                        <label for="AggSUBCO">Subcentro de costo</label>
                        <input type="text" class="form-control" id="AggSUBCO" required>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btnCancelarSUB" data-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-primary" id="btnAgregarSUBC">Guardar Cambios</button><br/>
            </div>
        </div>
    </div>
</div>

    <!-- Modal para agregar Centro de Costo -->

    <div class="modal fade" id="modalAgregarCC" tabindex="-1" aria-labelledby="modalAgregarCCLabel" aria-hidden="false">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="modalAgregarCCLabel">Agregar Centro de Costo</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <form id="formAgregarCC">
                        <div class="form-group">
                            <label for="AggCENTRO">Centro de costo</label>
                            <input type="text" class="form-control" id="AggCC_CENTRO" required>
                        </div>
                    <div class="form-group">
                        <label for="AggNOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="AggCC_NOMBRE" required>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btnCancelarCENTRO" data-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-primary" id="btnAgregarCENTRO">Guardar Cambios</button><br/>
            </div>
        </div>
    </div>
</div>

    <!-- Modal para eliminar registro -->
<div class="modal fade" id="modalDT" tabindex="-1" aria-labelledby="modalDTLabel" aria-hidden="false">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="modalDTLabel">¿Está seguro de eliminar este registro?</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <form id="formDelete">
                        <div class="form-group">
                            <label for="DT_CENTRO">Centro de costo</label>
                            <input type="text" class="form-control" id="DT_CENTRO" disabled>
                        </div>
                    <div class="form-group">
                        <label for="DT_NOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="DT_NOMBRE" disabled>
                    </div>
                    <div class="form-group">
                        <label for="DT_SUBCO">Subcentro de costo</label>
                        <input type="text" class="form-control" id="DT_SUBCO" disabled>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btnCancelarDT" data-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-primary" id="btnDT">Eliminar registro</button><br/>
            </div>
        </div>
    </div>
</div>


<table id="TablaCentroCostos" class="display">
    <thead>
        <tr>
            <th>Centro de Costo</th>
            <th>Nombre</th>
            <th>Subcentro de Costo</th>
            <th>Editar</th>
            <th>Eliminar</th>
            <th>Agregar Subcentro</th>
        </tr>
    </thead>
</table>

<script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
<script type="text/javascript" src="/vendor/DataTables/datatables.min.js"></script>
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/moment.js/2.29.4/moment.min.js"></script>
<script type="text/javascript" src="https://cdn.datatables.net/buttons/2.2.3/js/dataTables.buttons.min.js"></script>
<script type="text/javascript" src="https://cdn.datatables.net/buttons/2.2.3/js/buttons.html5.min.js"></script>
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
<!-- Necesario para Excel comentario-->
<script type="text/javascript" src="https://cdn.datatables.net/buttons/2.2.3/js/buttons.bootstrap.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/moment.js/2.29.4/moment.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

    <script>

        const lang = {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "No hay contenido disponible para este usuario.",
            "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
            "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Filtrar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            },
            "buttons": {
                "copy": "Copiar",
                "colvis": "Visibilidad"
            }
        };

        $(document).ready(function () {

            var wempresa = $get("<%=laEmpresa.ClientID%>").value;

            llenarTablaCosto("", wempresa);

            $('#btnConsultarCosto').on('click', function () {
                var wCosto = $('#inputCosto').val().trim();
                console.log("C.Costo ingresado: ", wCosto);
                if (wCosto !== "") {
                    console.log("Cargando DataTable con C.Costos");
                    llenarTablaCosto(wCosto, wempresa); // Llama a la función de cargar el DataTable pasando el #viaje
                } else {
                    alert("Por favor ingrese un C.Costo.");
                }
            });

        });

        function llenarTablaCosto(codCosto, laempresa) {

            $.ajax({
                url: '/api/ConsultaDatosAPI/Traer_CentroCostos',
                type: 'POST',
                //beforeSend: sf.setModuleHeaders,
                contentType: 'application/json',
                data: JSON.stringify({ codCcosto: codCosto, empresa: laempresa }),
                success: function (data) {

                    if (data.error) {
                        console.error(data.message);
                        return;
                    }

                    if ($.fn.DataTable.isDataTable('#TablaCentroCostos')) {
                        $('#TablaCentroCostos').DataTable().clear().destroy();
                    }
                    $('#TablaCentroCostos').DataTable({
                        dom: 'Blfrtip',
                        data: data,
                        responsive: true,
                        destroy: true,
                        columns: [
                            {
                                title: "Centro de Costo",
                                data: 'CEN_COSTO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "Nombre",
                                data: 'CCO_DESCRI',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "Subcentro de Costo",
                                data: 'SUB_COSTO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "Editar",
                                data: null,
                                render: function () {
                                    return `<button class="btn btn-outline-info btnEditar">Editar</button>`;
                                }
                            },
                            {
                                title: "Eliminar",
                                data: null,
                                render: function () {
                                    return `<button class="btn btn-outline-danger btnDelete">Eliminar</button>`;
                                }
                            },
                             {
                                title: "Agregar",
                                data: null,
                                render: function () {
                                    return `<button class="btn btn-outline-success btnAgregarSUB">Agregar subcentro</button>`;
                                }
                            },
                        ],
                        language: lang
                    });


                },

                error: function (xhr, status, error) {
                    console.error("Error en la solicitud:", error);
                }
            });

            $(document).on('click', '.btnEditar', function () {
                event.preventDefault();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                let row = $(this).closest('tr');
                let CENTRO = row.find('td:eq(0)').text();
                let NOMBRE = row.find('td:eq(1)').text();
                let SUBCENTRO = row.find('td:eq(2)').text();

                // Llenar el modal con los valores actuales
                $('#editCENTRO').val(CENTRO);
                $('#editNOMBRE').val(NOMBRE);
                $('#editSUBCO').val(SUBCENTRO);

                console.log("Abriendo modal para centro: " + CENTRO);

                // Mostrar el modal
                $('#modalEditar').modal('show');
            });


            $('#btnGuardarCambios').on('click', function () {

                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                let CENTRO = $('#editCENTRO').val();
                let NOMBRE = $('#editNOMBRE').val();
                let SUBCENTRO = $('#editSUBCO').val().trim();


                let data = JSON.stringify({
                    CEN_COSTO: CENTRO,
                    CCO_DESCRI: NOMBRE,
                    SUB_COSTO: SUBCENTRO,
                    empresa: wempresa,
                });

                $.ajax({
                    url:'/api/ConsultaDatosAPI/UpdateImp',
                    type: 'POST',
                    /*beforeSend: sf.setModuleHeaders,*/
                    contentType: 'application/json',

                    data: data,
                    success: function (data) {
                        alert("Registro actualizado con éxito");

                        // Cerrar el modal
                        $('#modalEditar').modal('hide');

                        // Recargar la tabla después de la actualización
                        let CENTRO = $('#inputCOSTO').val().trim();
                        if (CENTRO == null) {
                            CENTRO = "";
                        }
                        llenarTablaCosto(CENTRO, wempresa);
                        event.preventDefault();
                    },
                    error: function (xhr, status, error) {
                        console.error("Error AJAX:", xhr);
                        console.error("Estado:", status);
                        console.error("Mensaje de error:", error);
                        alert("Error al actualizar: " + xhr.responseText);
                    }

                });
            });

            $('#btnCancelar').on('click', function () {

               // Cerrar el modal
               $('#modalEditar').modal('hide');

            });



            //Funciones para boton de agregar subcentro-----------------------------


            $(document).on('click', '.btnAgregarSUB', function () {
                event.preventDefault();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                 let row = $(this).closest('tr');
                 let CENTRO = row.find('td:eq(0)').text();
                 //let NOMBRE = row.find('td:eq(1)').text();
                 //let SUBCENTRO = row.find('td:eq(2)').text();

                 // Llenar el modal con los valores actuales
                 $('#AggCENTRO').val(CENTRO);
                 //$('#editNOMBRE').val(NOMBRE);
                 //$('#editSUBCO').val(SUBCENTRO);

                 console.log("Abriendo modal para centro: " + CENTRO);

                 // Mostrar el modal
                 $('#modalAgregarSUB').modal('show');
             });


            $('#btnAgregarSUBC').off('click').on('click', function () {

                 var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                 let CENTRO = $('#AggCENTRO').val();
                 let NOMBRE = $('#AggNOMBRE').val();
                 let SUBCENTRO = $('#AggSUBCO').val().trim();


                 let data = JSON.stringify({
                     CEN_COSTO: CENTRO,
                     CCO_DESCRI: NOMBRE,
                     SUB_COSTO: SUBCENTRO,
                     empresa: wempresa,
                 });

                 $.ajax({
                     url: '/api/ConsultaDatosAPI/AgregarSUB',
                     type: 'POST',
                     /*beforeSend: sf.setModuleHeaders,*/
                     contentType: 'application/json',

                     data: data,
                     success: function (data) {
                         alert("Registro agregado con éxito");

                         // Cerrar el modal
                         $('#modalAgregarSUB').modal('hide');

                         // Recargar la tabla después de la actualización
                         let CENTRO = $('#inputCOSTO').val();
                         if (CENTRO == null) {
                             CENTRO = "";
                         }
                         llenarTablaCosto(CENTRO, wempresa);
                         event.preventDefault();
                     },
                     error: function (xhr, status, error) {
                         console.error("Error AJAX:", xhr);
                         console.error("Estado:", status);
                         console.error("Mensaje de error:", error);
                         alert("Error al actualizar: " + xhr.responseText);
                     }

                 });
             });

            $('#btnCancelarSUB').on('click', function () {

                // Cerrar el modal
                $('#modalAgregarSUB').modal('hide');

            });

            //Funciones para agregar centro de costo --------------


            $('#btnAggCC').on('click', function () {
                event.preventDefault();

                // Mostrar el modal
                $('#modalAgregarCC').modal('show');
                $('#AggCC_CENTRO').val('');
                $('#AggCC_NOMBRE').val('');
                $('#AggCC_SUBCENTRO').val('');
            });

            $('#btnAgregarCENTRO').off('click').on('click', function () {

                 var wempresa = $get("<%=laEmpresa.ClientID%>").value;
                 event.preventDefault();

                 CENTRO = $('#AggCC_CENTRO').val();
                 NOMBRE = $('#AggCC_NOMBRE').val();
                 SUBCENTRO = "";

                 if (CENTRO && NOMBRE != '') {

                     let data = JSON.stringify({
                         CEN_COSTO: CENTRO,
                         CCO_DESCRI: NOMBRE,
                         SUB_COSTO: SUBCENTRO,
                         empresa: wempresa,
                     });

                     $.ajax({
                         url: '/api/ConsultaDatosAPI/AgregarCC',
                         type: 'POST',
                         /*beforeSend: sf.setModuleHeaders,*/
                         contentType: 'application/json',

                         data: data,
                         success: function (data) {
                             alert("Registro agregado con éxito");

                             // Cerrar el modal
                             $('#modalAgregarCC').modal('hide');

                             // Recargar la tabla después de la actualización
                             let CENTRO = $('#inputCOSTO').val();
                             if (CENTRO == null) {
                                 CENTRO = "";
                             }
                             llenarTablaCosto(CENTRO, wempresa);
                             event.preventDefault();

                         },
                         error: function (xhr, status, error) {
                             console.error("Error AJAX:", xhr);
                             console.error("Estado:", status);
                             console.error("Mensaje de error:", error);
                             alert("Error al actualizar: " + xhr.responseText);
                         }

                     });
                 }
                 else {
                     alert("Por favor ingrese todos los datos requeridos");
                 }
             });

            $('#btnCancelarCENTRO').on('click', function () {

                // Cerrar el modal
                $('#modalAgregarCC').modal('hide');

            });

            $('#modalAgregarCC').on('hidden.bs.modal', function () {
                $('#AggCC_CENTRO').val('');
                $('#AggCC_NOMBRE').val('');
                $('#AggCC_SUBCENTRO').val('');
            });


            //Funciones para Eliminar registros --------------------------------

            $(document).on('click', '.btnDelete', function () {
                event.preventDefault();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                 let row = $(this).closest('tr');
                 let CENTRO = row.find('td:eq(0)').text();
                 let NOMBRE = row.find('td:eq(1)').text();
                 let SUBCENTRO = row.find('td:eq(2)').text();

                 // Llenar el modal con los valores actuales
                 $('#DT_CENTRO').val(CENTRO);
                 $('#DT_NOMBRE').val(NOMBRE);
                 $('#DT_SUBCO').val(SUBCENTRO);

                 console.log("Abriendo modal para centro: " + CENTRO);

                 // Mostrar el modal
                 $('#modalDT').modal('show');
            });


            $('#btnDT').off('click').on('click', function () {

                 var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                 let CENTRO = $('#DT_CENTRO').val();
                 let SUBCENTRO = $('#DT_SUBCO').val();


                 let data = JSON.stringify({
                     CEN_COSTO: CENTRO,
                     SUB_COSTO: SUBCENTRO,
                     empresa: wempresa,
                 });

                 $.ajax({
                     url: '/api/ConsultaDatosAPI/Delete',
                     type: 'POST',
                     /*beforeSend: sf.setModuleHeaders,*/
                     contentType: 'application/json',

                     data: data,
                     success: function (data) {
                         alert("Registro eliminado con éxito");

                         // Cerrar el modal
                         $('#modalDT').modal('hide');

                         // Recargar la tabla después de la actualización
                         let CENTRO = $('#inputCOSTO').val();
                         if (CENTRO == null) {
                             CENTRO = "";
                         }
                         llenarTablaCosto(CENTRO, wempresa);
                         event.preventDefault();
                     },
                     error: function (xhr, status, error) {
                         console.error("Error AJAX:", xhr);
                         console.error("Estado:", status);
                         console.error("Mensaje de error:", error);
                         alert("Error al actualizar: " + xhr.responseText);
                     }

                 });
             });

            $('#btnCancelar').on('click', function () {

                // Cerrar el modal
                $('#modalDT').modal('hide');

            });
        }
    </script>
</asp:Content>
