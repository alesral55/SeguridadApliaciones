function convertirFechaJSON(jsonFecha) {
    var timestamp = parseInt(jsonFecha.match(/\d+/)[0]);
    var fecha1 = new Date(timestamp);
    var fecha = new Date(fecha1);
    var dia = fecha.getDate();
    var mes = fecha.getMonth() + 1;
    var año = fecha.getFullYear();
    var fechaFormateada = dia + '/' + mes + '/' + año;
    return fechaFormateada;
}
function convertirFechaJSON2(jsonFecha) {
    var timestamp = parseInt(jsonFecha.match(/\d+/)[0]);
    var fecha1 = new Date(timestamp);
    var fecha = new Date(fecha1);
    var dia = fecha.getDate();
    var mes = fecha.getMonth() + 1;
    var año = fecha.getFullYear();
    var fechaFormateada = año + '-' + mes + '-' + dia;
    return fechaFormateada;
}


function fechaCalendario(jsonFecha) {
    var timestamp = parseInt(jsonFecha.match(/\d+/)[0]);
    var fecha = new Date(timestamp);
    var dia = fecha.getDate();
    var mes = fecha.getMonth() + 1;
    var año = fecha.getFullYear();
    var fechaFormateada = año + '-' + (mes < 10 ? '0' : '') + mes + '-' + (dia < 10 ? '0' : '') + dia;
    return fechaFormateada;
}