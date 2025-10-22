if (typeof datosMantenimiento === 'undefined') {
    var datosMantenimiento = []; // Declárala si no existe
} else {
    datosMantenimiento.length = 0; // Límpiala si ya existe
}

ObtenerTbMantenimiento();

function ObtenerTbMantenimiento() {
    fetch('/Home/ObtenerRoles')
        .then(function (respuesta) {
            if (respuesta.ok) {
                return respuesta.json();
            } else if (respuesta.status === 401) {
                mostrarModalReautenticacion();
                return;
            }
        })
        .then(function (datos) {
            if (datos) {
                console.log(datos)
                datosMantenimiento = datos;
                generarTabla('A');
            }
        });
}

function generarTabla(estado) {
    const Mantenimientos = datosMantenimiento;
    const btnRoles = document.getElementById('btnCambioEstado');
    const tabla = document.getElementById('tablaMantenimientos');
    tabla.innerHTML = '';

    Mantenimientos.forEach((mantenimiento) => {
        if (estado == 'A') {
            btnRoles.onclick = function () {
                generarTabla('I');
            };
            btnRoles.innerText = 'Roles Inactivos';

            if (mantenimiento.estado == 'A') {
                const fila = document.createElement('tr');
                fila.innerHTML = `
                    <td>${mantenimiento.idRol}</td>
                    <td>${mantenimiento.descripcionDeRol}</td>
                    <td>
                        <button class="btn btnAzul btn-dark" onclick="abrirModalEditar(${mantenimiento.idRol})">Editar</button>
                        <button class="btn btnRojo btn-dark" onclick="EliminarMantenimiento(${mantenimiento.idRol})">Eliminar</button>
                    </td>
                `;
                tabla.appendChild(fila);
            }
        } else if (estado == 'I') {
            btnRoles.onclick = function () {
                generarTabla('A');
            };
            btnRoles.innerText = 'Roles Activos';

            if (mantenimiento.estado == 'I') {
                const fila = document.createElement('tr');
                fila.innerHTML = `
                    <td>${mantenimiento.idRol}</td>
                    <td>${mantenimiento.descripcionDeRol}</td>
                    <td>
                        <button class="btn btnRojo btn-dark" onclick="EliminarMantenimiento(${mantenimiento.idRol})">Reactivar Rol</button>
                    </td>
                `;
                tabla.appendChild(fila);
            }
        }
    });
}

function CrearMantenimiento() {
    let form = document.getElementById('formI');
    let formData = new FormData(form);
    let data = Object.fromEntries(formData.entries());


    if (!data.descripcionDeRol) {
        AWarning("Todos los campos obligatorios");
        return;
    }
    $('#modalMantenimiento').modal('hide');

    fetch('/Home/InsertarRol', {
        method: 'POST',
        body: JSON.stringify(data),
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(function (respuesta) {

            if (respuesta.ok) {
                return respuesta.json();
            }
        })
        .then(function (datos) {
            if (datos == 1) {
                ASucces('El rol se creo Correctamente')
                ObtenerTbMantenimiento();
            }
            else if (datos == -1) {
                AWarning('El rol se creo Ya existe')
                ObtenerTbMantenimiento();
            }
            else {
                AError('Ocurrio un error con el servidor')
            }
        })
        .catch(function (error) {
            console.error('Error:', error);
        });
}

function abrirModalEditar(id) {
    const mantenimiento = datosMantenimiento.find(item => item.idRol == id);
    if (mantenimiento) {
        document.querySelector('input[name="idRol"]').value = mantenimiento.idRol;
        document.querySelector('input[name="descripcionDeRol"]').value = mantenimiento.descripcionDeRol;

        $('#modalMantenimiento').modal('show');
        document.getElementById('btnGuardar').onclick = function () {
            ActualizarMantenimiento();
        };
        document.getElementById('tituloModal').innerText = 'Actualizar Rol';
    }
}

function abrirModalInsertar() {
    $('#modalMantenimiento').modal('show');
    document.getElementById('btnGuardar').onclick = function () {
        CrearMantenimiento();
    };
    document.getElementById('tituloModal').innerText = 'Agregar Rol';
}

function EliminarMantenimiento(id) {
    let data = {
        idRol: id
    };

    $('#modalMantenimiento').modal('hide');

    fetch('/Home/EliminarRol', {
        method: 'POST',
        body: JSON.stringify(data),
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(function (respuesta) {
            if (respuesta.ok) {
                return respuesta.json();
            }
        })
        .then(function (datos) {
            if (datos == 2) {
                ASucces('El rol se activo Correctamente')
                ObtenerTbMantenimiento();
            }
            else if (datos == 1) {
                ASucces('El rol se des-activo Correctamente')
                ObtenerTbMantenimiento();
            }
            else  {
                AError('Ocurrio un error con el servidor')
            }
        })
        .catch(function (error) {
            console.error('Error:', error);
        });
}

function ActualizarMantenimiento() {
    let form = document.getElementById('formI');
    let formData = new FormData(form);
    let data = Object.fromEntries(formData.entries());

    data.usrCui = sessionStorage.getItem('cui');
    data.tkn = sessionStorage.getItem('token');
    data.metodo = 2;

    if (!data.descripcionDeRol) {
        AWarning("Todos los campos obligatorios");
        return;
    }
    $('#modalMantenimiento').modal('hide');

    fetch('/Home/ActualizarRol', {
        method: 'POST',
        body: JSON.stringify(data),
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(function (respuesta) {
            if (respuesta.ok) {
                return respuesta.json();
            }
        })
        .then(function (datos) {
            if (datos == 1) {
                ASucces('El rol se Actualizo Correctamente')
                ObtenerTbMantenimiento();
            }
            else if (datos == 2) {
                ASucces('El rol se Actualizo Correctamente')
                ObtenerTbMantenimiento();
            }
            else {
                AError('Ocurrio un error con el servidor')
            }
        })
        .catch(function (error) {
            console.error('Error:', error);
        });
}
