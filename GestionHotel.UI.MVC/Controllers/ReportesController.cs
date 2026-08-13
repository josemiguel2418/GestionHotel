using ClosedXML.Excel;
using GestionHotel.Compartidos.Constants;
using GestionHotel.Negocio.Servicios.Interfaces;
using GestionHotel.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class ReportesController : Controller
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }
        public async Task<IActionResult> Index(int? anio,int? mes)
        {

            var hoy = DateTime.Now;
            anio ??= hoy.Year;
            mes ??= hoy.Month;

            if (anio < 1900 || anio > 9999)
            {
                anio = hoy.Year;
            }

            if (mes < 1 || mes > 12)
            {
                mes = hoy.Month;
            }

            var reporteDTO = await _reporteService.ObtenerReservasPorMesAsync(anio.Value,mes.Value);
            var modelo = reporteDTO.Select(r=> new ReporteAlquilerDiarioViewModel
            {
                Fecha = r.Fecha,
                CantidadAlquileres = r.CantidadAlquileres,
                TotalDinero = r.TotalDinero,
            }).ToList();
            ViewBag.Anio = anio;
            ViewBag.Mes = mes;
            return View(modelo);
        }
        [HttpGet]
        public async Task<IActionResult> ExportarExcel(int anio,int mes)
        {
            if (anio < 1900 || anio > 9999)
            {
                anio = DateTime.Now.Year;
            }

            if (mes < 1 || mes > 12)
            {
                mes = DateTime.Now.Month;
            }

            var reporteDTO = await _reporteService.ObtenerReservasPorMesAsync(anio, mes);
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Reporte");

            worksheet.Cell(1, 1).Value = "Reporte de alquileres";
            worksheet.Cell(2, 1).Value = $"Año: {anio}";
            worksheet.Cell(2, 2).Value = $"Mes: {mes}";

            worksheet.Cell(4, 1).Value = "Fecha";
            worksheet.Cell(4, 2).Value = "Cantidad de alquileres";
            worksheet.Cell(4, 3).Value = "Total generado";

            for (int i = 0; i < reporteDTO.Count; i++)
            {
                var fila = i + 5;

                worksheet.Cell(fila, 1).Value = reporteDTO[i].Fecha;
                worksheet.Cell(fila, 1).Style.DateFormat.Format = "dd/MM/yyyy";

                worksheet.Cell(fila, 2).Value = reporteDTO[i].CantidadAlquileres;

                worksheet.Cell(fila, 3).Value = reporteDTO[i].TotalDinero;
                worksheet.Cell(fila, 3).Style.NumberFormat.Format = "#,##0.00";
            }
            var filaTotal = reporteDTO.Count + 5;

            worksheet.Cell(filaTotal, 1).Value = "Total";
            worksheet.Cell(filaTotal, 2).Value = reporteDTO.Sum(x => x.CantidadAlquileres);
            worksheet.Cell(filaTotal, 3).Value = reporteDTO.Sum(x => x.TotalDinero);

            worksheet.Range(4, 1, 4, 3).Style.Font.Bold = true;
            worksheet.Range(filaTotal, 1, filaTotal, 3).Style.Font.Bold = true;

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            var contenido = stream.ToArray();

            var nombreArchivo = $"Reporte_Alquileres_{anio}_{mes:D2}.xlsx";

            return File(
                contenido,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                nombreArchivo
            );

        }
    }
}
