using System.Collections.Generic;
using TempoControl.Domain;
using TempoControl.Repositories;

namespace TempoControl.Services;

public class EmpleadoService
{
    private readonly IEmpleadoRepository _repo;
    public EmpleadoService(IEmpleadoRepository repo) { _repo = repo; }

    public void CrearEmpleado(string nombre, string depto, string posicion)
    {
        var e = new Empleado { Nombre = nombre, Departamento = depto, Posicion = posicion, Activo = true };
        _repo.Crear(e);
    }

    public List<Empleado> ListarTodos() => _repo.ObtenerTodos();

    public Empleado? ObtenerPorId(int id) => _repo.BuscarPorId(id);

    public void Actualizar(Empleado e) => _repo.Actualizar(e);

    public void Desactivar(int id) => _repo.Desactivar(id);
}
