using System;

namespace Infrastructure.Logging;


// Corregido: Encapsulación de campo Enabled

public static class Logger
{

    // Obtiene o establece si el logging esta habilitado.
    // Corregido: Propiedad auto-implementada
    public static bool Enabled { get; set; } = true;


    // Registra un mensaje en la consola.

    public static void Log(string message)
    {
        if (!Enabled) return;
        Console.WriteLine("[LOG] " + DateTime.Now + " - " + message);
    }


    // Corregido: Se registra la excepcion en lugar de ignorarla silenciosamente 
    public static void Try(Action a)
    {
        try
        {
            a();
        }
        catch (Exception ex)
        {
            // Corregido: Manejo explicito de la excepcion con logging
            Log($"Error capturado: {ex.Message}");
        }
    }
}
