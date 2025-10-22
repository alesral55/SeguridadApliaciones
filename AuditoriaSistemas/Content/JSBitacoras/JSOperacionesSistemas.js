
ListaSistemOperaciones();
function ListaSistemOperaciones() {
    fetch('/Bitacoras/ListarOperacionesSistem')
        .then(res => res.json())
        .then(data => {
            let tbody = document.querySelector("#TablaUsuario tbody");
            tbody.innerHTML = ''; 

            data.forEach(function (datosP) {
                let fila = document.createElement("tr");
                fila.innerHTML = `
                    <td>${datosP.IdTrans}</td>
                    <td>${datosP.TipoOperacion}</td>
                    <td>${datosP.Descripcion}</td>
                    <td>${datosP.NombreUsuario}</td>
                     <td>${convertirFechaJSON(datosP.FechaInicioOp)}</td>
                      <td>${convertirFechaJSON(datosP.FechaFinOp)}</td>
                    <td>${datosP.TiempoOperacion}</td>
                `;
                tbody.appendChild(fila);
            });

            
        })
        .catch(error => console.error('Error al cargar usuarios:', error));
}
