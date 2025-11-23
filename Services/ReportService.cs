using System;
using System.Collections.Generic;
using System.Linq;
using TempoControl.Domain;
using TempoControl.Repositories;

namespace TempoControl.Services;

public class ReportService
{
    private readonly IFichajeRepository _fichRepo;
    private readonly IEmpleadoRepository _empRepo;
    public ReportService(IFichajeRepository f, IEmpleadoRepository e) { _fichRepo = f; _empRepo = e; }

    public List<ReporteEmpleadoDto> GenerarReporteMes(int mes, int anio)
    {
        var empleados = _empRepo.ObtenerTodos();
        var result = new List<ReporteEmpleadoDto>();

        foreach (var emp in empleados)
        {
            var registros = _fichRepo.GetByEmpleadoAndMonth(emp.Id, mes, anio).OrderBy(r => r.Timestamp).ToList();

            var dias = registros.GroupBy(r => r.Timestamp.Date).OrderBy(g => g.Key);

            int diasTrabajados = 0;
            double horasTotales = 0.0;

            foreach (var dia in dias)
            {
                var orden = dia.OrderBy(r => r.Timestamp).ToList();
                bool tuvoPar = false;
                for (int i = 0; i < orden.Count - 1; i++)
                {
                    var a = orden[i];
                    var b = orden[i + 1];
                    if (a.EsEntrada && !b.EsEntrada)
                    {
                        horasTotales += (b.Timestamp - a.Timestamp).TotalHours;
                        tuvoPar = true;
                        i++; // saltar par
                    }
                }
                if (tuvoPar) diasTrabajados++;
            }

            result.Add(new ReporteEmpleadoDto
            {
                EmpleadoId = emp.Id,
                Nombre = emp.Nombre,
                DiasTrabajados = diasTrabajados,
                HorasTotales = Math.Round(horasTotales, 2)
            });
        }

        return result;
    }
}

public class ReporteEmpleadoDto
{
    public int EmpleadoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int DiasTrabajados { get; set; }
    public double HorasTotales { get; set; }
}
