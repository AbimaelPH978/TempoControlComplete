using System.IO;
using Microsoft.Data.Sqlite;

namespace TempoControl.Data
{
    public static class DatabaseInitializer
    {
        private const string DbFile = "tempo.db";

        public static void Initialize()
        {
        
            using var connection = new SqliteConnection($"Data Source={DbFile}");
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Empleados (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Departamento TEXT,
                    Posicion TEXT,
                    Activo INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Fichajes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmpleadoId INTEGER NOT NULL,
                    Timestamp TEXT NOT NULL,
                    EsEntrada INTEGER NOT NULL,
                    FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id)
                );
            ";

            cmd.ExecuteNonQuery();
        }
    }
}
