<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frm_orden_no_pago.aspx.cs" Inherits="GrupoCargo.ModCXP.frm_orden_no_pago" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
      .ui-autocomplete {
        z-index: 99999 !important;
      }
      .is-invalid {
     border: 2px solid #dc3545 !important;
     background-color: #fff0f0;
      }
      .d-none {
        display: none;
      }
    </style>
    <style>
  .input-fecha {
    min-width: 180px;
    font-size: 0.9rem;
  }
</style>

    <style>
  .text-fecha {
    display: inline-block;
    min-width: 180px;
    white-space: nowrap;
  }
</style>
    
     <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="70%" Height="100%"></rsweb:ReportViewer>
     <asp:Button runat="server" ID="boton_reporte" OnClick="boton_reporte_Click" />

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
        <asp:Label ID="lblTitulo" runat="server" Text="Registro Órdenes no pago"></asp:Label>
    </h3>
    <br />

    <div class="container" id="containerInputVje">
         <div class="row">
             <%--<div class="col-md-2">
                 <label for="inputFac">Número de obligación: </label>
            </div>--%>
             <div class="col-md-2">
                 <input type="text" class="form-control" id="inputFac" placeholder="N° Obligación">
            </div>
             <div class="col-md-2">
                 <button type="button" class="btn btn-primary" id="btnConsultarFac">Consultar</button><br />
             </div>
        </div>
        <label for="x"> </label><br />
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
                         <label for="editFAC">FACTURA</label>
                         <input type="text" class="form-control" id="editFAC" disabled>
                     </div>
                    <div class="form-group">
                        <label for="editTERCERO">TERCERO</label>
                        <input type="text" class="form-control" id="editTERCERO" disabled>
                    </div>
                    <div class="form-group">
                        <label for="editOBLI">OBLIGACIÓN</label>
                        <input type="text" class="form-control" id="editOBLI" disabled>
                    </div>
                    <div class="form-group">
                        <label for="drp_orden_no_pago">ORDEN NO PAGO</label>
                        <select id="drp_orden_no_pago" class="form-control"></select>
                          <small id="ordenError" class="text-danger d-none">Este campo es obligatorio.</small>
                    </div>

                   <div class="form-group">
                       <label for="editOPE">OPERATIVO</label>
                       <input type="text" class="form-control" id="editOPE" placeholder="Escribe el operativo...">
                       <small id="opeError" class="text-danger d-none">Este campo es obligatorio.</small>
                   </div>

                   <div class="form-group">
                       <label for="editCOMEN">COMENTARIOS</label>
                       <textarea id="editCOMEN" class="form-control" rows="4" placeholder="Escribe un comentario..."></textarea>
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

