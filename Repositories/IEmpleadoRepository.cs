using System.Collections.Generic;
using TempoControl.Domain;

namespace TempoControl.Repositories
{
    public interface IEmpleadoRepository
    {
        
        void Crear(Empleado empleado);
        Empleado BuscarPorId(int id);

        List<Empleado> ObtenerTodos();

        void Actualizar(Empleado empleado);

        void Desactivar(int id);
    }
}
