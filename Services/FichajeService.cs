using System;
using TempoControl.Domain;
using TempoControl.Repositories;

namespace TempoControl.Services;

public class FichajeService
{
    private readonly IFichajeRepository _repo;
    private readonly IEmpleadoRepository _empRepo;

    public FichajeService(IFichajeRepository repo, IEmpleadoRepository empRepo)
    {
        _repo = repo;
        _empRepo = empRepo;
    }

    public void RegistrarEntrada(int empleadoId)
    {
        var emp = _empRepo.BuscarPorId(empleadoId);
        if (emp == null) throw new ArgumentException("Empleado no existe");
        var r = new RegistroFichaje { EmpleadoId = empleadoId, Timestamp = DateTime.Now, EsEntrada = true };
        _repo.Agregar(r);
    }

    public void RegistrarSalida(int empleadoId)
    {
        var emp = _empRepo.BuscarPorId(empleadoId);
        if (emp == null) throw new ArgumentException("Empleado no existe");
        var r = new RegistroFichaje { EmpleadoId = empleadoId, Timestamp = DateTime.Now, EsEntrada = false };
        _repo.Agregar(r);
    }
}
