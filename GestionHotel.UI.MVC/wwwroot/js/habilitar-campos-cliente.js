const $btnCrear = document.getElementById("btn-crear");
function habilitarCamposCliente() {
    const $nombreCliente = document.getElementById("NombreCliente");
    const $apellidoCliente = document.getElementById("ApellidoCliente");
    const $identificacionCliente = document.getElementById("IdentificacionCliente");
    const $identificacionClienteError = document.getElementById("identificacionClienteError");
    const $btnBuscar = document.getElementById("btn-buscar");


    $btnCrear.disabled = true;
    $btnBuscar.disabled = false;

    $nombreCliente.readOnly = false;
    $apellidoCliente.readOnly = false;


    $nombreCliente.value = "";
    $apellidoCliente.value = "";
    $identificacionCliente.value = "";
    identificacionClienteError.textContent = ""
}
$btnCrear.addEventListener("click", habilitarCamposCliente);