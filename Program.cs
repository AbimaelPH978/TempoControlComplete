using TempoControl.Data;
using TempoControl.Presentation;
using TempoControl.Repositories;
using TempoControl.Services;

namespace TempoControl;

static class Program
{
    static void Main(string[] args)
    {
        DatabaseInitializer.Initialize();

        var empleadoRepo = new EmpleadoRepository();
        var fichajeRepo = new FichajeRepository();

        var empleadoService = new EmpleadoService(empleadoRepo);
        var fichajeService = new FichajeService(fichajeRepo, empleadoRepo);
        var reportService = new ReportService(fichajeRepo, empleadoRepo);

        var ui = new ConsoleUI(empleadoService, fichajeService, reportService);
        ui.Iniciar();
    }
}
