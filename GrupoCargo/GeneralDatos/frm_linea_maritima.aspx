
<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_linea_maritima.aspx.cs" Inherits="GrupoCargo.GeneralDatos.frm_linea_maritima" %>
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
        <asp:Label ID="lblTitulo" runat="server" Text="Administración de Líneas Marítimas"></asp:Label>
    </h3>
    <br />

    <div class="container" id="containerInputLNA">
         <div class="row">
             <div class="col-md-2">
                 <label for="inputLNA">Ingrese siglas de Linea:</label>
            </div>
             <div class="col-md-2">
                 <input type="text" class="form-control" id="inputtxtLNA" placeholder="Siglas de Linea">
            </div>
             <div class="col-md-2">
                 <button type="button" class="btn btn-primary" id="btnConsultarLNA">Consultar</button><br />
             </div>
             <div class="col-md-6">
                <div class="container" id="containerInputAggLNA">
                    <button type="button" class="btn btn-success" id="btnAggLNA">Agregar linea marítima</button><br />  <!-- Boton para agregar Centro de costo por fuera del datatable -->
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
                        <label for="editNOMBRE">NIT</label>
                        <input type="text" class="form-control" id="editNIT" disabled>
                     </div>
                     <div class="form-group">
                         <label for="editLNA">Siglas de la linea</label>
                         <input type="text" class="form-control" id="editLNA" required>
                     </div>
                    <div class="form-group">
                        <label for="editSUBCO">Pais</label>
                        <input type="text" class="form-control" id="editPAIS" required>
                    </div>
                    <div class="form-group">
                        <label for="editNOMBRE">Nombre de la linea</label>
                        <input type="text" class="form-control" id="editNOMBRE" required>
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

<%--<div class="modal fade" id="modalAgregarSUB" tabindex="-1" aria-labelledby="modalAgregarSUBLabel" aria-hidden="false">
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
</div>--%>

    <!-- Modal para agregar Centro de Costo -->

    <div class="modal fade" id="modalAgregarLNA" tabindex="-1" aria-labelledby="modalAgregarLNALabel" aria-hidden="false">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="modalAgregarLNALabel">Agregar Linea Maritima</h5>
                <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
                <form id="formAgregarLNA">
                        <div class="form-group">
                            <label for="AggLNA">Siglas Linea Marítima</label>
                            <input type="text" class="form-control" id="AggLNA_LINEA" required>
                        </div>
                    <div class="form-group">
                        <label for="AggPAIS">Pais</label>
                        <input type="text" class="form-control" id="AggLNA_PAIS" required>
                    </div>
                    <div class="form-group">
                        <label for="AggNOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="AggLNA_NOMBRE" required>
                    </div>
                    <div class="form-group">
                        <label for="AggNIT">NIT</label>
                        <input type="text" class="form-control" id="AggLNA_NIT" required>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" id="btnCancelarLNA" data-dismiss="modal">Cancelar</button>
                <button type="button" class="btn btn-primary" id="btnAgregarLNA">Agregar Linea</button><br/>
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
                        <label for="DT_NIT">NIT</label>
                        <input type="text" class="form-control" id="DT_NIT" disabled>
                    </div>
                    <div class="form-group">
                        <label for="DT_LNA">Linea marítima</label>
                        <input type="text" class="form-control" id="DT_LNA" disabled>
                    </div>
                    <div class="form-group">
                        <label for="DT_PAIS">Pais</label>
                        <input type="text" class="form-control" id="DT_PAIS" disabled>
                    </div>
                    <div class="form-group">
                        <label for="DT_NOMBRE">Nombre</label>
                        <input type="text" class="form-control" id="DT_NOMBRE" disabled>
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


