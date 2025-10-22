
ListDetalle();
function ListDetalle() {
    fetch('/Bitacoras/ListartarDetalle')
        .then(res => res.json())
        .then(data => {
            let tbody = document.querySelector("#TablaUsuario tbody");
            tbody.innerHTML = '';

            data.forEach(function (datosP) {
                let fila = document.createElement("tr");
                fila.innerHTML = `
                    <td>${datosP.IdDetalle}</td>
                    <td>${datosP.IdTransaccion}</td>
                    <td>${datosP.NombreColumna}</td>
                    <td>${datosP.DatoAnterior}</td>
                    <td>${datosP.DatoNuevo}</td>                    
                `;
                tbody.appendChild(fila);
            });


        })
        .catch(error => console.error('Error al cargar usuarios:', error));
}
