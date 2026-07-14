const $fechaEntrada = document.getElementById("FechaEntrada");
const $fechaSalida = document.getElementById("FechaSalida");
const $precio = document.getElementById("PrecioReserva");

const fechaEntradaDateInicial = new Date($fechaEntrada.value.replaceAll("-", "/"));
const fechaSalidaDateInicial = new Date($fechaSalida.value.replaceAll("-", "/"));

fechaEntradaDateInicial.setHours(0, 0, 0, 0);
fechaSalidaDateInicial.setHours(0, 0, 0, 0);

const diferenciaMilisegundosInicial = fechaSalidaDateInicial - fechaEntradaDateInicial;
const diferenciaDiasIniciales = diferenciaMilisegundosInicial / (1000 * 60 * 60 * 24);

const precioBase = $precio.value /diferenciaDiasIniciales;

function cambiarPrecioReserva() {
    const fechaEntradaDate = new Date($fechaEntrada.value.replaceAll("-", "/"));
    let fechaSalidaDate = new Date($fechaSalida.value.replaceAll("-", "/"));

    fechaEntradaDate.setHours(0, 0, 0, 0);
    fechaSalidaDate.setHours(0, 0, 0, 0);

    let diferenciaMilisegundos = fechaSalidaDate - fechaEntradaDate;
    if (diferenciaMilisegundos <= 0) {
        fechaSalidaDate = new Date();
        fechaSalidaDate.setHours(0, 0, 0, 0);
        fechaSalidaDate.setDate(fechaSalidaDate.getDate() + 1);
        $fechaSalida.value = fechaSalidaDate.toISOString().split("T")[0];
        diferenciaMilisegundos = fechaSalidaDate - fechaEntradaDate;
    }
    const dias = diferenciaMilisegundos / (1000 * 60 * 60 * 24);

    $precio.value = (parseInt(precioBase) * dias).toFixed(2);
}
$fechaSalida.addEventListener("change", cambiarPrecioReserva);