<table id="TablaLNA" class="display">
    <thead>
        <tr>
            <th>Linea</th>
            <th>Pais</th>
            <th>Nombre</th>
            <th>NIT</th>
            <th>Editar</th>
            <th>Eliminar</th>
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

            llenarTablaLNA("", wempresa);

            $('#btnConsultarLNA').on('click', function () {
                var WLNA = $('#inputtxtLNA').val();
                console.log("Linea marítima ingresada: ", WLNA);
                if (WLNA !== "") {
                    console.log("Cargando DataTable de linea marítima");
                    llenarTablaLNA(WLNA, wempresa); // Llama a la función de cargar el DataTable pasando el #viaje
                } else {
                    alert("Por favor ingrese un linea marítima.");
                }
            });

        });

        function llenarTablaLNA(WLNA, laempresa) {

            $.ajax({
                url: '/api/ConsultaDatosAPI/Traer_LNA',
                type: 'POST',
                //beforeSend: sf.setModuleHeaders,
                contentType: 'application/json',
                data: JSON.stringify({ LNA: WLNA, empresa: laempresa }),
                success: function (data) {

                    if (data.error) {
                        console.error(data.message);
                        return;
                    }

                    if ($.fn.DataTable.isDataTable('#TablaLNA')) {
                        $('#TablaLNA').DataTable().clear().destroy();
                    }
                    $('#TablaLNA').DataTable({
                        dom: 'Blfrtip',
                        data: data,
                        responsive: true,
                        destroy: true,
                        columns: [
                            {
                                title: "LINEA",
                                data: 'LNA',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "Pais",
                                data: 'PAIS_LNA',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "Nombre",
                                data: 'NOMBRE_LNA',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "NIT",
                                data: 'NIT_LNA',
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
                let LNA = row.find('td:eq(0)').text();
                let NOMBRE_LNA = row.find('td:eq(1)').text();
                let PAIS_LNA = row.find('td:eq(2)').text();
                let NIT_LNA = row.find('td:eq(3)').text();

                // Llenar el modal con los valores actuales
                $('#editLNA').val(LNA);
                $('#editNOMBRE').val(NOMBRE_LNA);
                $('#editPAIS').val(PAIS_LNA);
                $('#editNIT').val(NIT_LNA);

                console.log("Abriendo modal para linea: " + LNA);

                // Mostrar el modal
                $('#modalEditar').modal('show');
            });


            $('#btnGuardarCambios').one('click', function () {

                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                let WLNA = $('#editLNA').val();
                let WNOMBRE_LNA = $('#editNOMBRE').val();
                let WPAIS_LNA = $('#editPAIS').val();
                let WNIT_LNA = $('#editNIT').val();


                let data = JSON.stringify({
                    LNA: WLNA,
                    NOMBRE_LNA: WNOMBRE_LNA,
                    PAIS_LNA: WPAIS_LNA,
                    NIT_LNA: WNIT_LNA,
                    empresa: wempresa,
                });

                $.ajax({
                    url: '/api/ConsultaDatosAPI/UpdateLNA',
                    type: 'POST',
                    /*beforeSend: sf.setModuleHeaders,*/
                    contentType: 'application/json',

                    data: data,
                    success: function (data) {
                        alert("Registro actualizado con éxito");

                        // Cerrar el modal
                        $('#modalEditar').modal('hide');

                        // Recargar la tabla después de la actualización
                        let WLNA = $('#inputtxtLNA').val();
                        if (WLNA == null) {
                            WLNA = "";
                        }
                        llenarTablaLNA(WLNA, wempresa);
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


            //Funciones para agregar centro de costo --------------


            $('#btnAggLNA').on('click', function () {
                event.preventDefault();

                // Mostrar el modal
                $('#modalAgregarLNA').modal('show');
                $('#AggLNA_LINEA').val('');
                $('#AggLNA_NOMBRE').val('');
                $('#AggLNA_PAIS').val('');
                $('#AggLNA_NIT').val('');
            });

            $('#btnAgregarLNA').one('click', function () {

                 var wempresa = $get("<%=laEmpresa.ClientID%>").value;
                 event.preventDefault();

                WLNA = $('#AggLNA_LINEA').val();
                WNOMBRE_LNA = $('#AggLNA_NOMBRE').val();
                WPAIS_LNA = $('#AggLNA_PAIS').val();
                WNIT_LNA = $('#AggLNA_NIT').val();

                if (WLNA !== '' && WNOMBRE_LNA !== '' && WPAIS_LNA !== '' && WNIT_LNA !== '')
                {

                     let data = JSON.stringify({
                         LNA_LINEA: WLNA,
                         NOMBRE_LNA: WNOMBRE_LNA,
                         PAIS_LNA: WPAIS_LNA,
                         NIT_LNA: WNIT_LNA,
                         empresa: wempresa,
                     });

                     $.ajax({
                         url: '/api/ConsultaDatosAPI/AgregarLNA',
                         type: 'POST',
                         /*beforeSend: sf.setModuleHeaders,*/
                         contentType: 'application/json',

                         data: data,
                         success: function (data) {
                             alert("Registro agregado con éxito");

                             // Cerrar el modal
                             $('#modalAgregarLNA').modal('hide');

                             // Recargar la tabla después de la actualización
                             let WLNA = $('#inputtxtLNA').val();
                             if (WLNA == null) {
                                 WLNA = "";
                             }
                             llenarTablaLNA(WLNA, wempresa);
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

            $('#btnCancelarLNA').on('click', function () {

                // Cerrar el modal
                $('#modalAgregarLNA').modal('hide');

            });

            $('#modalAgregarLNA').on('hidden.bs.modal', function () {
                $('#AggLNA_LINEA').val('');
                $('#AggLNA_NOMBRE').val('');
                $('#AggLNA_PAIS').val('');
                $('#AggLNA_NIT').val('');
            });


            //Funciones para Eliminar registros --------------------------------

            $(document).on('click', '.btnDelete', function () {
                event.preventDefault();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                 let row = $(this).closest('tr');
                 let LNA = row.find('td:eq(0)').text();
                 let NOMBRE_LNA = row.find('td:eq(1)').text();
                 let PAIS_LNA = row.find('td:eq(2)').text();
                 let NIT_LNA = row.find('td:eq(3)').text();

                // Llenar el modal con los valores actuales
                 $('#DT_LNA').val(LNA);
                $('#DT_NOMBRE').val(NOMBRE_LNA);
                $('#DT_PAIS').val(PAIS_LNA);
                $('#DT_NIT').val(NIT_LNA);

                console.log("Abriendo modal para linea: " + LNA);

                 // Mostrar el modal
                 $('#modalDT').modal('show');
            });


            $('#btnDT').one('click', function () {

                 var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                let WLNA = $('#DT_LNA').val();
                let WNIT = $('#DT_NIT').val();


                let data = JSON.stringify({
                    LNA: WLNA,
                    NIT_LNA: WNIT,
                    empresa: wempresa,
                });

                $.ajax({
                    url: '/api/ConsultaDatosAPI/DeleteLNA',
                    type: 'POST',
                    /*beforeSend: sf.setModuleHeaders,*/
                    contentType: 'application/json',

                    data: data,
                    success: function (data) {
                        alert("Registro eliminado con éxito");

                        // Cerrar el modal
                        $('#modalDT').modal('hide');

                        // Recargar la tabla después de la actualización
                        let WLNA = $('#inputtxtLNA').val();
                        if (WLNA == null) {
                            WLNA = "";
                        }
                        llenarTablaLNA(WLNA, wempresa);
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

            $('#btnCancelarDT').on('click', function () {

                // Cerrar el modal
                $('#modalDT').modal('hide');

            });
        }
    </script>
</asp:Content>