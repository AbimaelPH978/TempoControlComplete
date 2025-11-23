using System.Collections.Generic;
using TempoControl.Domain;

namespace TempoControl.Repositories;

public interface IFichajeRepository
{
    void Agregar(RegistroFichaje r);
    List<RegistroFichaje> GetByEmpleado(int empleadoId);
    List<RegistroFichaje> GetByEmpleadoAndMonth(int empleadoId, int mes, int anio);
    List<RegistroFichaje> ObtenerTodos();
}
