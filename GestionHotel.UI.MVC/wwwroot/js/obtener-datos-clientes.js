const $btnBuscar = document.getElementById("btn-buscar");

async function obtenerDatosCliente() {
    const $identificacionCliente = document.getElementById("IdentificacionCliente");
    const $nombreCliente = document.getElementById("NombreCliente");
    const $apellidoCliente = document.getElementById("ApellidoCliente");
    const $identificacionClienteError = document.getElementById("identificacionClienteError");
    const $btnCrear = document.getElementById("btn-crear");

    $btnCrear.disabled = false;

    $nombreCliente.readOnly = true;
    $apellidoCliente.readOnly = true;

    const identificacion = $identificacionCliente.value;

    if (!identificacion.trim()) {
        $identificacionClienteError.textContent = "El campo Identificación es requerido.";
        return;
    }

    const url = obtenerClienteUrl + `?identificacion=${encodeURIComponent(identificacion)}`;
    try {
        const peticion = await fetch(url);

        if (!peticion.ok) {
            const mensaje = await peticion.text();

            $identificacionClienteError.textContent = mensaje;
            $nombreCliente.value = "";
            $apellidoCliente.value = "";
            return;
        }


        const datos = await peticion.json();

        $nombreCliente.value = datos.nombre;
        $apellidoCliente.value = datos.apellido;
    } catch (err) {
        $identificacionClienteError.textContent = "No se pudo conectar con el servidor.";
    }
}
$btnBuscar.addEventListener("click", obtenerDatosCliente)