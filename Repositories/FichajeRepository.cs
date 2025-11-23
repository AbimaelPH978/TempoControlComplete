using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TempoControl.Domain;

namespace TempoControl.Repositories;

public class FichajeRepository : IFichajeRepository
{
    private readonly string _connectionString = "Data Source=tempo.db";

    public void Agregar(RegistroFichaje r)
    {
        using var con = new SqliteConnection(_connectionString);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Fichajes (EmpleadoId, Timestamp, EsEntrada)
            VALUES ($e, $t, $s);
        ";
        cmd.Parameters.AddWithValue("$e", r.EmpleadoId);
        cmd.Parameters.AddWithValue("$t", r.Timestamp.ToString("o"));
        cmd.Parameters.AddWithValue("$s", r.EsEntrada ? 1 : 0);

        cmd.ExecuteNonQuery();

        using var cmdId = con.CreateCommand();
        cmdId.CommandText = "SELECT last_insert_rowid();";
        r.Id = Convert.ToInt32(cmdId.ExecuteScalar());
    }

    public List<RegistroFichaje> GetByEmpleado(int empleadoId)
    {
        var list = new List<RegistroFichaje>();
        using var con = new SqliteConnection(_connectionString);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, EmpleadoId, Timestamp, EsEntrada
            FROM Fichajes
            WHERE EmpleadoId=$id
            ORDER BY Timestamp;
        ";
        cmd.Parameters.AddWithValue("$id", empleadoId);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new RegistroFichaje
            {
                Id = r.GetInt32(0),
                EmpleadoId = r.GetInt32(1),
                Timestamp = DateTime.Parse(r.GetString(2), System.Globalization.CultureInfo.InvariantCulture),
                EsEntrada = r.GetInt32(3) == 1
            });
        }

        return list;
    }

    public List<RegistroFichaje> GetByEmpleadoAndMonth(int empleadoId, int mes, int anio)
    {
        var list = new List<RegistroFichaje>();
        using var con = new SqliteConnection(_connectionString);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, EmpleadoId, Timestamp, EsEntrada
            FROM Fichajes
            WHERE EmpleadoId=$id
              AND strftime('%m', Timestamp)=$mes
              AND strftime('%Y', Timestamp)=$anio
            ORDER BY Timestamp;
        ";

        cmd.Parameters.AddWithValue("$id", empleadoId);
        cmd.Parameters.AddWithValue("$mes", mes.ToString("D2"));
        cmd.Parameters.AddWithValue("$anio", anio.ToString());

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new RegistroFichaje
            {
                Id = r.GetInt32(0),
                EmpleadoId = r.GetInt32(1),
                Timestamp = DateTime.Parse(r.GetString(2), System.Globalization.CultureInfo.InvariantCulture),
                EsEntrada = r.GetInt32(3) == 1
            });
        }

        return list;
    }

    public List<RegistroFichaje> ObtenerTodos()
    {
        var list = new List<RegistroFichaje>();
        using var con = new SqliteConnection(_connectionString);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, EmpleadoId, Timestamp, EsEntrada
            FROM Fichajes
            ORDER BY Timestamp;
        ";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new RegistroFichaje
            {
                Id = r.GetInt32(0),
                EmpleadoId = r.GetInt32(1),
                Timestamp = DateTime.Parse(r.GetString(2), System.Globalization.CultureInfo.InvariantCulture),
                EsEntrada = r.GetInt32(3) == 1
            });
        }

        return list;
    }
}
