// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


$.extend(true, $.fn.dataTable.defaults, {
    language: {
        processing: '<i class="fa fa-refresh fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span> ',
        lengthMenu: "Mostrar _MENU_ Filas",
        zeroRecords: "No se encontraron resultados",
        info: "Página _PAGE_ de _PAGES_",
        infoEmpty: "No hay registros disponibles",
        infoFiltered: "(filtrado de MAX registros)",
        search: "Buscar:",
        paginate: {
            "first": "<i class='fa fa-angle-double-left'></i>",
            "last": "<i class='fa fa-angle-double-right'></i>",
            "next": "<i class='fa fa-angle-right'></i>",
            "previous": "<i class='fa fa-angle-left'></i>"
        },
    },
});