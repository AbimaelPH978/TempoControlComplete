using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TempoControl.Domain;

namespace TempoControl.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly string _connectionString = "Data Source=tempo.db";

        public void Crear(Empleado empleado)
        {
            using var con = new SqliteConnection(_connectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText =
            @"INSERT INTO Empleados (Nombre, Departamento, Posicion, Activo)
              VALUES (@n, @d, @p, 1);";
            cmd.Parameters.AddWithValue("@n", empleado.Nombre);
            cmd.Parameters.AddWithValue("@d", empleado.Departamento ?? "");
            cmd.Parameters.AddWithValue("@p", empleado.Posicion ?? "");

            cmd.ExecuteNonQuery();

            // MANERA CORRECTA DE OBTENER EL ULTIMO ID INSERTADO
            using var cmdId = con.CreateCommand();
            cmdId.CommandText = "SELECT last_insert_rowid();";
            var result = cmdId.ExecuteScalar();
            empleado.Id = Convert.ToInt32(result);
        }

        public Empleado BuscarPorId(int id)
        {
            using var con = new SqliteConnection(_connectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText =
            @"SELECT Id, Nombre, Departamento, Posicion, Activo
              FROM Empleados
              WHERE Id = @id;";

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Empleado
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Departamento = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Posicion = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Activo = reader.GetInt32(4) == 1
                };
            }

            return null!;
        }

        public List<Empleado> ObtenerTodos()
        {
            var lista = new List<Empleado>();

            using var con = new SqliteConnection(_connectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText =
            @"SELECT Id, Nombre, Departamento, Posicion, Activo
              FROM Empleados;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Empleado
                {
                    Id = r.GetInt32(0),
                    Nombre = r.GetString(1),
                    Departamento = r.IsDBNull(2) ? "" : r.GetString(2),
                    Posicion = r.IsDBNull(3) ? "" : r.GetString(3),
                    Activo = r.GetInt32(4) == 1
                });
            }

            return lista;
        }

        public void Actualizar(Empleado empleado)
        {
            using var con = new SqliteConnection(_connectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText =
            @"UPDATE Empleados
            SET Nombre=@n, Departamento=@d, Posicion=@p
            WHERE Id=@id;";

            cmd.Parameters.AddWithValue("@n", empleado.Nombre);
            cmd.Parameters.AddWithValue("@d", empleado.Departamento ?? "");
            cmd.Parameters.AddWithValue("@p", empleado.Posicion ?? "");
            cmd.Parameters.AddWithValue("@id", empleado.Id);

            cmd.ExecuteNonQuery();
        }

        public void Desactivar(int id)
        {
            using var con = new SqliteConnection(_connectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText =
            @"UPDATE Empleados
            SET Activo = 0
            WHERE Id = @id;";

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}

