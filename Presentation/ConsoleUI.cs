using System;
using System.Globalization;
using TempoControl.Services;

namespace TempoControl.Presentation;

public class ConsoleUI
{
    private readonly EmpleadoService _empService;
    private readonly FichajeService _fichService;
    private readonly ReportService _reportService;

    public ConsoleUI(EmpleadoService empService, FichajeService fichService, ReportService reportService)
    {
        _empService = empService;
        _fichService = fichService;
        _reportService = reportService;
    }

    public void Iniciar()
    {
        while (true)
        {
            Console.WriteLine("\n=== TEMPOCONTROL ===");
            Console.WriteLine("1. Crear empleado");
            Console.WriteLine("2. Listar empleados");
            Console.WriteLine("3. Actualizar empleado");
            Console.WriteLine("4. Desactivar empleado");
            Console.WriteLine("5. Registrar entrada");
            Console.WriteLine("6. Registrar salida");
            Console.WriteLine("7. Generar reporte mensual");
            Console.WriteLine("8. Salir");
            Console.Write("Opcion: ");

            var input = Console.ReadLine();
            if (!int.TryParse(input, out int opcion))
            {
                Console.WriteLine("Entrada invalida");
                continue;
            }

            try
            {
                switch (opcion)
                {
                    case 1:
                        CrearEmpleado();
                        break;
                    case 2:
                        Listar();
                        break;
                    case 3:
                        Actualizar();
                        break;
                    case 4:
                        Desactivar();
                        break;
                    case 5:
                        RegistrarEntrada();
                        break;
                    case 6:
                        RegistrarSalida();
                        break;
                    case 7:
                        GenerarReporte();
                        break;
                    case 8:
                        return;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void CrearEmpleado()
    {
        Console.Write("Nombre completo: ");
        var nombre = Console.ReadLine() ?? string.Empty;
        Console.Write("Departamento: ");
        var dept = Console.ReadLine() ?? string.Empty;
        Console.Write("Posicion: ");
        var pos = Console.ReadLine() ?? string.Empty;

        _empService.CrearEmpleado(nombre, dept, pos);
        Console.WriteLine("Empleado creado.");
    }

    private void Listar()
    {
        var lista = _empService.ListarTodos();
        Console.WriteLine("\nID | Nombre | Departamento | Posicion | Activo");
        foreach (var e in lista)
        {
            Console.WriteLine($"{e.Id} | {e.Nombre} | {e.Departamento} | {e.Posicion} | {e.Activo}");
        }
    }

    private void Actualizar()
    {
        Console.Write("ID a actualizar: ");
        int.TryParse(Console.ReadLine(), out int id);
        var emp = _empService.ObtenerPorId(id);
        if (emp == null) { Console.WriteLine("Empleado no encontrado"); return; }

        Console.Write("Nuevo nombre (enter para mantener): ");
        var n = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(n)) emp.Nombre = n;

        Console.Write("Nuevo departamento (enter para mantener): ");
        var d = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(d)) emp.Departamento = d;

        Console.Write("Nueva posicion (enter para mantener): ");
        var p = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(p)) emp.Posicion = p;

        _empService.Actualizar(emp);
        Console.WriteLine("Empleado actualizado.");
    }

    private void Desactivar()
    {
        Console.Write("ID a desactivar: ");
        int.TryParse(Console.ReadLine(), out int id);
        _empService.Desactivar(id);
        Console.WriteLine("Empleado desactivado.");
    }

    private void RegistrarEntrada()
    {
        Console.Write("ID empleado: ");
        int.TryParse(Console.ReadLine(), out int id);
        _fichService.RegistrarEntrada(id);
        Console.WriteLine("Entrada registrada: " + DateTime.Now.ToString(CultureInfo.InvariantCulture));
    }

    private void RegistrarSalida()
    {
        Console.Write("ID empleado: ");
        int.TryParse(Console.ReadLine(), out int id);
        _fichService.RegistrarSalida(id);
        Console.WriteLine("Salida registrada: " + DateTime.Now.ToString(CultureInfo.InvariantCulture));
    }

    private void GenerarReporte()
    {
        Console.Write("Mes (1-12): ");
        int.TryParse(Console.ReadLine(), out int mes);
        Console.Write("Anio: ");
        int.TryParse(Console.ReadLine(), out int anio);

        var rep = _reportService.GenerarReporteMes(mes, anio);
        Console.WriteLine($"\nReporte {mes}/{anio}");
        Console.WriteLine("ID | Nombre | DiasTrabajados | HorasTotales");
        foreach (var r in rep)
        {
            Console.WriteLine($"{r.EmpleadoId} | {r.Nombre} | {r.DiasTrabajados} | {r.HorasTotales}");
        }
    }
}