<table id="TablaONP" class="display d-none">
    <thead>
        <tr>
            <th>FACTURA</th>
            <th>TERCERO</th>
            <th>OBLIGACIÓN</th>
            <th>ORDEN DE NO PAGO</th>
            <th>OPERATIVO</th>
            <th>COMENTARIO</th>
            <th>FECHA</th>
            <th></th>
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
            moment.locale('es'); // <-- Esto pone los meses y días en español
            var wempresa = $get("<%=laEmpresa.ClientID%>").value;

            /*llenarTablaCosto("", wempresa);*/

            $('#btnConsultarFac').on('click', function () {
                var wOBLIGACION = $('#inputFac').val();
                console.log("Obligación ingresada: ", wOBLIGACION);
                if (wOBLIGACION !== "") {
                    console.log("Cargando DataTable con obligación");
                    llenarTablaCosto(wOBLIGACION, wempresa);// Llama a la función de cargar el DataTable pasando el #viaje
                    $('#TablaONP').removeClass('d-none').show();
                } else {
                    alert("Por favor ingrese una obligación.");
                }
            });

            $('#btnGuardarCambios').off('click').on('click', function () {
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

                let FAC = $('#editFAC').val();
                let TERCERO = $('#editTERCERO').val();
                let OBLIGACION = $('#editOBLI').val().trim();
                let ORDEN_PAGO = $('#drp_orden_no_pago option:selected').text().trim();
                let OPERATIVO = $('#editOPE').val().trim();
                let COMENTARIO = $('#editCOMEN').val().toUpperCase();


                let isValid = true;

                // Validar Orden de No Pago
                if (ORDEN_PAGO === "" || ORDEN_PAGO === "Selecciona") {
                    $('#drp_orden_no_pago').addClass('is-invalid');
                    $('#ordenError').removeClass('d-none');
                    isValid = false;
                } else {
                    $('#drp_orden_no_pago').removeClass('is-invalid');
                    $('#ordenError').addClass('d-none');
                }

                // Validar OPERATIVO
                if (OPERATIVO === "") {
                    $('#editOPE').addClass('is-invalid');
                    $('#opeError').removeClass('d-none');
                    isValid = false;
                } else {
                    $('#editOPE').removeClass('is-invalid');
                    $('#opeError').addClass('d-none');
                }

                // Si hay errores, no continuar
                if (!isValid) {
                    //alert("Por favor corrija los campos obligatorios antes de guardar.");
                    return;
                }

                let data = JSON.stringify({
                    FACTURA_ONP: FAC,
                    TERCERO_ONP: TERCERO,
                    OBLIGACION_ONP: OBLIGACION,
                    ORDEN_NO_PAGO_ONP: ORDEN_PAGO,
                    OPERATIVO_ONP: OPERATIVO,
                    COMENTARIO_ONP: COMENTARIO,
                    empresa: wempresa
                });
                
                $.ajax({
                    url: '/api/ConsultaDatosAPI/UpdateONP',
                    type: 'POST',
                    contentType: 'application/json',
                    data: data,
                    success: function () {
                        alert("Registro actualizado con éxito");
                        $('#modalEditar').modal('hide');

                        let OBLIGACION = $('#inputFac').val();
                        if (!OBLIGACION) OBLIGACION = "";
                        llenarTablaCosto(OBLIGACION, wempresa);
                    },
                    error: function (xhr) {
                        console.error("Error AJAX:", xhr);
                        alert("Error al actualizar: " + xhr.responseText);
                    }
                });
                
            });


            $("#editOPE").autocomplete({
                minLength: 1, // comienza a buscar después de escribir 1 letra
                source: function (request, response) {
                    const empresa = $get("<%=laEmpresa.ClientID%>").value;
                   $.ajax({
                       url: "/api/ConsultaDatosAPI/BuscarOperativos",
                       type: "POST",
                       contentType: "application/json",
                       data: JSON.stringify({
                           empresa: empresa,
                           OPERATIVO: request.term // lo que el usuario está escribiendo
                       }),
                       success: function (data) {
                           // Asegúrate que la API devuelve un array de strings
                           const opciones = data.map(function (item) {
                               return { label: item, value: item };
                           });
                           response(opciones);
                       },
                       error: function (xhr, status, error) {
                           console.error("Error buscando operativos:", error);
                           response([]);
                       }
                   });
               },
               select: function (event, ui) {
                   // Si quieres hacer algo cuando seleccionan uno
                   console.log("Seleccionado:", ui.item.value);
               }
            });

            // Función que ajusta la altura del textarea automáticamente
            function autoResizeTextarea(textarea) {
                textarea.style.height = 'auto'; // Resetear altura
                textarea.style.height = (textarea.scrollHeight) + 'px'; // Ajustar a contenido
            }

            // Aplica la función mientras se escribe
            $('#editCOMEN').on('input', function () {
                autoResizeTextarea(this);
            });

            // También se ajusta automáticamente si ya trae texto al abrir el modal
            $('#modalEditar').on('shown.bs.modal', function () {
                autoResizeTextarea(document.getElementById('editCOMEN'));
            });
            // Evento: Cancelar
            $('#btnCancelar').on('click', function () {
                $('#modalEditar').modal('hide');
                limpiarModal();
            });

            // Carga inicial de tabla si quieres que se llene al abrir
            // llenarTablaCosto("", wempresa);
        });

        function limpiarModal() {
            $('#editFAC').val('');
            $('#editTERCERO').val('');
            $('#editOBLI').val('');
            $('#drp_orden_no_pago').val('');
            $('#editOPE').val('');
            $('#editCOMEN').val('');
        }



        function cargarDropdownOrdenesPago(empresa) {
            $.ajax({
                url: '/api/ConsultaDatosAPI/ObtenerOrdenesPago',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify({ empresa: empresa }),
                success: function (data) {
                    const dropdown = $('#drp_orden_no_pago');
                    dropdown.empty();
                    dropdown.append('<option value="">Selecciona</option>');
                    data.forEach(function (item) {
                        dropdown.append(`<option value="${item.Consecutivo}">${item.Opcion}</option>`);
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error cargando órdenes de no pago:", error);
                }
            });
        }



        function llenarTablaCosto(wOBLIGACION, laempresa) {

            $.ajax({
                url: '/api/ConsultaDatosAPI/TraerONP',
                type: 'POST',
                //beforeSend: sf.setModuleHeaders,
                contentType: 'application/json',
                data: JSON.stringify({ OBLIGACION: wOBLIGACION, empresa: laempresa }),
                success: function (data) {

                    if (data.error) {
                        console.error(data.message);
                        return;
                    }

                    if ($.fn.DataTable.isDataTable('#TablaONP')) {
                        $('#TablaONP').DataTable().clear().destroy();
                    }
                    $('#TablaONP').DataTable({
                        /*dom: 'Blfrtip',*/
                        autoWidth: true,
                        data: data,
                        responsive: true,
                        destroy: true,
                        columns: [
                            {
                                title: "FACTURA",
                                data: 'FACTURA',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "TERCERO",
                                data: 'PROVEEDOR',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "OBLIGACIÓN",
                               data: 'OBLIGACION',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "ORDEN NO PAGO",
                                data: 'ORDEN_PAGO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "OPERATIVO",                                data: 'OPERATIVO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "COMENTARIO",
                                data: 'COMENTARIO',
                                render: function (data) {
                                    return data !== null ? data : '-';
                                }
                            },
                            {
                                title: "FECHA",
                                data: 'FECHA_ONP',
                                render: function (data, type, row) {
                                    if (!data) return '-';
                                    const formattedDate = moment(data).format('MMM/DD/YYYY HH:mm:ss');
                                    return `<span class="text-fecha">${formattedDate}</span>`;
                                }

                            },
                            {
                                title: "Editar",
                                data: null,
                                render: function () {
                                    return `<button class="plus-button btnEditar">Editar</button>`;
                                }
                            },
                        ],
                        columnDefs:
                        [
                            { targets: 6, width: "200px" } // La columna de FECHA es la número 6 (empezando en 0)
                        ],

                        language: lang
                    });


                },

                error: function (xhr, status, error) {
                    console.error("Error en la solicitud:", error);
                }
            });

            $(document).one('click', '.btnEditar', function () {
                event.preventDefault();
                var wempresa = $get("<%=laEmpresa.ClientID%>").value;

               let row = $(this).closest('tr');
               let FACTURA = row.find('td:eq(0)').text();
               let TERCERO = row.find('td:eq(1)').text();
               let OBLIGACION = row.find('td:eq(2)').text();

                // Llenar el modal con los valores actuales
                $('#editFAC').val(FACTURA);
                $('#editTERCERO').val(TERCERO);
                $('#editOBLI').val(OBLIGACION);

               // 👉 Llamar la función que carga las opciones del dropdown
               cargarDropdownOrdenesPago(wempresa);

               // Mostrar el modal
               $('#modalEditar').modal('show');
           });



        }
    </script>
</asp:Content>
