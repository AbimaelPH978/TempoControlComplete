using System;

namespace TempoControl.Domain;

public class RegistroFichaje
{
    public int Id { get; set; }
    public int EmpleadoId { get; set; }
    public DateTime Timestamp { get; set; }
    public bool EsEntrada { get; set; }
}
