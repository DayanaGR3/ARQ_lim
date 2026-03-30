using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Data;

// Corregido: Encapsulación de ConnectionString, uso de Dispose pattern, y manejo seguro de credenciales.

public static class BadDb
{
    // Corregido: Campo privado en lugar de publico
    // Corregido: Se remueve la contraseña hardcoded, ahora debe configurarse externamente
    private static string _connectionString = string.Empty;

    // Corregido: Encapsulación mediante propiedad pública.

    public static string ConnectionString
    {
        get => _connectionString;
        set => _connectionString = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Ejecuta una consulta SQL que no devuelve resultados.
    // Corregido: Implementación de Dispose pattern para liberar recursos correctamente.

    public static int ExecuteNonQueryUnsafe(string sql)
    {
        // Corregido: Uso de using para liberar recursos automaticamente
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }


    // Ejecuta una consulta SQL que devuelve un DataReader.
    // Corregido: Implementación de Dispose pattern para liberar recursos correctamente.

    public static IDataReader ExecuteReaderUnsafe(string sql)
    {
        // Corregido: Uso de using para liberar recursos automaticamente
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        return cmd.ExecuteReader();
    }
}
