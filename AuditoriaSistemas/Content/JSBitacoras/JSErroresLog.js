
ListError();
function ListError() {
    fetch('/Bitacoras/ListaErrores')
        .then(res => res.json())
        .then(data => {
            let tbody = document.querySelector("#TablaUsuario tbody");
            tbody.innerHTML = '';

            data.forEach(function (datosP) {
                let fila = document.createElement("tr");
                fila.innerHTML = `
                    <td>${datosP.ErrorLogID}</td>
                    <td>${datosP.ErrorMessage}</td>
                    <td>${convertirFechaJSON(datosP.ErrorTime)}</td>                                   
                `;
                tbody.appendChild(fila);
            });


        })
        .catch(error => console.error('Error al cargar usuarios:', error));
}
