
ListaMaestra();
function ListaMaestra() {
    fetch('/Bitacoras/ListartablaMaestra')
        .then(res => res.json())
        .then(data => {
            let tbody = document.querySelector("#TablaUsuario tbody");
            tbody.innerHTML = '';

            data.forEach(function (datosP) {
                let fila = document.createElement("tr");
                fila.innerHTML = `
                    <td>${datosP.IdTrans}</td>
                    <td>${datosP.NameTabla}</td>
                    <td>${datosP.TipoOperacion}</td>
                    <td>${datosP.LlaveFila}</td>
                    <td>${datosP.NombreUsuario}</td>
                    <td>${convertirFechaJSON(datosP.FechaOp)}</td>
                    <td>${datosP.UsuarioBDD}</td>
                    <td>${datosP.IpCrea}</td>
                    <td>${datosP.MacAdress}</td>
                `;
                tbody.appendChild(fila);
            });


        })
        .catch(error => console.error('Error al cargar usuarios:', error));
}
